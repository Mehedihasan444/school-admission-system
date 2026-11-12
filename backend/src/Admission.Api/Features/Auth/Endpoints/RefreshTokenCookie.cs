namespace Admission.Features.Auth.Endpoints;

internal static class RefreshTokenCookie
{
  private const string Name = "refresh_token";
  private const string Path = "/auth";

  public static string? Read(HttpRequest request) => request.Cookies[Name];

  public static void Write(HttpContext context, string token, DateTimeOffset expiresAt) =>
      context.Response.Cookies.Append(Name, token, CreateOptions(context, expiresAt));

  public static void Delete(HttpContext context) =>
      context.Response.Cookies.Delete(Name, CreateOptions(context, null));

  private static CookieOptions CreateOptions(HttpContext context, DateTimeOffset? expiresAt) => new()
  {
    HttpOnly = true,
    Secure = context.Request.IsHttps,
    SameSite = SameSiteMode.Strict,
    Path = Path,
    Expires = expiresAt
  };
}
