using Admission.Features.Teachers.Application;
using Admission.Features.Teachers.Endpoints;

namespace Admission.Features.Teachers;

public static class TeachersModule
{
  public static IServiceCollection AddTeachersModule(this IServiceCollection services) =>
      services
          .AddScoped<TeacherQueryService>()
          .AddScoped<UpdateTeacherHandler>();

  public static IEndpointRouteBuilder MapTeachersEndpoints(this IEndpointRouteBuilder app)
  {
    ListTeachersEndpoint.Map(app);
    GetTeacherEndpoint.Map(app);
    UpdateTeacherEndpoint.Map(app);
    MyTeacherProfileEndpoint.Map(app);
    return app;
  }
}
