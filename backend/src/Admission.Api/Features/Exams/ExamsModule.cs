using Admission.Features.Exams.Application;
using Admission.Features.Exams.Endpoints;

namespace Admission.Features.Exams;

public static class ExamsModule
{
  public static IServiceCollection AddExamsModule(this IServiceCollection services) =>
      services
          .AddScoped<ExamQueryService>()
          .AddScoped<ExamEditor>()
          .AddScoped<MarkService>()
          .AddScoped<ResultQueryService>();

  public static IEndpointRouteBuilder MapExamsEndpoints(this IEndpointRouteBuilder app)
  {
    ListExamsEndpoint.Map(app);
    CreateExamEndpoint.Map(app);
    DeleteExamEndpoint.Map(app);
    PublishExamEndpoint.Map(app);
    UnpublishExamEndpoint.Map(app);
    GetMarksEndpoint.Map(app);
    EnterMarksEndpoint.Map(app);
    GetExamResultsEndpoint.Map(app);
    GetMyResultsEndpoint.Map(app);
    return app;
  }
}
