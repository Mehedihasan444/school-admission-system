using Admission.Common.Errors;
using Admission.Common.RateLimiting;
using Admission.Domain;
using Admission.Features.Auth.Application;
using Admission.Features.Auth.Contracts;

namespace Admission.Features.Auth.Endpoints;

public static class DemoLoginEndpoint
{
  public static void Map(IEndpointRouteBuilder app)
  {
    app.MapGet("/auth/demo", ListRoles)
        .WithName("ListDemoRoles")
        .WithSummary("Roles that have a demo account, empty when the demo is off")
        .WithTags("Auth")
        .Produces<IReadOnlyList<UserRole>>();

    app.MapPost("/auth/demo", Handle)
        .RequireRateLimiting(RateLimitPolicies.Auth)
        .WithName("DemoLogin")
        .WithSummary("Sign in to the demo account of a role")
        .WithTags("Auth")
        .Produces<SessionResponse>()
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
        .Produces<ErrorResponse>(StatusCodes.Status429TooManyRequests);
  }

  private static async Task<IResult> ListRoles(DemoLoginHandler handler, CancellationToken ct) =>
      Results.Ok(await handler.ListRolesAsync(ct));

  private static async Task<IResult> Handle(
      DemoLoginRequest request,
      DemoLoginHandler handler,
      HttpContext context,
      CancellationToken ct)
  {
    var session = await handler.Handle(request, ct);
    RefreshTokenCookie.Write(context, session.RefreshToken, session.RefreshTokenExpiresAt);
    return Results.Ok(session.Response);
  }
}
