using Admission.Common.Auth;
using Admission.Features.Notices.Application;
using Admission.Features.Notices.Contracts;

namespace Admission.Features.Notices.Endpoints;

public static class ListNoticesEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapGet("/notices", Handle)
          .RequireSignIn()
          .WithName("ListNotices")
          .WithSummary("List the latest notices for the signed-in user")
          .WithTags("Notices")
          .Produces<IReadOnlyList<NoticeResponse>>();

  private static async Task<IResult> Handle(NoticeService notices, CancellationToken ct) =>
      Results.Ok(await notices.GetLatestAsync(ct));
}
