using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Admission.Domain;
using Admission.Features.Auth.Contracts;
using Admission.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Admission.Tests.Features.Auth;

[Collection("Postgres")]
public class AuthTests(PostgresFixture fixture) : PostgresTestBase(fixture)
{
  private const string Email = "rahim@example.com";
  private const string StudentId = "70000000000000001";

  [Fact]
  public async Task RegisterSignsTheStudentIn()
  {
    var client = Factory.CreateClient();

    var response = await RegisterAsync(client);

    Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    var session = await ReadSessionAsync(response);
    Assert.Equal(UserRole.Student, session.User.Role);
    Assert.Equal(StudentId, session.User.StudentId);

    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);
    Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/auth/me")).StatusCode);
  }

  [Fact]
  public async Task PasswordIsStoredAsAHash()
  {
    await RegisterAsync(Factory.CreateClient());

    await using var db = Fixture.CreateDbContext();
    var user = await db.Users.SingleAsync(u => u.Email == Email);
    Assert.DoesNotContain(TestAccounts.Password, user.PasswordHash, StringComparison.Ordinal);
  }

  [Theory]
  [InlineData("", Email, TestAccounts.Password, StudentId, "VALIDATION_ERROR")]
  [InlineData("Rahim", "not-an-email", TestAccounts.Password, StudentId, "VALIDATION_ERROR")]
  [InlineData("Rahim", Email, "short", StudentId, "VALIDATION_ERROR")]
  [InlineData("Rahim", Email, TestAccounts.Password, "123", "INVALID_STUDENT_ID")]
  [InlineData("Rahim", Email, TestAccounts.Password, "1234567890123456", "INVALID_STUDENT_ID")]
  [InlineData("Rahim", Email, TestAccounts.Password, "123456789012345678", "INVALID_STUDENT_ID")]
  [InlineData("Rahim", Email, TestAccounts.Password, "abcdefghijklmnopq", "INVALID_STUDENT_ID")]
  [InlineData("Rahim", Email, TestAccounts.Password, "১২৩৪৫৬৭৮৯০১২৩৪৫৬৭", "INVALID_STUDENT_ID")]
  public async Task InvalidRegistrationIsRejected(
      string fullName, string email, string password, string studentId, string code)
  {
    var response = await Factory.CreateClient()
        .PostAsJsonAsync("/auth/register", new { fullName, email, password, studentId });

    await AssertErrorAsync(response, HttpStatusCode.BadRequest, code);
  }

  [Fact]
  public async Task MalformedJsonIsRejected()
  {
    var response = await Factory.CreateClient()
        .PostAsync("/auth/login", new StringContent("{ nope", Encoding.UTF8, "application/json"));

    await AssertErrorAsync(response, HttpStatusCode.BadRequest, "VALIDATION_ERROR");
  }

  [Theory]
  [InlineData("RAHIM@example.com", "70000000000000002", "EMAIL_TAKEN")]
  [InlineData("karim@example.com", StudentId, "STUDENT_ID_TAKEN")]
  public async Task DuplicateAccountIsRejected(string email, string studentId, string code)
  {
    var client = Factory.CreateClient();
    await RegisterAsync(client);

    var response = await RegisterAsync(client, email, studentId);

    await AssertErrorAsync(response, HttpStatusCode.Conflict, code);
  }

  [Theory]
  [InlineData(Email, "wrong-password")]
  [InlineData("nobody@example.com", TestAccounts.Password)]
  public async Task WrongCredentialsGetTheSameError(string email, string password)
  {
    var client = Factory.CreateClient();
    await RegisterAsync(client);

    var response = await client.PostAsJsonAsync("/auth/login", new { email, password });

    await AssertErrorAsync(response, HttpStatusCode.Unauthorized, "INVALID_CREDENTIALS");
  }

  [Fact]
  public async Task ConfiguredAdminCanSignIn()
  {
    var response = await Factory.CreateClient()
        .PostAsJsonAsync("/auth/login", new { email = TestAccounts.AdminEmail, password = TestAccounts.Password });

    Assert.Equal(UserRole.Admin, (await ReadSessionAsync(response)).User.Role);
  }

  [Fact]
  public async Task AccessTokenExpires()
  {
    var client = Factory.CreateClient();
    var session = await ReadSessionAsync(await RegisterAsync(client));
    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);

    Factory.GetTimeProvider().Advance(TimeSpan.FromMinutes(16));

    await AssertErrorAsync(await client.GetAsync("/auth/me"), HttpStatusCode.Unauthorized, "UNAUTHENTICATED");
  }

  [Fact]
  public async Task RefreshTokenWorksOnce()
  {
    var response = await RegisterAsync(Factory.CreateClient());
    var cookie = GetRefreshCookie(response);

    var results = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => RefreshAsync(cookie)));

    Assert.Single(results, r => r.StatusCode == HttpStatusCode.OK);
    Assert.Equal(4, results.Count(r => r.StatusCode == HttpStatusCode.Unauthorized));
  }

  [Fact]
  public async Task RefreshTokenExpires()
  {
    var cookie = GetRefreshCookie(await RegisterAsync(Factory.CreateClient()));

    Factory.GetTimeProvider().Advance(TimeSpan.FromDays(8));

    Assert.Equal(HttpStatusCode.Unauthorized, (await RefreshAsync(cookie)).StatusCode);
  }

  [Fact]
  public async Task RefreshCookieIsHiddenFromScripts()
  {
    var response = await RegisterAsync(Factory.CreateClient());

    var header = response.Headers.GetValues("Set-Cookie").Single();
    Assert.Contains("httponly", header, StringComparison.OrdinalIgnoreCase);
    Assert.Contains("samesite=strict", header, StringComparison.OrdinalIgnoreCase);
  }

  [Fact]
  public async Task LogoutEndsTheSession()
  {
    var client = Factory.CreateClient();
    var cookie = GetRefreshCookie(await RegisterAsync(client));

    Assert.Equal(HttpStatusCode.NoContent, (await client.PostAsync("/auth/logout", null)).StatusCode);

    Assert.Equal(HttpStatusCode.Unauthorized, (await RefreshAsync(cookie)).StatusCode);
  }

  private static Task<HttpResponseMessage> RegisterAsync(
      HttpClient client, string email = Email, string studentId = StudentId) =>
      client.PostAsJsonAsync("/auth/register",
          new { fullName = "Rahim Uddin", email, password = TestAccounts.Password, studentId });

  private async Task<HttpResponseMessage> RefreshAsync(string cookie)
  {
    using var request = new HttpRequestMessage(HttpMethod.Post, "/auth/refresh");
    request.Headers.Add("Cookie", cookie);
    return await Factory.CreateClient().SendAsync(request);
  }

  private static string GetRefreshCookie(HttpResponseMessage response) =>
      response.Headers.GetValues("Set-Cookie").Single().Split(';')[0];

  private static async Task<SessionResponse> ReadSessionAsync(HttpResponseMessage response) =>
      await response.Content.ReadFromJsonAsync<SessionResponse>(TestClient.JsonSerializerOptions)
      ?? throw new InvalidOperationException("Empty session response");

  private static async Task AssertErrorAsync(HttpResponseMessage response, HttpStatusCode status, string code)
  {
    Assert.Equal(status, response.StatusCode);
    var body = await response.Content.ReadFromJsonAsync<JsonElement>();
    Assert.Equal(code, body.GetProperty("error").GetProperty("code").GetString());
  }
}
