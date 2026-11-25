using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Teachers.Application;
using Admission.Features.Teachers.Contracts;

namespace Admission.Features.Teachers.Endpoints;

public static class UpdateTeacherEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapPut("/teachers/{id:guid}", Handle)
          .RequireAdmin()
          .WithName("UpdateTeacher")
          .WithSummary("Replace the editable details of a teacher")
          .WithTags("Teachers")
          .Produces<TeacherResponse>()
          .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

  private static async Task<IResult> Handle(
      Guid id,
      UpdateTeacherRequest request,
      UpdateTeacherHandler handler,
      CancellationToken ct) =>
      Results.Ok(await handler.Handle(id, request, ct));
}
