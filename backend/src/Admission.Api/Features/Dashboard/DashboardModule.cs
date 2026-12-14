using Admission.Features.Dashboard.Application;
using Admission.Features.Dashboard.Endpoints;

namespace Admission.Features.Dashboard;

public static class DashboardModule
{
  public static IServiceCollection AddDashboardModule(this IServiceCollection services) =>
      services
          .AddScoped<DashboardQueryService>();

  public static IEndpointRouteBuilder MapDashboardEndpoints(this IEndpointRouteBuilder app)
  {
    GetDashboardEndpoint.Map(app);
    return app;
  }
}
