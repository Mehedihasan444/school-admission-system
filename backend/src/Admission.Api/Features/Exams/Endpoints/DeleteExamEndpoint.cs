using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Exams.Application;

namespace Admission.Features.Exams.Endpoints;

public static class DeleteExamEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapDelete("/exams/{id:guid}", Handle)
          .RequireAdmin()
          .WithName("DeleteExam")
          .WithSummary("Delete an exam without marks")
          .WithTags("Exams")
          .Produces(StatusCodes.Status204NoContent)
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
          .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

  private static async Task<IResult> Handle(Guid id, ExamEditor editor, CancellationToken ct)
  {
    await editor.DeleteAsync(id, ct);
    return Results.NoContent();
  }
}
