using Admission.Common.Auth;
using Admission.Features.Fees.Application;
using Admission.Features.Fees.Contracts;

namespace Admission.Features.Fees.Endpoints;

public static class GetMyFeesEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapGet("/me/fees", Handle)
          .RequireStudent()
          .WithName("GetMyFees")
          .WithSummary("Get the signed-in student's fees")
          .WithTags("Fees")
          .Produces<IReadOnlyList<MyFeeResponse>>();

  private static async Task<IResult> Handle(CurrentUser currentUser, FeeQueryService fees, CancellationToken ct) =>
      Results.Ok(await fees.GetForStudentAsync(currentUser.Id, currentUser.StudentId, ct));
}
