using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Students.Application;
using Admission.Features.Students.Contracts;

namespace Admission.Features.Students.Endpoints;

public static class UpdateStudentEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapPut("/students/{id:guid}", Handle)
          .RequireAdmin()
          .WithName("UpdateStudent")
          .WithSummary("Replace the editable details of a student")
          .WithTags("Students")
          .Produces<StudentResponse>()
          .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

  private static async Task<IResult> Handle(
      Guid id,
      UpdateStudentRequest request,
      UpdateStudentHandler handler,
      CancellationToken ct) =>
      Results.Ok(await handler.Handle(id, request, ct));
}
