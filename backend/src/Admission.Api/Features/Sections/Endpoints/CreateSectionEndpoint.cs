using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Sections.Application;
using Admission.Features.Sections.Contracts;

namespace Admission.Features.Sections.Endpoints;

public static class CreateSectionEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapPost("/classes/{classId:guid}/sections", Handle)
          .RequireAdmin()
          .WithName("CreateSection")
          .WithSummary("Add a section to a class")
          .WithTags("Sections")
          .Produces<SectionResponse>(StatusCodes.Status201Created)
          .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
          .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

  private static async Task<IResult> Handle(
      Guid classId,
      SectionRequest request,
      SectionEditor editor,
      CancellationToken ct) =>
      Results.Json(await editor.CreateAsync(classId, request, ct), statusCode: StatusCodes.Status201Created);
}
