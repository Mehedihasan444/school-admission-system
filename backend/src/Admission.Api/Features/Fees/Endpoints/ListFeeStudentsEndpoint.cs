using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Fees.Application;
using Admission.Features.Fees.Contracts;

namespace Admission.Features.Fees.Endpoints;

public static class ListFeeStudentsEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapGet("/fees/{id:guid}/students", Handle)
          .RequireAdmin()
          .WithName("ListFeeStudents")
          .WithSummary("List who has paid a fee")
          .WithTags("Fees")
          .Produces<IReadOnlyList<FeeStudentRow>>()
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

  private static async Task<IResult> Handle(Guid id, FeeQueryService fees, CancellationToken ct) =>
      Results.Ok(await fees.GetStudentsAsync(id, ct));
}
