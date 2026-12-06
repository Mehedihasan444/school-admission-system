using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Attendance.Application;
using Admission.Features.Attendance.Contracts;

namespace Admission.Features.Attendance.Endpoints;

public static class GetAttendanceEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapGet("/sections/{sectionId:guid}/attendance/{date}", Handle)
          .RequireStaff()
          .WithName("GetAttendance")
          .WithSummary("Get the attendance of a section for one day")
          .WithTags("Attendance")
          .Produces<IReadOnlyList<AttendanceRow>>()
          .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

  private static async Task<IResult> Handle(
      Guid sectionId,
      DateOnly date,
      AttendanceQueryService attendance,
      CancellationToken ct) =>
      Results.Ok(await attendance.GetDayAsync(sectionId, date, ct));
}
