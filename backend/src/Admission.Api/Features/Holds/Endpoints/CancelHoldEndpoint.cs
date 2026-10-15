using Admission.Common.Errors;
using Admission.Common.Http;
using Admission.Features.Holds.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Admission.Features.Holds.Endpoints;

/// <summary>
/// <c>DELETE /holds/{holdId}</c>. Requires <c>X-Student-Id</c>. Success: 204 no body.
/// </summary>
public static class CancelHoldEndpoint
{
  public static void Map(IEndpointRouteBuilder app)
  {
    app.MapDelete("/holds/{holdId}", Handle)
        .RequireStudentId()
        .WithName("CancelHold")
        .WithSummary("Cancel a hold and release its seat")
        .WithTags("Holds")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
        .Produces<ErrorResponse>(StatusCodes.Status409Conflict);
  }

  private static async Task<IResult> Handle(
      string holdId,
      StudentIdContext studentIdContext,
      CancelHoldHandler handler,
      CancellationToken ct)
  {
    await handler.Handle(holdId, studentIdContext.StudentId!, ct);
    return Results.NoContent();
  }
}
