using System.Net;
using System.Net.Http.Json;
using Admission.Domain;
using Admission.Features.Routine.Contracts;
using Admission.Tests.Infrastructure;
using Xunit;

namespace Admission.Tests.Features.Routine;

[Collection("Postgres")]
public class RoutineTests : PostgresTestBase
{
  private readonly SchoolSetup _school;

  public RoutineTests(PostgresFixture fixture) : base(fixture) => _school = new SchoolSetup(Factory);

  [Theory]
  [InlineData("09:00:00", "09:45:00")]
  [InlineData("09:15:00", "09:30:00")]
  [InlineData("08:30:00", "09:01:00")]
  public async Task SectionCannotHaveTwoPeriodsAtOnce(string startsAt, string endsAt)
  {
    var classId = await _school.CreateClassAsync();
    var section = await _school.CreateSectionAsync(classId);
    var math = await CreateSubjectAsync(classId, "Math", "karim");
    var bangla = await CreateSubjectAsync(classId, "Bangla", "nadia");
    await AddAsync(section.Id, math, "09:00:00", "09:45:00");

    await HttpAssert.ErrorAsync(HttpStatusCode.Conflict, "SECTION_BUSY",
        await _school.AddPeriodAsync(section.Id, bangla, startsAt, endsAt));
  }

  [Fact]
  public async Task BackToBackPeriodsAndOtherDaysAreAllowed()
  {
    var classId = await _school.CreateClassAsync();
    var section = await _school.CreateSectionAsync(classId);
    var math = await CreateSubjectAsync(classId, "Math", "karim");

    await AddAsync(section.Id, math, "09:45:00", "10:30:00");
    await AddAsync(section.Id, math, "09:00:00", "09:45:00");
    await AddAsync(section.Id, math, "09:00:00", "09:45:00", "MONDAY");

    var routine = await GetAsync(_school.Admin, $"/sections/{section.Id}/routine");
    Assert.Equal([DayOfWeek.Sunday, DayOfWeek.Sunday, DayOfWeek.Monday], routine.Select(p => p.Day));
    Assert.Equal(new TimeOnly(9, 0), routine[0].StartsAt);
  }

