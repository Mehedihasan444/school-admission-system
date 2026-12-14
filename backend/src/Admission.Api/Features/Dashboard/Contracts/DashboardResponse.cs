namespace Admission.Features.Dashboard.Contracts;

public sealed record DashboardResponse(
    int ClassCount,
    int TeacherCount,
    int StudentCount,
    int TotalSeats,
    int ConfirmedSeats,
    AttendanceSummary AttendanceToday,
    FeeSummary Fees);
