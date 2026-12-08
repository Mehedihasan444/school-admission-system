using Admission.Features.Subjects.Application;
using Admission.Features.Subjects.Endpoints;

namespace Admission.Features.Subjects;

public static class SubjectsModule
{
  public static IServiceCollection AddSubjectsModule(this IServiceCollection services) =>
      services
          .AddScoped<SubjectQueryService>()
          .AddScoped<SubjectEditor>();

  public static IEndpointRouteBuilder MapSubjectsEndpoints(this IEndpointRouteBuilder app)
  {
    ListSubjectsEndpoint.Map(app);
    CreateSubjectEndpoint.Map(app);
    UpdateSubjectEndpoint.Map(app);
    DeleteSubjectEndpoint.Map(app);
    ListMySubjectsEndpoint.Map(app);
    return app;
  }
}
