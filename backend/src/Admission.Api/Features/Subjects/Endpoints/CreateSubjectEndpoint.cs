using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Subjects.Application;
using Admission.Features.Subjects.Contracts;

namespace Admission.Features.Subjects.Endpoints;

public static class CreateSubjectEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapPost("/classes/{classId:guid}/subjects", Handle)
          .RequireAdmin()
          .WithName("CreateSubject")
          .WithSummary("Add a subject to a class")
          .WithTags("Subjects")
          .Produces<SubjectResponse>(StatusCodes.Status201Created)
          .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
          .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

  private static async Task<IResult> Handle(
      Guid classId,
      SubjectRequest request,
      SubjectEditor editor,
      CancellationToken ct) =>
      Results.Json(await editor.CreateAsync(classId, request, ct), statusCode: StatusCodes.Status201Created);
}