  [Fact]
  public async Task TeacherCannotBeInTwoClassesAtOnce()
  {
    var (_, karim) = await Factory.CreateTeacherAsync("karim@school.test");
    var results = new List<(Guid Section, Guid Subject)>();
    foreach (var name in new[] { "Class 6", "Class 7", "Class 8", "Class 9" })
    {
      var classId = await _school.CreateClassAsync(name);
      var section = await _school.CreateSectionAsync(classId);
      results.Add((section.Id, (await _school.CreateSubjectAsync(classId, "Math", karim.Id)).Id));
    }

    var responses = await Task.WhenAll(
        results.Select(r => _school.AddPeriodAsync(r.Section, r.Subject, "09:00:00", "09:45:00")));

    Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Created);
    foreach (var response in responses.Where(r => r.StatusCode != HttpStatusCode.Created))
      await HttpAssert.ErrorAsync(HttpStatusCode.Conflict, "TEACHER_BUSY", response);
  }

  [Fact]
  public async Task ChangingTheTeacherMovesPeriodsUnlessTheNewTeacherIsBusy()
  {
    var (karimClient, karim) = await Factory.CreateTeacherAsync("karim@school.test");
    var (nadiaClient, nadia) = await Factory.CreateTeacherAsync("nadia@school.test", "Nadia Islam");
    var classId = await _school.CreateClassAsync();
    var a = await _school.CreateSectionAsync(classId);
    var b = await _school.CreateSectionAsync(classId, "B");
    var math = await _school.CreateSubjectAsync(classId, "Math", karim.Id);
    var bangla = await _school.CreateSubjectAsync(classId, "Bangla", nadia.Id);
    await AddAsync(a.Id, math.Id, "09:00:00", "09:45:00");
    var clash = await AddAsync(b.Id, bangla.Id, "09:30:00", "10:00:00");

    var update = new { name = "Math", teacherId = nadia.Id };
    await HttpAssert.ErrorAsync(HttpStatusCode.Conflict, "TEACHER_BUSY",
        await _school.Admin.PutAsJsonAsync($"/subjects/{math.Id}", update));
    Assert.Single(await GetAsync(karimClient, "/me/routine"));

    await _school.Admin.DeleteAsync($"/routine/{clash.Id}");
    (await _school.Admin.PutAsJsonAsync($"/subjects/{math.Id}", update)).EnsureSuccessStatusCode();
    Assert.Empty(await GetAsync(karimClient, "/me/routine"));
    Assert.Equal("Math", Assert.Single(await GetAsync(nadiaClient, "/me/routine")).SubjectName);
  }

  [Fact]
  public async Task StudentSeesTheRoutineOfTheirOwnSection()
  {
    var classId = await _school.CreateClassAsync();
    var a = await _school.CreateSectionAsync(classId);
    var b = await _school.CreateSectionAsync(classId, "B");
    var math = await CreateSubjectAsync(classId, "Math", "karim");
    await AddAsync(a.Id, math, "09:00:00", "09:45:00");
    await AddAsync(b.Id, math, "10:00:00", "10:45:00");
    var (client, user) = await Factory.RegisterStudentAsync("73000000000000001");
    await client.AdmitAsync(classId);
    Assert.Empty(await GetAsync(client, "/me/routine"));

    await _school.Admin.PutAsync($"/sections/{b.Id}/students/{user.Id}", null);

    var period = Assert.Single(await GetAsync(client, "/me/routine"));
    Assert.Equal("B", period.SectionName);
    Assert.Equal("Class 6", period.ClassName);
  }

  [Fact]
  public async Task SubjectMustBelongToTheClassAndHaveATeacher()
  {
    var classId = await _school.CreateClassAsync();
    var section = await _school.CreateSectionAsync(classId);
    var unassigned = await _school.CreateSubjectAsync(classId, "Art", null);
    var elsewhere = await CreateSubjectAsync(await _school.CreateClassAsync("Class 7"), "Math", "karim");

    await HttpAssert.ErrorAsync(HttpStatusCode.Conflict, "SUBJECT_HAS_NO_TEACHER",
        await _school.AddPeriodAsync(section.Id, unassigned.Id, "09:00:00", "09:45:00"));
    await HttpAssert.ErrorAsync(HttpStatusCode.NotFound, "SUBJECT_NOT_FOUND",
        await _school.AddPeriodAsync(section.Id, elsewhere, "09:00:00", "09:45:00"));
  }

  [Theory]
  [InlineData("SUNDAY", "09:45:00", "09:00:00")]
  [InlineData("SUNDAY", "09:00:00", "09:00:00")]
  [InlineData("SUNDAY", "09:00:30", "09:45:00")]
  [InlineData("SUNDAY", "nine", "09:45:00")]
  [InlineData("SOMEDAY", "09:00:00", "09:45:00")]
  public async Task InvalidTimesAreRejected(string day, string startsAt, string endsAt)
  {
    await HttpAssert.ErrorAsync(HttpStatusCode.BadRequest, "VALIDATION_ERROR",
        await _school.AddPeriodAsync(Guid.NewGuid(), Guid.NewGuid(), startsAt, endsAt, day));
  }

  [Fact]
  public async Task OnlyAdminsChangeTheRoutine()
  {
    var teacher = Factory.CreateClient().WithRole(UserRole.Teacher);

    Assert.Equal(HttpStatusCode.Forbidden, (await teacher.DeleteAsync($"/routine/{Guid.NewGuid()}")).StatusCode);
    Assert.Equal(HttpStatusCode.Forbidden,
        (await teacher.PostAsJsonAsync($"/sections/{Guid.NewGuid()}/routine", new { })).StatusCode);
  }

  private async Task<Guid> CreateSubjectAsync(string classId, string name, string teacher)
  {
    var (_, user) = await Factory.CreateTeacherAsync($"{teacher}@school.test");
    return (await _school.CreateSubjectAsync(classId, name, user.Id)).Id;
  }

  private async Task<PeriodResponse> AddAsync(
      Guid sectionId, Guid subjectId, string startsAt, string endsAt, string day = "SUNDAY") =>
      await HttpAssert.ReadAsync<PeriodResponse>(HttpStatusCode.Created,
          await _school.AddPeriodAsync(sectionId, subjectId, startsAt, endsAt, day));

  private static async Task<List<PeriodResponse>> GetAsync(HttpClient client, string path) =>
      await HttpAssert.ReadAsync<List<PeriodResponse>>(HttpStatusCode.OK, await client.GetAsync(path));
}
