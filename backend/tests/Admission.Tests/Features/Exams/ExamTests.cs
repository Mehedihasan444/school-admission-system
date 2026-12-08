using System.Net;
using System.Net.Http.Json;
using Admission.Features.Exams.Contracts;
using Admission.Features.Subjects.Contracts;
using Admission.Tests.Infrastructure;
using Xunit;

namespace Admission.Tests.Features.Exams;

[Collection("Postgres")]
public class ExamTests : PostgresTestBase
{
  private readonly SchoolSetup _school;

  public ExamTests(PostgresFixture fixture) : base(fixture) => _school = new SchoolSetup(Factory);

  [Fact]
  public async Task PublishedResultsReachTheStudent()
  {
    var s = await CreateSchoolAsync();
    var exam = await CreateExamAsync(s.ClassId);
    await EnterOkAsync(s.Karim, exam.Id, s.Math, (s.RahimId, 85), (s.SalmaId, 30));
    await EnterOkAsync(s.Nadia, exam.Id, s.Bangla, (s.RahimId, 72.5m), (s.SalmaId, 90));
    Assert.Empty(await GetMineAsync(s.Rahim));

    await PublishOkAsync(s.Admin, exam.Id);

    var mine = Assert.Single(await GetMineAsync(s.Rahim)).Result;
    Assert.Equal((157.5m, 4.5m, "A"), (mine.Total, mine.Gpa, mine.Grade));
    Assert.Equal(["Bangla", "Math"], mine.Subjects.Select(x => x.Subject));
    var rows = await HttpAssert.ReadAsync<List<StudentResultRow>>(HttpStatusCode.OK,
        await s.Karim.GetAsync($"/exams/{exam.Id}/results"));
    Assert.Equal([s.RahimId, s.SalmaId], rows.Select(r => r.StudentId));
    Assert.Equal("F", rows[1].Result.Grade);
  }

  [Fact]
  public async Task PublishingNeedsEveryMark()
  {
    var s = await CreateSchoolAsync();
    var exam = await CreateExamAsync(s.ClassId);
    await EnterOkAsync(s.Karim, exam.Id, s.Math, (s.RahimId, 85), (s.SalmaId, 30));
    await EnterOkAsync(s.Nadia, exam.Id, s.Bangla, (s.RahimId, 72));

    await HttpAssert.ErrorAsync(HttpStatusCode.Conflict, "MARKS_INCOMPLETE", await PublishAsync(s.Admin, exam.Id));
    await HttpAssert.ErrorAsync(HttpStatusCode.Conflict, "EXAM_NOT_PUBLISHED",
        await s.Admin.GetAsync($"/exams/{exam.Id}/results"));

    await EnterOkAsync(s.Nadia, exam.Id, s.Bangla, (s.SalmaId, 0));
    await PublishOkAsync(s.Admin, exam.Id);
  }

  [Fact]
  public async Task PublishedMarksAreLockedUntilWithdrawn()
  {
    var s = await CreateSchoolAsync();
    var exam = await CreateExamAsync(s.ClassId);
    await EnterOkAsync(s.Admin, exam.Id, s.Math, (s.RahimId, 85), (s.SalmaId, 30));
    await EnterOkAsync(s.Admin, exam.Id, s.Bangla, (s.RahimId, 85), (s.SalmaId, 30));
    await PublishOkAsync(s.Admin, exam.Id);
    await PublishOkAsync(s.Admin, exam.Id);

    await HttpAssert.ErrorAsync(HttpStatusCode.Conflict, "EXAM_PUBLISHED",
        await EnterAsync(s.Karim, exam.Id, s.Math, (s.SalmaId, 40)));

    Assert.Equal(HttpStatusCode.NoContent, (await s.Admin.DeleteAsync($"/exams/{exam.Id}/publication")).StatusCode);
    await EnterOkAsync(s.Karim, exam.Id, s.Math, (s.SalmaId, 40));
    Assert.Empty(await GetMineAsync(s.Rahim));
  }

  [Fact]
  public async Task TeachersEnterOnlyTheirOwnSubject()
  {
    var s = await CreateSchoolAsync();
    var exam = await CreateExamAsync(s.ClassId);

    await HttpAssert.ErrorAsync(HttpStatusCode.Forbidden, "NOT_YOUR_SUBJECT",
        await EnterAsync(s.Karim, exam.Id, s.Bangla, (s.RahimId, 50)));
    await HttpAssert.ErrorAsync(HttpStatusCode.Forbidden, "NOT_YOUR_SUBJECT",
        await s.Karim.GetAsync($"/exams/{exam.Id}/subjects/{s.Bangla}/marks"));
    var mine = await s.Karim.GetFromJsonAsync<List<MySubjectResponse>>("/me/subjects");
    Assert.Equal(s.Math, Assert.Single(mine!).Id);
  }

  [Theory]
  [InlineData(-1)]
  [InlineData(100.5)]
  [InlineData(50.123)]
  public async Task ImpossibleScoresAreRejected(decimal score)
  {
    var s = await CreateSchoolAsync();
    var exam = await CreateExamAsync(s.ClassId);

    await HttpAssert.ErrorAsync(HttpStatusCode.BadRequest, "VALIDATION_ERROR",
        await EnterAsync(s.Admin, exam.Id, s.Math, (s.RahimId, score)));
  }

