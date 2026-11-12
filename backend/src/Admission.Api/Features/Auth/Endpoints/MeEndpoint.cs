using Admission.Common.Auth;
using Admission.Features.Auth.Application;
using Admission.Features.Auth.Contracts;

namespace Admission.Features.Auth.Endpoints;

public static class MeEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapGet("/auth/me", Handle)
          .RequireSignIn()
          .WithName("GetCurrentUser")
          .WithSummary("Get the signed-in user")
          .WithTags("Auth")
          .Produces<UserResponse>();

  private static async Task<IResult> Handle(CurrentUserQuery query, CancellationToken ct) =>
      Results.Ok(await query.GetAsync(ct));
}
