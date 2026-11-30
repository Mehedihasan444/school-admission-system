using Admission.Common.Auth;
using Admission.Features.Sections.Application;

namespace Admission.Features.Sections.Endpoints;

public static class UnassignStudentEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapDelete("/sections/{id:guid}/students/{studentId:guid}", Handle)
          .RequireAdmin()
          .WithName("UnassignStudent")
          .WithSummary("Take a student out of a section")
          .WithTags("Sections")
          .Produces(StatusCodes.Status204NoContent);

  private static async Task<IResult> Handle(Guid id, Guid studentId, SectionAssignment assignment, CancellationToken ct)
  {
    await assignment.RemoveAsync(id, studentId, ct);
    return Results.NoContent();
  }
}
