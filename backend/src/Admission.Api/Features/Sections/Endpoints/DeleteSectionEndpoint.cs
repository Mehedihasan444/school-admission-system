using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Sections.Application;

namespace Admission.Features.Sections.Endpoints;

public static class DeleteSectionEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapDelete("/sections/{id:guid}", Handle)
          .RequireAdmin()
          .WithName("DeleteSection")
          .WithSummary("Delete an empty section")
          .WithTags("Sections")
          .Produces(StatusCodes.Status204NoContent)
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
          .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

  private static async Task<IResult> Handle(Guid id, SectionEditor editor, CancellationToken ct)
  {
    await editor.DeleteAsync(id, ct);
    return Results.NoContent();
  }
}
