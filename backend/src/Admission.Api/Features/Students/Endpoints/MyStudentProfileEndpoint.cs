using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Students.Application;
using Admission.Features.Students.Contracts;

namespace Admission.Features.Students.Endpoints;

public static class MyStudentProfileEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapGet("/me/student", Handle)
          .RequireStudent()
          .WithName("GetMyStudentProfile")
          .WithSummary("Get the signed-in student's profile, available once admitted")
          .WithTags("Students")
          .Produces<StudentResponse>()
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

  private static async Task<IResult> Handle(CurrentUser currentUser, StudentQueryService students, CancellationToken ct) =>
      Results.Ok(await students.GetAsync(currentUser.Id, ct));
}
