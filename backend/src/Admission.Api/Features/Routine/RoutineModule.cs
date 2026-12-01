using Admission.Features.Routine.Application;
using Admission.Features.Routine.Endpoints;

namespace Admission.Features.Routine;

public static class RoutineModule
{
  public static IServiceCollection AddRoutineModule(this IServiceCollection services) =>
      services
          .AddScoped<RoutineQueryService>()
          .AddScoped<RoutineEditor>();

  public static IEndpointRouteBuilder MapRoutineEndpoints(this IEndpointRouteBuilder app)
  {
    GetSectionRoutineEndpoint.Map(app);
    AddPeriodEndpoint.Map(app);
    RemovePeriodEndpoint.Map(app);
    GetMyRoutineEndpoint.Map(app);
    return app;
  }
}