  [Fact]
  public async Task ForeignStudentsAndSubjectsAreRejected()
  {
    var s = await CreateSchoolAsync();
    var exam = await CreateExamAsync(s.ClassId);
    var otherClass = await _school.CreateClassAsync("Class 7");
    var physics = await _school.CreateSubjectAsync(otherClass, "Physics", null);
    var (_, outsider) = await Factory.RegisterStudentAsync("75000000000000009");

    await HttpAssert.ErrorAsync(HttpStatusCode.Conflict, "STUDENT_NOT_IN_CLASS",
        await EnterAsync(s.Admin, exam.Id, s.Math, (Guid.Parse(outsider.Id), 50)));
    await HttpAssert.ErrorAsync(HttpStatusCode.NotFound, "SUBJECT_NOT_FOUND",
        await EnterAsync(s.Admin, exam.Id, physics.Id, (s.RahimId, 50)));
  }

  [Fact]
  public async Task ExamsWithMarksAndUsedSubjectsStay()
  {
    var s = await CreateSchoolAsync();
    var exam = await CreateExamAsync(s.ClassId);
    var spare = await CreateExamAsync(s.ClassId, "Test exam");
    await EnterOkAsync(s.Admin, exam.Id, s.Math, (s.RahimId, 50));

    await HttpAssert.ErrorAsync(HttpStatusCode.Conflict, "EXAM_HAS_MARKS", await s.Admin.DeleteAsync($"/exams/{exam.Id}"));
    await HttpAssert.ErrorAsync(HttpStatusCode.Conflict, "SUBJECT_IN_USE", await s.Admin.DeleteAsync($"/subjects/{s.Math}"));
    Assert.Equal(HttpStatusCode.NoContent, (await s.Admin.DeleteAsync($"/exams/{spare.Id}")).StatusCode);
  }

  [Fact]
  public async Task ExamDetailsAreValidated()
  {
    var classId = await _school.CreateClassAsync();
    await CreateExamAsync(classId);

    await HttpAssert.ErrorAsync(HttpStatusCode.Conflict, "EXAM_NAME_TAKEN",
        await PostExamAsync(classId, "Half yearly", 100));
    await HttpAssert.ErrorAsync(HttpStatusCode.BadRequest, "VALIDATION_ERROR", await PostExamAsync(classId, "Final", 0));
    await HttpAssert.ErrorAsync(HttpStatusCode.BadRequest, "VALIDATION_ERROR", await PostExamAsync(classId, " ", 100));
  }

  private sealed record School(
      string ClassId, HttpClient Admin, HttpClient Karim, HttpClient Nadia, Guid Math, Guid Bangla,
      HttpClient Rahim, Guid RahimId, Guid SalmaId);

  private async Task<School> CreateSchoolAsync()
  {
    var (admin, _) = await Factory.CreateAdminAsync();
    var (karim, karimUser) = await Factory.CreateTeacherAsync("karim@school.test");
    var (nadia, nadiaUser) = await Factory.CreateTeacherAsync("nadia@school.test", "Nadia Islam");
    var classId = await _school.CreateClassAsync();
    var section = await _school.CreateSectionAsync(classId);
    var math = await _school.CreateSubjectAsync(classId, "Math", karimUser.Id);
    var bangla = await _school.CreateSubjectAsync(classId, "Bangla", nadiaUser.Id);
    var (rahim, rahimId) = await _school.PlaceStudentAsync(classId, section.Id, "75000000000000001");
    var (_, salmaId) = await _school.PlaceStudentAsync(classId, section.Id, "75000000000000002", "Salma Begum");
    return new School(classId, admin, karim, nadia, math.Id, bangla.Id, rahim, rahimId, salmaId);
  }

  private Task<HttpResponseMessage> PostExamAsync(string classId, string name, int fullMarks) =>
      _school.Admin.PostAsJsonAsync($"/classes/{classId}/exams", new { name, heldOn = "2026-12-01", fullMarks });

  private async Task<ExamResponse> CreateExamAsync(string classId, string name = "Half yearly") =>
      await HttpAssert.ReadAsync<ExamResponse>(HttpStatusCode.Created, await PostExamAsync(classId, name, 100));

  private static Task<HttpResponseMessage> EnterAsync(
      HttpClient client, Guid exam, Guid subject, params (Guid Student, decimal Score)[] entries) =>
      client.PutAsJsonAsync($"/exams/{exam}/subjects/{subject}/marks",
          new { entries = entries.Select(e => new { studentId = e.Student, score = e.Score }) });

  private static async Task EnterOkAsync(
      HttpClient client, Guid exam, Guid subject, params (Guid Student, decimal Score)[] entries) =>
      Assert.Equal(HttpStatusCode.NoContent, (await EnterAsync(client, exam, subject, entries)).StatusCode);

  private static Task<HttpResponseMessage> PublishAsync(HttpClient admin, Guid exam) =>
      admin.PutAsync($"/exams/{exam}/publication", null);

  private static async Task PublishOkAsync(HttpClient admin, Guid exam) =>
      Assert.Equal(HttpStatusCode.NoContent, (await PublishAsync(admin, exam)).StatusCode);

  private static async Task<List<MyExamResponse>> GetMineAsync(HttpClient student) =>
      await HttpAssert.ReadAsync<List<MyExamResponse>>(HttpStatusCode.OK, await student.GetAsync("/me/results"));
}
