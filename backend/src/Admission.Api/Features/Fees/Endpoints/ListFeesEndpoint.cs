using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Fees.Application;
using Admission.Features.Fees.Contracts;

namespace Admission.Features.Fees.Endpoints;

public static class ListFeesEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapGet("/classes/{classId:guid}/fees", Handle)
          .RequireAdmin()
          .WithName("ListFees")
          .WithSummary("List the fees of a class")
          .WithTags("Fees")
          .Produces<IReadOnlyList<FeeResponse>>()
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

  private static async Task<IResult> Handle(Guid classId, FeeQueryService fees, CancellationToken ct) =>
      Results.Ok(await fees.GetFeesAsync(classId, ct));
}
