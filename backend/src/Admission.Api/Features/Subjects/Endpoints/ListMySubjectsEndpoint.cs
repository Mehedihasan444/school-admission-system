using Admission.Common.Auth;
using Admission.Features.Subjects.Application;
using Admission.Features.Subjects.Contracts;

namespace Admission.Features.Subjects.Endpoints;

public static class ListMySubjectsEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapGet("/me/subjects", Handle)
          .RequireTeacher()
          .WithName("ListMySubjects")
          .WithSummary("List the signed-in teacher's subjects")
          .WithTags("Subjects")
          .Produces<IReadOnlyList<MySubjectResponse>>();

  private static async Task<IResult> Handle(CurrentUser currentUser, SubjectQueryService subjects, CancellationToken ct) =>
      Results.Ok(await subjects.GetForTeacherAsync(currentUser.Id, ct));
}
