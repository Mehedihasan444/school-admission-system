using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Exams.Application;
using Admission.Features.Exams.Contracts;

namespace Admission.Features.Exams.Endpoints;

public static class EnterMarksEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapPut("/exams/{examId:guid}/subjects/{subjectId:guid}/marks", Handle)
          .RequireStaff()
          .WithName("EnterMarks")
          .WithSummary("Enter the marks of one subject")
          .WithTags("Exams")
          .Produces(StatusCodes.Status204NoContent)
          .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
          .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

  private static async Task<IResult> Handle(
      Guid examId,
      Guid subjectId,
      EnterMarksRequest request,
      MarkService marks,
      CancellationToken ct)
  {
    await marks.EnterAsync(examId, subjectId, request, ct);
    return Results.NoContent();
  }
}
