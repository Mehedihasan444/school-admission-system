using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Auth.Application;
using Admission.Features.Auth.Contracts;

namespace Admission.Features.Auth.Endpoints;

public static class CreateStaffEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapPost("/users", Handle)
          .RequireAdmin()
          .WithName("CreateStaff")
          .WithSummary("Create a teacher or admin account")
          .WithTags("Users")
          .Produces<UserResponse>(StatusCodes.Status201Created)
          .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
          .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

  private static async Task<IResult> Handle(
      CreateStaffRequest request,
      CreateStaffHandler handler,
      CancellationToken ct) =>
      Results.Json(await handler.Handle(request, ct), statusCode: StatusCodes.Status201Created);
}
