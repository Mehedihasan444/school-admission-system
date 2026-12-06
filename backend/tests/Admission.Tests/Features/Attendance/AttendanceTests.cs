using System.Net;
using System.Net.Http.Json;
using Admission.Domain;
using Admission.Features.Attendance.Contracts;
using Admission.Features.Sections.Contracts;
using Admission.Tests.Infrastructure;
using Xunit;

namespace Admission.Tests.Features.Attendance;

[Collection("Postgres")]
public class AttendanceTests : PostgresTestBase
{
  private const string Rahim = "74000000000000001";
  private const string Salma = "74000000000000002";

  private readonly SchoolSetup _school;

  public AttendanceTests(PostgresFixture fixture) : base(fixture) => _school = new SchoolSetup(Factory);

  [Fact]
  public async Task TeacherMarksAndCorrectsTheirSection()
  {
    var (classId, section, teacher) = await CreateTaughtSectionAsync();
    var (student, rahim) = await _school.PlaceStudentAsync(classId, section, Rahim);
    var (_, salma) = await _school.PlaceStudentAsync(classId, section, Salma, "Salma Begum");
    Assert.All(await GetDayAsync(teacher, section), row => Assert.Null(row.Status));

    await MarkOkAsync(teacher, section, (rahim, "ABSENT"), (salma, "PRESENT"));
    await MarkOkAsync(teacher, section, (rahim, "LATE"));

    Assert.Equal([AttendanceStatus.Late, AttendanceStatus.Present],
        (await GetDayAsync(teacher, section)).Select(row => row.Status!.Value));
    var mine = await HttpAssert.ReadAsync<MyAttendanceResponse>(HttpStatusCode.OK, await student.GetAsync("/me/attendance"));
    Assert.Equal((0, 0, 1), (mine.Present, mine.Absent, mine.Late));
    Assert.Equal("A", Assert.Single(mine.Recent).SectionName);
  }

  [Fact]
  public async Task OtherTeachersAreRefused()
  {
    var (classId, section, teacher) = await CreateTaughtSectionAsync();
    var (_, rahim) = await _school.PlaceStudentAsync(classId, section, Rahim);
    var (other, _) = await Factory.CreateTeacherAsync("nadia@school.test", "Nadia Islam");

    await HttpAssert.ErrorAsync(HttpStatusCode.Forbidden, "NOT_YOUR_SECTION", await other.GetAsync(Path(section)));
    await HttpAssert.ErrorAsync(HttpStatusCode.Forbidden, "NOT_YOUR_SECTION",
        await MarkAsync(other, section, (rahim, "PRESENT")));
    Assert.Empty((await other.GetFromJsonAsync<List<MySectionResponse>>("/me/sections"))!);
    Assert.Equal(section, Assert.Single((await teacher.GetFromJsonAsync<List<MySectionResponse>>("/me/sections"))!).Id);
  }

  [Fact]
  public async Task AdminMarksAnySection()
  {
    var (admin, _) = await Factory.CreateAdminAsync();
    var (classId, section, _) = await CreateTaughtSectionAsync();
    var (_, rahim) = await _school.PlaceStudentAsync(classId, section, Rahim);

    await MarkOkAsync(admin, section, (rahim, "PRESENT"));
  }

  [Fact]
  public async Task StudentsOfOtherSectionsAreRejected()
  {
    var (classId, section, teacher) = await CreateTaughtSectionAsync();
    var other = await _school.CreateSectionAsync(classId, "B");
    var (_, rahim) = await _school.PlaceStudentAsync(classId, section, Rahim);
    var (_, salma) = await _school.PlaceStudentAsync(classId, other.Id, Salma);

    await HttpAssert.ErrorAsync(HttpStatusCode.Conflict, "STUDENT_NOT_IN_SECTION",
        await MarkAsync(teacher, section, (rahim, "PRESENT"), (salma, "PRESENT")));

    Assert.Null(Assert.Single(await GetDayAsync(teacher, section)).Status);
  }

  [Fact]
  public async Task InvalidRequestsAreRejected()
  {
    var (classId, section, teacher) = await CreateTaughtSectionAsync();
    var (_, rahim) = await _school.PlaceStudentAsync(classId, section, Rahim);
    var entry = new { studentId = rahim, status = "PRESENT" };

    await AssertInvalidAsync(teacher, Path(section, Today.AddDays(1)), new { entries = new[] { entry } });
    await AssertInvalidAsync(teacher, Path(section), new { entries = new[] { entry, entry } });
    await AssertInvalidAsync(teacher, Path(section), new { entries = Array.Empty<object>() });
    await AssertInvalidAsync(teacher, Path(section), new { entries = new[] { new { studentId = rahim } } });
    await AssertInvalidAsync(teacher, Path(section), new { entries = new object?[] { null } });
    await AssertInvalidAsync(teacher, $"/sections/{section}/attendance/someday", new { entries = new[] { entry } });
  }

  [Fact]
  public async Task TwoPeopleCanSaveTheSameDayAtOnce()
  {
    var (classId, section, teacher) = await CreateTaughtSectionAsync();
    var (_, rahim) = await _school.PlaceStudentAsync(classId, section, Rahim);
    var (_, salma) = await _school.PlaceStudentAsync(classId, section, Salma);

    var responses = await Task.WhenAll(Enumerable.Range(0, 20).Select(i => i % 2 == 0
        ? MarkAsync(teacher, section, (rahim, "PRESENT"), (salma, "ABSENT"))
        : MarkAsync(teacher, section, (salma, "LATE"), (rahim, "LATE"))));

    Assert.All(responses, r => Assert.Equal(HttpStatusCode.NoContent, r.StatusCode));
  }

  private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow.AddHours(6));

  private static string Path(Guid section, DateOnly? date = null) =>
      $"/sections/{section}/attendance/{date ?? Today:yyyy-MM-dd}";

  private async Task<(string ClassId, Guid Section, HttpClient Teacher)> CreateTaughtSectionAsync()
  {
    var (client, teacher) = await Factory.CreateTeacherAsync("karim@school.test");
    var classId = await _school.CreateClassAsync();
    var section = await _school.CreateSectionAsync(classId);
    var math = await _school.CreateSubjectAsync(classId, "Math", teacher.Id);
    (await _school.AddPeriodAsync(section.Id, math.Id, "09:00:00", "09:45:00")).EnsureSuccessStatusCode();
    return (classId, section.Id, client);
  }

  private static Task<HttpResponseMessage> MarkAsync(
      HttpClient client, Guid section, params (Guid Student, string Status)[] entries) =>
      client.PutAsJsonAsync(Path(section),
          new { entries = entries.Select(e => new { studentId = e.Student, status = e.Status }) });

  private static async Task MarkOkAsync(
      HttpClient client, Guid section, params (Guid Student, string Status)[] entries) =>
      Assert.Equal(HttpStatusCode.NoContent, (await MarkAsync(client, section, entries)).StatusCode);

  private static async Task<List<AttendanceRow>> GetDayAsync(HttpClient client, Guid section) =>
      await HttpAssert.ReadAsync<List<AttendanceRow>>(HttpStatusCode.OK, await client.GetAsync(Path(section)));

  private static async Task AssertInvalidAsync(HttpClient client, string path, object body) =>
      await HttpAssert.ErrorAsync(HttpStatusCode.BadRequest, "VALIDATION_ERROR", await client.PutAsJsonAsync(path, body));
}
