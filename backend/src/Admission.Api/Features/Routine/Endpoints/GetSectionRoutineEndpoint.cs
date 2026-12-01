using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Routine.Application;
using Admission.Features.Routine.Contracts;

namespace Admission.Features.Routine.Endpoints;

public static class GetSectionRoutineEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapGet("/sections/{sectionId:guid}/routine", Handle)
          .RequireStaff()
          .WithName("GetSectionRoutine")
          .WithSummary("Get the weekly routine of a section")
          .WithTags("Routine")
          .Produces<IReadOnlyList<PeriodResponse>>()
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

  private static async Task<IResult> Handle(Guid sectionId, RoutineQueryService routine, CancellationToken ct) =>
      Results.Ok(await routine.GetForSectionAsync(sectionId, ct));
}
