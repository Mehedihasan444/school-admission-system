using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Routine.Application;

namespace Admission.Features.Routine.Endpoints;

public static class RemovePeriodEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapDelete("/routine/{periodId:guid}", Handle)
          .RequireAdmin()
          .WithName("RemovePeriod")
          .WithSummary("Remove a period from a routine")
          .WithTags("Routine")
          .Produces(StatusCodes.Status204NoContent)
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

  private static async Task<IResult> Handle(Guid periodId, RoutineEditor editor, CancellationToken ct)
  {
    await editor.RemoveAsync(periodId, ct);
    return Results.NoContent();
  }
}
