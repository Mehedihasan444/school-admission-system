using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Teachers.Application;
using Admission.Features.Teachers.Contracts;

namespace Admission.Features.Teachers.Endpoints;

public static class GetTeacherEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapGet("/teachers/{id:guid}", Handle)
          .RequireAdmin()
          .WithName("GetTeacher")
          .WithSummary("Get one teacher")
          .WithTags("Teachers")
          .Produces<TeacherResponse>()
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

  private static async Task<IResult> Handle(Guid id, TeacherQueryService teachers, CancellationToken ct) =>
      Results.Ok(await teachers.GetAsync(id, ct));
}
