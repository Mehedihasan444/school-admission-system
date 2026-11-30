using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace Admission.Tests.Infrastructure;

public static class HttpAssert
{
  public static async Task ErrorAsync(HttpStatusCode status, string code, HttpResponseMessage response)
  {
    Assert.Equal(status, response.StatusCode);
    var body = await response.Content.ReadFromJsonAsync<JsonElement>();
    Assert.Equal(code, body.GetProperty("error").GetProperty("code").GetString());
  }

  public static async Task<T> ReadAsync<T>(HttpStatusCode status, HttpResponseMessage response)
  {
    Assert.Equal(status, response.StatusCode);
    return await response.Content.ReadFromJsonAsync<T>(TestClient.JsonSerializerOptions)
        ?? throw new InvalidOperationException("Empty response body");
  }
}
