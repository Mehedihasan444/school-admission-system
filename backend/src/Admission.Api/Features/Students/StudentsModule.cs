using Admission.Features.Students.Application;
using Admission.Features.Students.Endpoints;

namespace Admission.Features.Students;

public static class StudentsModule
{
  public static IServiceCollection AddStudentsModule(this IServiceCollection services) =>
      services
          .AddScoped<StudentQueryService>()
          .AddScoped<UpdateStudentHandler>();

  public static IEndpointRouteBuilder MapStudentsEndpoints(this IEndpointRouteBuilder app)
  {
    ListStudentsEndpoint.Map(app);
    GetStudentEndpoint.Map(app);
    UpdateStudentEndpoint.Map(app);
    MyStudentProfileEndpoint.Map(app);
    return app;
  }
}
