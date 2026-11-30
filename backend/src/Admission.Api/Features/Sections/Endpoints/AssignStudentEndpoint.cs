using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Sections.Application;

namespace Admission.Features.Sections.Endpoints;

public static class AssignStudentEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapPut("/sections/{id:guid}/students/{studentId:guid}", Handle)
          .RequireAdmin()
          .WithName("AssignStudent")
          .WithSummary("Put a student in a section")
          .WithTags("Sections")
          .Produces(StatusCodes.Status204NoContent)
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
          .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

  private static async Task<IResult> Handle(Guid id, Guid studentId, SectionAssignment assignment, CancellationToken ct)
  {
    await assignment.AssignAsync(id, studentId, ct);
    return Results.NoContent();
  }
}
