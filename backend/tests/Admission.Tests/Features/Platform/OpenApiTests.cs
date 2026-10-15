using System.Net;
using System.Text.Json;
using Admission.Tests.Infrastructure;
using Xunit;

namespace Admission.Tests.Features.Platform;

[Collection("Postgres")]
public class OpenApiTests(PostgresFixture fixture) : PostgresTestBase(fixture)
{
  [Fact]
  public async Task DocumentListsEveryContractOperation()
  {
    var paths = (await GetDocumentAsync()).GetProperty("paths");

    Assert.True(paths.GetProperty("/classes").TryGetProperty("post", out _));
    Assert.True(paths.GetProperty("/classes").TryGetProperty("get", out _));
    Assert.True(paths.GetProperty("/classes/{classId}").TryGetProperty("get", out _));
    Assert.True(paths.GetProperty("/classes/{classId}/holds").TryGetProperty("post", out _));
    Assert.True(paths.GetProperty("/holds/{holdId}").TryGetProperty("get", out _));
    Assert.True(paths.GetProperty("/holds/{holdId}").TryGetProperty("delete", out _));
    Assert.True(paths.GetProperty("/holds/{holdId}/confirm").TryGetProperty("post", out _));
    Assert.True(paths.GetProperty("/me/holds").TryGetProperty("get", out _));
  }

  [Fact]
  public async Task StudentHeaderIsDocumentedOnlyWhereItIsRequired()
  {
    var paths = (await GetDocumentAsync()).GetProperty("paths");

    Assert.True(DocumentsStudentHeader(paths.GetProperty("/me/holds").GetProperty("get")));
    Assert.True(DocumentsStudentHeader(paths.GetProperty("/classes/{classId}/holds").GetProperty("post")));
    Assert.False(DocumentsStudentHeader(paths.GetProperty("/holds/{holdId}").GetProperty("get")));
  }

  [Fact]
  public async Task CreateClassDocumentsItsRequestBody()
  {
    var paths = (await GetDocumentAsync()).GetProperty("paths");

    var createClass = paths.GetProperty("/classes").GetProperty("post");

    Assert.True(createClass.GetProperty("requestBody").GetProperty("content")
        .TryGetProperty("application/json", out _));
  }

  [Fact]
  public async Task ApiReferencePageIsServed()
  {
    var response = await Factory.CreateClient().GetAsync("/docs");

    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
  }

  private async Task<JsonElement> GetDocumentAsync()
  {
    var json = await Factory.CreateClient().GetStringAsync("/openapi/v1.json");
    return JsonDocument.Parse(json).RootElement;
  }

  private static bool DocumentsStudentHeader(JsonElement operation) =>
      operation.TryGetProperty("parameters", out var parameters) &&
      parameters.EnumerateArray().Any(p => p.GetProperty("name").GetString() == "X-Student-Id");
}
