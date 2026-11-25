using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Teachers.Application;
using Admission.Features.Teachers.Contracts;

namespace Admission.Features.Teachers.Endpoints;

public static class MyTeacherProfileEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapGet("/me/teacher", Handle)
          .RequireTeacher()
          .WithName("GetMyTeacherProfile")
          .WithSummary("Get the signed-in teacher's profile")
          .WithTags("Teachers")
          .Produces<TeacherResponse>()
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

  private static async Task<IResult> Handle(CurrentUser currentUser, TeacherQueryService teachers, CancellationToken ct) =>
      Results.Ok(await teachers.GetAsync(currentUser.Id, ct));
}
