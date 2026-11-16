using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Admission.Domain;
using Admission.Tests.Infrastructure;
using Xunit;

namespace Admission.Tests.Features.Auth;

[Collection("Postgres")]
public class CreateStaffTests(PostgresFixture fixture) : PostgresTestBase(fixture)
{
  private const string Email = "teacher@school.test";

  [Theory]
  [InlineData("TEACHER")]
  [InlineData("ADMIN")]
  public async Task CreatedStaffCanSignIn(string role)
  {
    var created = await CreateAsync(UserRole.Admin, role);
    Assert.Equal(HttpStatusCode.Created, created.StatusCode);

    var login = await Factory.CreateClient()
        .PostAsJsonAsync("/auth/login", new { email = Email, password = TestAccounts.Password });

    Assert.Equal(HttpStatusCode.OK, login.StatusCode);
    var body = await login.Content.ReadFromJsonAsync<JsonElement>();
    Assert.Equal(role, body.GetProperty("user").GetProperty("role").GetString());
  }

  [Theory]
  [InlineData("STUDENT")]
  [InlineData("PRINCIPAL")]
  [InlineData("1")]
  [InlineData(null)]
  public async Task OnlyStaffRolesAreAccepted(string? role)
  {
    var response = await CreateAsync(UserRole.Admin, role);

    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
  }

  [Theory]
  [InlineData(UserRole.Teacher)]
  [InlineData(UserRole.Student)]
  public async Task OnlyAdminsCreateStaff(UserRole caller)
  {
    var response = await CreateAsync(caller, "TEACHER");

    Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
  }

  private Task<HttpResponseMessage> CreateAsync(UserRole caller, string? role) =>
      Factory.CreateClient().WithRole(caller).PostAsJsonAsync("/users",
          new { fullName = "Karim Ahmed", email = Email, password = TestAccounts.Password, role });
}
