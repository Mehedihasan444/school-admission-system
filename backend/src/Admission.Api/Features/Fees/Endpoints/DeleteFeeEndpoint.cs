using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Fees.Application;

namespace Admission.Features.Fees.Endpoints;

public static class DeleteFeeEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapDelete("/fees/{id:guid}", Handle)
          .RequireAdmin()
          .WithName("DeleteFee")
          .WithSummary("Delete a fee without payments")
          .WithTags("Fees")
          .Produces(StatusCodes.Status204NoContent)
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
          .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

  private static async Task<IResult> Handle(Guid id, FeeEditor editor, CancellationToken ct)
  {
    await editor.DeleteAsync(id, ct);
    return Results.NoContent();
  }
}
