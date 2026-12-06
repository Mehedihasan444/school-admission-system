using Admission.Features.Attendance.Application;
using Admission.Features.Attendance.Endpoints;

namespace Admission.Features.Attendance;

public static class AttendanceModule
{
  public static IServiceCollection AddAttendanceModule(this IServiceCollection services) =>
      services
          .AddScoped<AttendanceQueryService>()
          .AddScoped<MarkAttendanceHandler>();

  public static IEndpointRouteBuilder MapAttendanceEndpoints(this IEndpointRouteBuilder app)
  {
    GetAttendanceEndpoint.Map(app);
    MarkAttendanceEndpoint.Map(app);
    GetMyAttendanceEndpoint.Map(app);
    return app;
  }
}
