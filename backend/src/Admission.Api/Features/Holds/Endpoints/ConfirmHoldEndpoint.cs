using Admission.Common.Errors;
using Admission.Common.Auth;
using Admission.Features.Holds.Application;
using Admission.Features.Holds.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Admission.Features.Holds.Endpoints;

/// <summary>
/// <c>POST /holds/{holdId}/confirm</c>. Students only.
/// </summary>
public static class ConfirmHoldEndpoint
{
  public static void Map(IEndpointRouteBuilder app)
  {
    app.MapPost("/holds/{holdId}/confirm", Handle)
        .RequireStudent()
        .WithName("ConfirmHold")
        .WithSummary("Pay the fee and confirm the seat (idempotent)")
        .WithTags("Holds")
        .Produces<ConfirmHoldResponse>()
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
        .Produces<ErrorResponse>(StatusCodes.Status409Conflict);
  }

  private static async Task<IResult> Handle(
      string holdId,
      CurrentUser currentUser,
      ConfirmHoldHandler handler,
      CancellationToken ct)
  {
    var response = await handler.Handle(holdId, currentUser.StudentId, ct);
    return Results.Ok(response);
  }
}
