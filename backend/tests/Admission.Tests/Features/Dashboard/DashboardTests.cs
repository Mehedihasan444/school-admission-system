using System.Net;
using System.Net.Http.Json;
using Admission.Common.Validation;
using Admission.Features.Dashboard.Contracts;
using Admission.Features.Fees.Contracts;
using Admission.Tests.Infrastructure;
using Xunit;

namespace Admission.Tests.Features.Dashboard;

[Collection("Postgres")]
public class DashboardTests : PostgresTestBase
{
  private readonly SchoolSetup _school;

  public DashboardTests(PostgresFixture fixture) : base(fixture) => _school = new SchoolSetup(Factory);

  [Fact]
  public async Task EmptySchoolIsAllZeros()
  {
    var (admin, _) = await Factory.CreateAdminAsync();

    Assert.Equal(
        new DashboardResponse(0, 0, 0, 0, 0, new AttendanceSummary(0, 0, 0), new FeeSummary(0, 0)),
        await GetAsync(admin));
  }

  [Fact]
  public async Task NumbersFollowTheSchool()
  {
    var (admin, _) = await Factory.CreateAdminAsync();
    await Factory.CreateTeacherAsync("karim@school.test");
    var classId = await _school.CreateClassAsync();
    var section = await _school.CreateSectionAsync(classId);
    var (_, rahim) = await _school.PlaceStudentAsync(classId, section.Id, "78000000000000001");
    var (_, salma) = await _school.PlaceStudentAsync(classId, section.Id, "78000000000000002", "Salma Begum");
    await Factory.RegisterStudentAsync("78000000000000003");

    var today = TimeProvider.System.GetToday();
    await EnsureOkAsync(admin.PutAsJsonAsync($"/sections/{section.Id}/attendance/{today:yyyy-MM-dd}", new
    {
      entries = new[] { new { studentId = rahim, status = "PRESENT" }, new { studentId = salma, status = "ABSENT" } }
    }));
    var fee = await HttpAssert.ReadAsync<FeeResponse>(HttpStatusCode.Created, await admin.PostAsJsonAsync(
        $"/classes/{classId}/fees", new { title = "January tuition", amount = 1500, dueOn = "2027-01-10" }));
    await EnsureOkAsync(admin.PostAsJsonAsync($"/fees/{fee.Id}/payments", new { studentId = rahim }));

    var dashboard = await GetAsync(admin);

    Assert.Equal((1, 1, 2, 2), (
        dashboard.ClassCount, dashboard.TeacherCount, dashboard.StudentCount, dashboard.ConfirmedSeats));
    Assert.True(dashboard.TotalSeats >= 2);
    Assert.Equal(new AttendanceSummary(1, 0, 1), dashboard.AttendanceToday);
    Assert.Equal(new FeeSummary(1500, 1500), dashboard.Fees);
  }

  [Fact]
  public async Task OnlyAdminsSeeIt()
  {
    var (teacher, _) = await Factory.CreateTeacherAsync("karim@school.test");

    Assert.Equal(HttpStatusCode.Forbidden, (await teacher.GetAsync("/dashboard")).StatusCode);
  }

  private static async Task<DashboardResponse> GetAsync(HttpClient admin) =>
      await HttpAssert.ReadAsync<DashboardResponse>(HttpStatusCode.OK, await admin.GetAsync("/dashboard"));

  private static async Task EnsureOkAsync(Task<HttpResponseMessage> request) =>
      (await request).EnsureSuccessStatusCode();
}
