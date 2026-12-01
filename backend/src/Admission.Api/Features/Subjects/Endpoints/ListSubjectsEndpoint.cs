using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Subjects.Application;
using Admission.Features.Subjects.Contracts;

namespace Admission.Features.Subjects.Endpoints;

public static class ListSubjectsEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapGet("/classes/{classId:guid}/subjects", Handle)
          .RequireStaff()
          .WithName("ListSubjects")
          .WithSummary("List the subjects of a class")
          .WithTags("Subjects")
          .Produces<IReadOnlyList<SubjectResponse>>()
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

  private static async Task<IResult> Handle(Guid classId, SubjectQueryService subjects, CancellationToken ct) =>
      Results.Ok(await subjects.GetSubjectsAsync(classId, ct));
}
