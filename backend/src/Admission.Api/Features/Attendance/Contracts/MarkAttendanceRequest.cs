namespace Admission.Features.Attendance.Contracts;

public sealed record MarkAttendanceRequest(IReadOnlyList<AttendanceEntry>? Entries);
