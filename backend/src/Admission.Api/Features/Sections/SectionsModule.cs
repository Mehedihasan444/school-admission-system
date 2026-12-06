using Admission.Features.Sections.Application;
using Admission.Features.Sections.Endpoints;

namespace Admission.Features.Sections;

public static class SectionsModule
{
  public static IServiceCollection AddSectionsModule(this IServiceCollection services) =>
      services
          .AddScoped<SectionQueryService>()
          .AddScoped<SectionEditor>()
          .AddScoped<SectionAssignment>();

  public static IEndpointRouteBuilder MapSectionsEndpoints(this IEndpointRouteBuilder app)
  {
    ListSectionsEndpoint.Map(app);
    CreateSectionEndpoint.Map(app);
    RenameSectionEndpoint.Map(app);
    DeleteSectionEndpoint.Map(app);
    ListClassStudentsEndpoint.Map(app);
    AssignStudentEndpoint.Map(app);
    UnassignStudentEndpoint.Map(app);
    ListMySectionsEndpoint.Map(app);
    return app;
  }
}
