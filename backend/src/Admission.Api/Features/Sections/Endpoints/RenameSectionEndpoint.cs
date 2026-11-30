using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Sections.Application;
using Admission.Features.Sections.Contracts;

namespace Admission.Features.Sections.Endpoints;

public static class RenameSectionEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapPut("/sections/{id:guid}", Handle)
          .RequireAdmin()
          .WithName("RenameSection")
          .WithSummary("Rename a section")
          .WithTags("Sections")
          .Produces<SectionResponse>()
          .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
          .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

  private static async Task<IResult> Handle(Guid id, SectionRequest request, SectionEditor editor, CancellationToken ct) =>
      Results.Ok(await editor.RenameAsync(id, request, ct));
}
