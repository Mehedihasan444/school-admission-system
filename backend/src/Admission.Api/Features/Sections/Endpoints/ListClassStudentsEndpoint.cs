using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Sections.Application;
using Admission.Features.Sections.Contracts;

namespace Admission.Features.Sections.Endpoints;

public static class ListClassStudentsEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapGet("/classes/{classId:guid}/students", Handle)
          .RequireStaff()
          .WithName("ListClassStudents")
          .WithSummary("List the admitted students of a class with their section")
          .WithTags("Sections")
          .Produces<IReadOnlyList<ClassStudentResponse>>()
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

  private static async Task<IResult> Handle(Guid classId, SectionQueryService sections, CancellationToken ct) =>
      Results.Ok(await sections.GetClassStudentsAsync(classId, ct));
}
