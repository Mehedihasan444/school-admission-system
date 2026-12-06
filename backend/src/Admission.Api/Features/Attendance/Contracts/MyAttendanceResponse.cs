namespace Admission.Features.Attendance.Contracts;

/// <summary>Counts cover all days; <c>Recent</c> only the latest ones.</summary>
public sealed record MyAttendanceResponse(int Present, int Absent, int Late, IReadOnlyList<MyAttendanceDay> Recent);
