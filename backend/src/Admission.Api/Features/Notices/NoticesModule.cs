using Admission.Features.Notices.Application;
using Admission.Features.Notices.Endpoints;

namespace Admission.Features.Notices;

public static class NoticesModule
{
  public static IServiceCollection AddNoticesModule(this IServiceCollection services) =>
      services
          .AddScoped<NoticeService>();

  public static IEndpointRouteBuilder MapNoticesEndpoints(this IEndpointRouteBuilder app)
  {
    ListNoticesEndpoint.Map(app);
    PostNoticeEndpoint.Map(app);
    DeleteNoticeEndpoint.Map(app);
    return app;
  }
}
