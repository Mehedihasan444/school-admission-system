using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Subjects.Application;

namespace Admission.Features.Subjects.Endpoints;

public static class DeleteSubjectEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapDelete("/subjects/{id:guid}", Handle)
          .RequireAdmin()
          .WithName("DeleteSubject")
          .WithSummary("Delete a subject that is not in a routine")
          .WithTags("Subjects")
          .Produces(StatusCodes.Status204NoContent)
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
          .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

  private static async Task<IResult> Handle(Guid id, SubjectEditor editor, CancellationToken ct)
  {
    await editor.DeleteAsync(id, ct);
    return Results.NoContent();
  }
}
