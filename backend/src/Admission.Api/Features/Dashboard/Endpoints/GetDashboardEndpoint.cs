using Admission.Common.Auth;
using Admission.Features.Dashboard.Application;
using Admission.Features.Dashboard.Contracts;

namespace Admission.Features.Dashboard.Endpoints;

public static class GetDashboardEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapGet("/dashboard", Handle)
          .RequireAdmin()
          .WithName("GetDashboard")
          .WithSummary("Get the numbers of the whole school")
          .WithTags("Dashboard")
          .Produces<DashboardResponse>();

  private static async Task<IResult> Handle(DashboardQueryService dashboard, CancellationToken ct) =>
      Results.Ok(await dashboard.GetAsync(ct));
}
