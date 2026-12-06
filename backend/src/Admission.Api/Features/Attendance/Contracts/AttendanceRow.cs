using Admission.Domain;

namespace Admission.Features.Attendance.Contracts;

public sealed record AttendanceRow(Guid StudentId, string FullName, AttendanceStatus? Status);
