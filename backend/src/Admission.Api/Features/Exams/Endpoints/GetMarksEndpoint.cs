using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Exams.Application;
using Admission.Features.Exams.Contracts;

namespace Admission.Features.Exams.Endpoints;

public static class GetMarksEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapGet("/exams/{examId:guid}/subjects/{subjectId:guid}/marks", Handle)
          .RequireStaff()
          .WithName("GetMarks")
          .WithSummary("Get the marks of one subject")
          .WithTags("Exams")
          .Produces<IReadOnlyList<MarkRow>>()
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

  private static async Task<IResult> Handle(Guid examId, Guid subjectId, MarkService marks, CancellationToken ct) =>
      Results.Ok(await marks.GetAsync(examId, subjectId, ct));
}
