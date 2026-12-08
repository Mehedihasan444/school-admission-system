using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Exams.Application;

namespace Admission.Features.Exams.Endpoints;

public static class UnpublishExamEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapDelete("/exams/{id:guid}/publication", Handle)
          .RequireAdmin()
          .WithName("UnpublishExam")
          .WithSummary("Hide the results so marks can be corrected")
          .WithTags("Exams")
          .Produces(StatusCodes.Status204NoContent)
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

  private static async Task<IResult> Handle(Guid id, ExamEditor editor, CancellationToken ct)
  {
    await editor.UnpublishAsync(id, ct);
    return Results.NoContent();
  }
}
