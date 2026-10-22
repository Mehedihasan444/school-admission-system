using System.Net;
using System.Text.Json;
using Admission.Common.Options;
using Admission.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Admission.Tests.Features.Platform;

[Collection("Postgres")]
public class RateLimitTests(PostgresFixture fixture) : PostgresTestBase(fixture)
{
  private const string UnknownClassId = "00000000-0000-0000-0000-000000000001";

  [Fact]
  public async Task RepeatedAppliesFromOneStudentAreLimited()
  {
    var client = Factory.CreateClient().WithStudentId("60000000000000001");
    var api = new TestClient(client);

    for (var i = 0; i < PermitLimit; i++)
      Assert.Equal(HttpStatusCode.NotFound, (await api.ApplyRawAsync(UnknownClassId)).StatusCode);

    var limited = await api.ApplyRawAsync(UnknownClassId);

    Assert.Equal(HttpStatusCode.TooManyRequests, limited.StatusCode);
    Assert.NotNull(limited.Headers.RetryAfter);
    var body = JsonDocument.Parse(await limited.Content.ReadAsStringAsync()).RootElement;
    Assert.Equal("RATE_LIMITED", body.GetProperty("error").GetProperty("code").GetString());
  }

  [Fact]
  public async Task OneStudentDoesNotUseUpAnotherStudentsLimit()
  {
    var first = new TestClient(Factory.CreateClient().WithStudentId("60000000000000002"));
    for (var i = 0; i <= PermitLimit; i++)
      await first.ApplyRawAsync(UnknownClassId);

    var second = new TestClient(Factory.CreateClient().WithStudentId("60000000000000003"));

    Assert.Equal(HttpStatusCode.NotFound, (await second.ApplyRawAsync(UnknownClassId)).StatusCode);
  }

  private int PermitLimit => Factory.Services.GetRequiredService<AdmissionOptions>().ApplyRateLimitPermits;
}
