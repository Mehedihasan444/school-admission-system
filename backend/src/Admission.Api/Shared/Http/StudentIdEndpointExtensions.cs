using Admission.Common.Errors;

namespace Admission.Common.Http;

public static class StudentIdEndpointExtensions
{
  public static RouteHandlerBuilder RequireStudentId(this RouteHandlerBuilder builder) =>
      builder
          .AddEndpointFilter<StudentIdFilter>()
          .WithMetadata(new StudentIdRequiredMetadata())
          .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);
}
