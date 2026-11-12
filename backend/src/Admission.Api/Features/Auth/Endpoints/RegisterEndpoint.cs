using Admission.Common.Errors;
using Admission.Common.RateLimiting;
using Admission.Features.Auth.Application;
using Admission.Features.Auth.Contracts;

namespace Admission.Features.Auth.Endpoints;

public static class RegisterEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapPost("/auth/register", Handle)
          .RequireRateLimiting(RateLimitPolicies.Auth)
          .WithName("Register")
          .WithSummary("Create a student account and sign in")
          .WithTags("Auth")
          .Produces<SessionResponse>(StatusCodes.Status201Created)
          .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
          .Produces<ErrorResponse>(StatusCodes.Status409Conflict)
          .Produces<ErrorResponse>(StatusCodes.Status429TooManyRequests);

  private static async Task<IResult> Handle(
      RegisterRequest request,
      RegisterStudentHandler handler,
      HttpContext context,
      CancellationToken ct)
  {
    var session = await handler.Handle(request, ct);
    RefreshTokenCookie.Write(context, session.RefreshToken, session.RefreshTokenExpiresAt);
    return Results.Created("/auth/me", session.Response);
  }
}
