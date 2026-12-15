using Scalar.AspNetCore;

namespace Admission.Common.OpenApi;

public static class OpenApiModule
{
  private const string Title = "School Management API";
  private const string ReferencePath = "/docs";

  public static IServiceCollection AddApiDocumentation(this IServiceCollection services) =>
      services.AddOpenApi(options =>
      {
        options.AddDocumentTransformer<BearerSecurityTransformer>();
        options.AddOperationTransformer<BearerSecurityTransformer>();
        options.AddDocumentTransformer((document, _, _) =>
        {
          document.Info.Title = Title;
          document.Info.Description =
              "First-come, first-served school admission. Applying holds a seat for a limited time, " +
              "confirming keeps it, and unpaid holds expire automatically.";
          return Task.CompletedTask;
        });
      });

  /// <summary>Serves the document at <c>/openapi/v1.json</c> and an interactive reference at <c>/docs</c>.</summary>
  public static IEndpointRouteBuilder MapApiDocumentation(this IEndpointRouteBuilder app)
  {
    app.MapOpenApi();
    app.MapScalarApiReference(ReferencePath, options => options.WithTitle(Title));
    return app;
  }
}
