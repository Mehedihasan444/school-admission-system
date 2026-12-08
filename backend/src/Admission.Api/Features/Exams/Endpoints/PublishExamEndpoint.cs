using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Exams.Application;

namespace Admission.Features.Exams.Endpoints;

public static class PublishExamEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapPut("/exams/{id:guid}/publication", Handle)
          .RequireAdmin()
          .WithName("PublishExam")
          .WithSummary("Show the results to students and lock the marks")
          .WithTags("Exams")
          .Produces(StatusCodes.Status204NoContent)
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
          .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

  private static async Task<IResult> Handle(Guid id, ExamEditor editor, CancellationToken ct)
  {
    await editor.PublishAsync(id, ct);
    return Results.NoContent();
  }
}
