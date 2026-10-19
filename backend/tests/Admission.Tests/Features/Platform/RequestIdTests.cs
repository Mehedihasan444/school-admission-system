using Admission.Tests.Infrastructure;
using Xunit;

namespace Admission.Tests.Features.Platform;

[Collection("Postgres")]
public class RequestIdTests(PostgresFixture fixture) : PostgresTestBase(fixture)
{
  private const string HeaderName = "X-Request-Id";

  [Fact]
  public async Task EveryResponseCarriesARequestId()
  {
    var response = await Factory.CreateClient().GetAsync("/classes");

    Assert.False(string.IsNullOrWhiteSpace(response.Headers.GetValues(HeaderName).Single()));
  }

  [Fact]
  public async Task ValidIncomingRequestIdIsReused()
  {
    var client = Factory.CreateClient();
    client.DefaultRequestHeaders.Add(HeaderName, "checkout-42");

    var response = await client.GetAsync("/classes");

    Assert.Equal("checkout-42", response.Headers.GetValues(HeaderName).Single());
  }

  [Theory]
  [InlineData("has spaces in it")]
  [InlineData("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")]
  public async Task UnsafeIncomingRequestIdIsReplaced(string incoming)
  {
    var client = Factory.CreateClient();
    client.DefaultRequestHeaders.TryAddWithoutValidation(HeaderName, incoming);

    var response = await client.GetAsync("/classes");

    Assert.NotEqual(incoming, response.Headers.GetValues(HeaderName).Single());
  }
}
