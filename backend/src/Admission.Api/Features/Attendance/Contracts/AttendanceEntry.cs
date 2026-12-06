using Admission.Domain;

namespace Admission.Features.Attendance.Contracts;

public sealed record AttendanceEntry(Guid? StudentId, AttendanceStatus? Status);
