using Admission.Domain;

namespace Admission.Features.Attendance.Contracts;

public sealed record MyAttendanceDay(DateOnly Date, AttendanceStatus Status, string ClassName, string SectionName);
