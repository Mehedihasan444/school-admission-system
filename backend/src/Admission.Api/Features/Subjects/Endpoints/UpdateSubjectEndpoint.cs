using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Subjects.Application;
using Admission.Features.Subjects.Contracts;

namespace Admission.Features.Subjects.Endpoints;

public static class UpdateSubjectEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapPut("/subjects/{id:guid}", Handle)
          .RequireAdmin()
          .WithName("UpdateSubject")
          .WithSummary("Rename a subject or change its teacher")
          .WithTags("Subjects")
          .Produces<SubjectResponse>()
          .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
          .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

  private static async Task<IResult> Handle(Guid id, SubjectRequest request, SubjectEditor editor, CancellationToken ct) =>
      Results.Ok(await editor.UpdateAsync(id, request, ct));
}
