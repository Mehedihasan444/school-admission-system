using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Attendance.Application;
using Admission.Features.Attendance.Contracts;

namespace Admission.Features.Attendance.Endpoints;

public static class MarkAttendanceEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapPut("/sections/{sectionId:guid}/attendance/{date}", Handle)
          .RequireStaff()
          .WithName("MarkAttendance")
          .WithSummary("Mark the attendance of a section for one day")
          .WithTags("Attendance")
          .Produces(StatusCodes.Status204NoContent)
          .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
          .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

  private static async Task<IResult> Handle(
      Guid sectionId,
      DateOnly date,
      MarkAttendanceRequest request,
      MarkAttendanceHandler handler,
      CancellationToken ct)
  {
    await handler.HandleAsync(sectionId, date, request, ct);
    return Results.NoContent();
  }
}
