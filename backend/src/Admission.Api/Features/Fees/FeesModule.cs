using Admission.Features.Fees.Application;
using Admission.Features.Fees.Endpoints;

namespace Admission.Features.Fees;

public static class FeesModule
{
  public static IServiceCollection AddFeesModule(this IServiceCollection services) =>
      services
          .AddScoped<FeeQueryService>()
          .AddScoped<FeeEditor>()
          .AddScoped<PaymentService>();

  public static IEndpointRouteBuilder MapFeesEndpoints(this IEndpointRouteBuilder app)
  {
    ListFeesEndpoint.Map(app);
    CreateFeeEndpoint.Map(app);
    DeleteFeeEndpoint.Map(app);
    ListFeeStudentsEndpoint.Map(app);
    RecordPaymentEndpoint.Map(app);
    VoidPaymentEndpoint.Map(app);
    GetMyFeesEndpoint.Map(app);
    return app;
  }
}
