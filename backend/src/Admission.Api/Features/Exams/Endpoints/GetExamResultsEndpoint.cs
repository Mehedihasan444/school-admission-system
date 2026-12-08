using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Exams.Application;
using Admission.Features.Exams.Contracts;

namespace Admission.Features.Exams.Endpoints;

public static class GetExamResultsEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapGet("/exams/{examId:guid}/results", Handle)
          .RequireStaff()
          .WithName("GetExamResults")
          .WithSummary("Get the results of a published exam")
          .WithTags("Exams")
          .Produces<IReadOnlyList<StudentResultRow>>()
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
          .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

  private static async Task<IResult> Handle(Guid examId, ResultQueryService results, CancellationToken ct) =>
      Results.Ok(await results.GetForExamAsync(examId, ct));
}
