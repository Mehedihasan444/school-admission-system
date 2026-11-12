using Admission.Features.Auth.Application;

namespace Admission.Features.Auth.Endpoints;

public static class LogoutEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapPost("/auth/logout", Handle)
          .WithName("Logout")
          .WithSummary("End the session on this device")
          .WithTags("Auth")
          .Produces(StatusCodes.Status204NoContent);

  private static async Task<IResult> Handle(
      RefreshTokenStore refreshTokens,
      HttpContext context,
      CancellationToken ct)
  {
    if (RefreshTokenCookie.Read(context.Request) is { Length: > 0 } token)
      await refreshTokens.ConsumeAsync(token, ct);

    RefreshTokenCookie.Delete(context);
    return Results.NoContent();
  }
}
