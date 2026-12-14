using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Notices.Application;
using Admission.Features.Notices.Contracts;

namespace Admission.Features.Notices.Endpoints;

public static class PostNoticeEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapPost("/notices", Handle)
          .RequireAdmin()
          .WithName("PostNotice")
          .WithSummary("Post a notice")
          .WithTags("Notices")
          .Produces<NoticeResponse>(StatusCodes.Status201Created)
          .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

  private static async Task<IResult> Handle(PostNoticeRequest request, NoticeService notices, CancellationToken ct) =>
      Results.Json(await notices.PostAsync(request, ct), statusCode: StatusCodes.Status201Created);
}
