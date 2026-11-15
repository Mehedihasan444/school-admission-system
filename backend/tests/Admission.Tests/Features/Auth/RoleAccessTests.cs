using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Admission.Domain;
using Admission.Tests.Infrastructure;
using Xunit;

namespace Admission.Tests.Features.Auth;

[Collection("Postgres")]
public class RoleAccessTests(PostgresFixture fixture) : PostgresTestBase(fixture)
{
  private const string AnyId = "00000000-0000-0000-0000-000000000001";

  public static TheoryData<string, string> ProtectedEndpoints => new()
  {
    { "POST", "/classes" },
    { "POST", $"/classes/{AnyId}/holds" },
    { "POST", $"/holds/{AnyId}/confirm" },
    { "DELETE", $"/holds/{AnyId}" },
    { "GET", "/me/holds" },
    { "GET", "/auth/me" }
  };

  [Theory]
  [MemberData(nameof(ProtectedEndpoints))]
  public async Task AnonymousCallerGets401(string method, string path)
  {
    var response = await SendAsync(Factory.CreateClient(), method, path);

    await AssertErrorAsync(response, HttpStatusCode.Unauthorized, "UNAUTHENTICATED");
  }

  [Theory]
  [InlineData(UserRole.Teacher)]
  [InlineData(UserRole.Student)]
  public async Task OnlyAdminsCreateClasses(UserRole role)
  {
    var response = await SendAsync(Factory.CreateClient().WithRole(role), "POST", "/classes");

    await AssertErrorAsync(response, HttpStatusCode.Forbidden, "FORBIDDEN");
  }

  [Theory]
  [InlineData(UserRole.Admin)]
  [InlineData(UserRole.Teacher)]
  public async Task OnlyStudentsApply(UserRole role)
  {
    var response = await SendAsync(Factory.CreateClient().WithRole(role), "POST", $"/classes/{AnyId}/holds");

    await AssertErrorAsync(response, HttpStatusCode.Forbidden, "FORBIDDEN");
  }

  [Fact]
  public async Task TokenSignedWithAnotherKeyIsRejected()
  {
    var client = Factory.CreateClient().WithRole(UserRole.Admin);
    var token = client.DefaultRequestHeaders.Authorization!.Parameter!;
    var signature = token.LastIndexOf('.') + 1;
    var forged = token[..signature] + new string(token[signature..].Reverse().ToArray());
    client.DefaultRequestHeaders.Authorization = new("Bearer", forged);

    Assert.Equal(HttpStatusCode.Unauthorized, (await SendAsync(client, "POST", "/classes")).StatusCode);
  }

  [Fact]
  public async Task ClassListIsPublic()
  {
    Assert.Equal(HttpStatusCode.OK, (await Factory.CreateClient().GetAsync("/classes")).StatusCode);
  }

  private static async Task<HttpResponseMessage> SendAsync(HttpClient client, string method, string path)
  {
    using var request = new HttpRequestMessage(new HttpMethod(method), path);
    return await client.SendAsync(request);
  }

  private static async Task AssertErrorAsync(HttpResponseMessage response, HttpStatusCode status, string code)
  {
    Assert.Equal(status, response.StatusCode);
    var body = await response.Content.ReadFromJsonAsync<JsonElement>();
    Assert.Equal(code, body.GetProperty("error").GetProperty("code").GetString());
  }
}
