using Admission.Common.Auth;
using Admission.Features.Attendance.Application;
using Admission.Features.Attendance.Contracts;

namespace Admission.Features.Attendance.Endpoints;

public static class GetMyAttendanceEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapGet("/me/attendance", Handle)
          .RequireStudent()
          .WithName("GetMyAttendance")
          .WithSummary("Get the signed-in student's attendance")
          .WithTags("Attendance")
          .Produces<MyAttendanceResponse>();

  private static async Task<IResult> Handle(
      CurrentUser currentUser,
      AttendanceQueryService attendance,
      CancellationToken ct) =>
      Results.Ok(await attendance.GetForStudentAsync(currentUser.Id, ct));
}
