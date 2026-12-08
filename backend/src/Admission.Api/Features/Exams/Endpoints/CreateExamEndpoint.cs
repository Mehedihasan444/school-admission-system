using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Exams.Application;
using Admission.Features.Exams.Contracts;

namespace Admission.Features.Exams.Endpoints;

public static class CreateExamEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapPost("/classes/{classId:guid}/exams", Handle)
          .RequireAdmin()
          .WithName("CreateExam")
          .WithSummary("Add an exam to a class")
          .WithTags("Exams")
          .Produces<ExamResponse>(StatusCodes.Status201Created)
          .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
          .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

  private static async Task<IResult> Handle(
      Guid classId,
      CreateExamRequest request,
      ExamEditor editor,
      CancellationToken ct) =>
      Results.Json(await editor.CreateAsync(classId, request, ct), statusCode: StatusCodes.Status201Created);
}
