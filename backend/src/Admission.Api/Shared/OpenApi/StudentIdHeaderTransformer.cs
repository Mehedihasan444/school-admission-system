using Admission.Common.Http;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Admission.Common.OpenApi;

/// <summary>Documents the <c>X-Student-Id</c> header, which is read by an endpoint filter and is otherwise invisible.</summary>
public sealed class StudentIdHeaderTransformer : IOpenApiOperationTransformer
{
  public Task TransformAsync(
      OpenApiOperation operation,
      OpenApiOperationTransformerContext context,
      CancellationToken cancellationToken)
  {
    var isRequired = context.Description.ActionDescriptor.EndpointMetadata
        .OfType<StudentIdRequiredMetadata>()
        .Any();

    if (isRequired)
    {
      operation.Parameters ??= [];
      operation.Parameters.Add(new OpenApiParameter
      {
        Name = StudentIdFilter.HeaderName,
        In = ParameterLocation.Header,
        Required = true,
        Description = "17-digit birth registration number of the student.",
        Schema = new OpenApiSchema { Type = JsonSchemaType.String, Pattern = "^[0-9]{17}$" }
      });
    }

    return Task.CompletedTask;
  }
}
