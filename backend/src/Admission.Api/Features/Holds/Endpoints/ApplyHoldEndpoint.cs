using Admission.Common.Errors;
using Admission.Common.Auth;
using Admission.Common.RateLimiting;
using Admission.Features.Holds.Application;
using Admission.Features.Holds.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Admission.Features.Holds.Endpoints;

/// <summary>
/// <c>POST /classes/{classId}/holds</c>. Students only.
/// </summary>
public static class ApplyHoldEndpoint
{
  public static void Map(IEndpointRouteBuilder app)
  {
    app.MapPost("/classes/{classId}/holds", Handle)
        .RequireStudent()
        .RequireRateLimiting(RateLimitPolicies.Apply)
        .WithName("ApplyHold")
        .WithSummary("Apply for a class and hold a seat")
        .WithTags("Holds")
        .Produces<ApplyHoldResponse>(StatusCodes.Status201Created)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
        .Produces<ErrorResponse>(StatusCodes.Status409Conflict)
        .Produces<ErrorResponse>(StatusCodes.Status429TooManyRequests);
  }

  private static async Task<IResult> Handle(
      string classId,
      CurrentUser currentUser,
      ApplyHoldHandler handler,
      CancellationToken ct)
  {
    var response = await handler.Handle(classId, currentUser.StudentId, ct);
    return Results.Created($"/holds/{response.HoldId}", response);
  }
}
