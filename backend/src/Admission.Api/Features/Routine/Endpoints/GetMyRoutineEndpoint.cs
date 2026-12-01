using Admission.Common.Auth;
using Admission.Features.Routine.Application;
using Admission.Features.Routine.Contracts;

namespace Admission.Features.Routine.Endpoints;

public static class GetMyRoutineEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapGet("/me/routine", Handle)
          .RequireSignIn()
          .WithName("GetMyRoutine")
          .WithSummary("Get the signed-in student's or teacher's weekly routine")
          .WithTags("Routine")
          .Produces<IReadOnlyList<PeriodResponse>>();

  private static async Task<IResult> Handle(CurrentUser currentUser, RoutineQueryService routine, CancellationToken ct) =>
      Results.Ok(await routine.GetForUserAsync(currentUser.Id, ct));
}
