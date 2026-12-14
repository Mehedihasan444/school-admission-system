using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Notices.Application;

namespace Admission.Features.Notices.Endpoints;

public static class DeleteNoticeEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapDelete("/notices/{id:guid}", Handle)
          .RequireAdmin()
          .WithName("DeleteNotice")
          .WithSummary("Delete a notice")
          .WithTags("Notices")
          .Produces(StatusCodes.Status204NoContent)
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

  private static async Task<IResult> Handle(Guid id, NoticeService notices, CancellationToken ct)
  {
    await notices.DeleteAsync(id, ct);
    return Results.NoContent();
  }
}
