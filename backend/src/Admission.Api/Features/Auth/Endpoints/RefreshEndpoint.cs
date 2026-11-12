using Admission.Common.Errors;
using Admission.Features.Auth.Application;
using Admission.Features.Auth.Contracts;

namespace Admission.Features.Auth.Endpoints;

public static class RefreshEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapPost("/auth/refresh", Handle)
          .WithName("RefreshSession")
          .WithSummary("Exchange the refresh cookie for a new session")
          .WithTags("Auth")
          .Produces<SessionResponse>()
          .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized);

  private static async Task<IResult> Handle(
      RefreshSessionHandler handler,
      HttpContext context,
      CancellationToken ct)
  {
    var session = await handler.Handle(RefreshTokenCookie.Read(context.Request), ct);
    RefreshTokenCookie.Write(context, session.RefreshToken, session.RefreshTokenExpiresAt);
    return Results.Ok(session.Response);
  }
}
