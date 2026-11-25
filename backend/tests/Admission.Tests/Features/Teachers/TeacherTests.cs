using System.Net;
using System.Net.Http.Json;
using Admission.Common.Paging;
using Admission.Domain;
using Admission.Features.Teachers.Contracts;
using Admission.Tests.Infrastructure;
using Xunit;

namespace Admission.Tests.Features.Teachers;

[Collection("Postgres")]
public class TeacherTests(PostgresFixture fixture) : PostgresTestBase(fixture)
{
  private HttpClient Admin => Factory.CreateClient().WithRole(UserRole.Admin);

  [Fact]
  public async Task NewTeacherHasAProfile()
  {
    var (client, user) = await Factory.CreateTeacherAsync("karim@school.test");

    var profile = await client.GetFromJsonAsync<TeacherResponse>("/me/teacher");

    Assert.Equal(user.Id, profile!.Id.ToString());
    Assert.Equal("karim@school.test", profile.Email);
  }

  [Fact]
  public async Task ListSearchesTeachersOnly()
  {
    await Factory.CreateTeacherAsync("karim@school.test");
    await Factory.CreateTeacherAsync("nadia@school.test", "Nadia Islam");

    Assert.Equal(2, (await ListAsync("/teachers")).Total);
    Assert.Equal("Nadia Islam", Assert.Single((await ListAsync("/teachers?search=NADIA")).Items).FullName);
  }

  [Fact]
  public async Task AdminUpdatesTheProfile()
  {
    var (client, user) = await Factory.CreateTeacherAsync("karim@school.test");

    var response = await Admin.PutAsJsonAsync($"/teachers/{user.Id}",
        new { fullName = "Karim Hossain", phone = "01812345678", subject = "Physics", joinedOn = "2020-01-15" });

    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    var profile = await client.GetFromJsonAsync<TeacherResponse>("/me/teacher");
    Assert.Equal("Karim Hossain", profile!.FullName);
    Assert.Equal("01812345678", profile.Phone);
    Assert.Equal("Physics", profile.Subject);
    Assert.Equal(new DateOnly(2020, 1, 15), profile.JoinedOn);
  }

  [Fact]
  public async Task InvalidPhoneIsRejected()
  {
    var (_, user) = await Factory.CreateTeacherAsync("karim@school.test");

    var response = await Admin.PutAsJsonAsync($"/teachers/{user.Id}", new { fullName = "Karim", phone = "123" });

    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
  }

  [Fact]
  public async Task UnknownTeacherIsNotFound()
  {
    Assert.Equal(HttpStatusCode.NotFound, (await Admin.GetAsync($"/teachers/{Guid.NewGuid()}")).StatusCode);
  }

  [Theory]
  [InlineData(UserRole.Teacher)]
  [InlineData(UserRole.Student)]
  public async Task OnlyAdminsManageTeachers(UserRole role)
  {
    var client = Factory.CreateClient().WithRole(role);

    Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/teachers")).StatusCode);
    var update = await client.PutAsJsonAsync($"/teachers/{Guid.NewGuid()}", new { fullName = "X" });
    Assert.Equal(HttpStatusCode.Forbidden, update.StatusCode);
  }

  private async Task<PagedResponse<TeacherResponse>> ListAsync(string path) =>
      await Admin.GetFromJsonAsync<PagedResponse<TeacherResponse>>(path)
      ?? throw new InvalidOperationException("Empty teacher list");
}
