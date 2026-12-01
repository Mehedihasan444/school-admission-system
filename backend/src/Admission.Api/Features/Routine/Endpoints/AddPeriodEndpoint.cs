using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Routine.Application;
using Admission.Features.Routine.Contracts;

namespace Admission.Features.Routine.Endpoints;

public static class AddPeriodEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapPost("/sections/{sectionId:guid}/routine", Handle)
          .RequireAdmin()
          .WithName("AddPeriod")
          .WithSummary("Add a period to a routine")
          .WithTags("Routine")
          .Produces<PeriodResponse>(StatusCodes.Status201Created)
          .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
          .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

  private static async Task<IResult> Handle(
      Guid sectionId,
      CreatePeriodRequest request,
      RoutineEditor editor,
      CancellationToken ct) =>
      Results.Json(await editor.AddAsync(sectionId, request, ct), statusCode: StatusCodes.Status201Created);
}
