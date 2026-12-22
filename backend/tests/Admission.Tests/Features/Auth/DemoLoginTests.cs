using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Admission.Common.Accounts;
using Admission.Common.Options;
using Admission.Domain;
using Admission.Features.Auth.Contracts;
using Admission.Infrastructure.Persistence.Demo;
using Admission.Tests.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Admission.Tests.Features.Auth;

[Collection("Postgres")]
public class DemoLoginTests(PostgresFixture fixture) : PostgresTestBase(fixture)
{
  [Theory]
  [InlineData("ADMIN", "/notices", "/teachers", "/students")]
  [InlineData("TEACHER", "/me/routine", "/me/sections", "/me/subjects", "/notices")]
  [InlineData("STUDENT", "/me/holds", "/me/routine", "/me/results", "/me/fees", "/notices")]
  public async Task EveryRoleOpensWithSomethingToShow(string role, params string[] pages)
  {
    await using var demo = WithDemoAccounts();
    var client = demo.CreateClient();

    var response = await client.PostAsJsonAsync("/auth/demo", new { role });

    var session = await HttpAssert.ReadAsync<SessionResponse>(HttpStatusCode.OK, response);
    Assert.Equal(role, session.User.Role.ToString().ToUpperInvariant());
    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);
    foreach (var page in pages)
    {
      var body = await client.GetFromJsonAsync<JsonElement>(page);
      var items = body.ValueKind == JsonValueKind.Array ? body : body.GetProperty("items");
      Assert.True(items.GetArrayLength() > 0, page);
    }
  }

  [Fact]
  public async Task RolesAreListedOnlyWhenTheDemoIsOn()
  {
    await using var demo = WithDemoAccounts();

    Assert.Equal(["ADMIN", "TEACHER", "STUDENT"], await ListRolesAsync(demo.CreateClient()));
    Assert.Empty(await ListRolesAsync(Factory.CreateClient()));
  }

  [Fact]
  public async Task TurningTheDemoOffClosesTheAccounts()
  {
    await SeedAsync();

    var response = await Factory.CreateClient().PostAsJsonAsync("/auth/demo", new { role = "ADMIN" });

    await HttpAssert.ErrorAsync(HttpStatusCode.NotFound, "DEMO_NOT_AVAILABLE", response);
  }

  [Fact]
  public async Task UnknownRoleIsRejected()
  {
    var response = await Factory.CreateClient().PostAsJsonAsync("/auth/demo", new { role = "OWNER" });

    await HttpAssert.ErrorAsync(HttpStatusCode.BadRequest, "VALIDATION_ERROR", response);
  }

  [Fact]
  public async Task StudentWithADemoEmailDoesNotBecomeTheDemoAdmin()
  {
    var registered = await Factory.CreateClient().PostAsJsonAsync("/auth/register", new
    {
      fullName = "Rahim Uddin",
      email = DemoAccounts.Emails[UserRole.Admin],
      password = TestAccounts.Password,
      studentId = "70000000000000009"
    });
    registered.EnsureSuccessStatusCode();

    await using var demo = WithDemoAccounts();
    var response = await demo.CreateClient().PostAsJsonAsync("/auth/demo", new { role = "ADMIN" });

    await HttpAssert.ErrorAsync(HttpStatusCode.NotFound, "DEMO_NOT_AVAILABLE", response);
  }

  [Fact]
  public async Task ParallelStartsAddTheDemoOnce()
  {
    await Task.WhenAll(SeedAsync(), SeedAsync(), SeedAsync());

    await using var db = Fixture.CreateDbContext();
    Assert.Equal(1, await db.Classes.CountAsync());
    Assert.Equal(DemoPeople.StudentIds.Length, await db.StudentProfiles.CountAsync());
  }

  private WebApplicationFactory<Program> WithDemoAccounts() =>
      Factory.WithWebHostBuilder(builder => builder.ConfigureServices(services =>
          services.PostConfigure<AuthOptions>(options => options.DemoAccounts = true)));

  private static async Task<string[]> ListRolesAsync(HttpClient client) =>
      await client.GetFromJsonAsync<string[]>("/auth/demo") ?? [];

  private async Task SeedAsync()
  {
    await using var db = Fixture.CreateDbContext();
    await new DemoSchoolSeeder(db, new PasswordHasher<User>(), TimeProvider.System).SeedAsync(CancellationToken.None);
  }
}
