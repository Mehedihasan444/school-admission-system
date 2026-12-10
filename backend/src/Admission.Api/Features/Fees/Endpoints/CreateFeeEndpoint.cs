using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Fees.Application;
using Admission.Features.Fees.Contracts;

namespace Admission.Features.Fees.Endpoints;

public static class CreateFeeEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapPost("/classes/{classId:guid}/fees", Handle)
          .RequireAdmin()
          .WithName("CreateFee")
          .WithSummary("Charge a fee to every student of a class")
          .WithTags("Fees")
          .Produces<FeeResponse>(StatusCodes.Status201Created)
          .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
          .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

  private static async Task<IResult> Handle(
      Guid classId,
      CreateFeeRequest request,
      FeeEditor editor,
      CancellationToken ct) =>
      Results.Json(await editor.CreateAsync(classId, request, ct), statusCode: StatusCodes.Status201Created);
}
