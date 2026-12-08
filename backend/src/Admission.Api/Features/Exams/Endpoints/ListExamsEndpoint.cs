using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Exams.Application;
using Admission.Features.Exams.Contracts;

namespace Admission.Features.Exams.Endpoints;

public static class ListExamsEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapGet("/classes/{classId:guid}/exams", Handle)
          .RequireStaff()
          .WithName("ListExams")
          .WithSummary("List the exams of a class")
          .WithTags("Exams")
          .Produces<IReadOnlyList<ExamResponse>>()
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

  private static async Task<IResult> Handle(Guid classId, ExamQueryService exams, CancellationToken ct) =>
      Results.Ok(await exams.GetExamsAsync(classId, ct));
}
