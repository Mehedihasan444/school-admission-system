using Admission.Common.Errors;
using Admission.Common.RateLimiting;
using Admission.Features.Auth.Application;
using Admission.Features.Auth.Contracts;

namespace Admission.Features.Auth.Endpoints;

public static class LoginEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapPost("/auth/login", Handle)
          .RequireRateLimiting(RateLimitPolicies.Auth)
          .WithName("Login")
          .WithSummary("Sign in with email and password")
          .WithTags("Auth")
          .Produces<SessionResponse>()
          .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
          .Produces<ErrorResponse>(StatusCodes.Status429TooManyRequests);

  private static async Task<IResult> Handle(
      LoginRequest request,
      LoginHandler handler,
      HttpContext context,
      CancellationToken ct)
  {
    var session = await handler.Handle(request, ct);
    RefreshTokenCookie.Write(context, session.RefreshToken, session.RefreshTokenExpiresAt);
    return Results.Ok(session.Response);
  }
}
