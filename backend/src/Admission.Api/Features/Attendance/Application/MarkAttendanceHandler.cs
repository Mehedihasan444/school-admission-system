using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Common.Validation;
using Admission.Domain;
using Admission.Features.Attendance.Contracts;
using Admission.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Admission.Features.Attendance.Application;

public sealed class MarkAttendanceHandler(
    AdmissionDbContext db,
    TeachingAccess access,
    CurrentUser currentUser,
    TimeProvider clock)
{
  /// <summary>Saves the given students. Marking a student again on the same day replaces the status.</summary>
  public async Task HandleAsync(Guid sectionId, DateOnly date, MarkAttendanceRequest request, CancellationToken ct)
  {
    if (date > clock.GetToday())
      throw AppException.ValidationError("date", "must not be in the future");
    var statuses = ReadEntries(request);

    await access.EnsureSectionAsync(sectionId, ct);

    // A fixed order keeps two people who save the same day from deadlocking.
    var studentIds = statuses.Keys.Order().ToArray();
    var members = await db.SectionStudents
        .CountAsync(s => s.SectionId == sectionId && studentIds.Contains(s.StudentUserId), ct);
    if (members != studentIds.Length)
      throw AppException.StudentNotInSection();

    var values = studentIds.Select(id => statuses[id].ToString().ToUpperInvariant()).ToArray();
    await db.Database.ExecuteSqlInterpolatedAsync(
        $"""
        INSERT INTO attendance_records (section_id, date, student_user_id, status, marked_by_user_id, marked_at)
        SELECT {sectionId}, {date}, entry.student_id, entry.status, {currentUser.Id}, {clock.GetUtcNow()}
        FROM unnest({studentIds}, {values}) AS entry(student_id, status)
        ON CONFLICT (section_id, date, student_user_id) DO UPDATE
        SET status = excluded.status, marked_by_user_id = excluded.marked_by_user_id, marked_at = excluded.marked_at
        """,
        ct);
  }

  private static Dictionary<Guid, AttendanceStatus> ReadEntries(MarkAttendanceRequest request)
  {
    if (request.Entries is not { Count: > 0 } entries)
      throw AppException.ValidationError("entries", "must have at least one student");

    var statuses = new Dictionary<Guid, AttendanceStatus>();
    foreach (var entry in entries)
    {
      if (entry is not { StudentId: { } studentId, Status: { } status } || !Enum.IsDefined(status))
        throw AppException.ValidationError("entries", "each entry needs a studentId and a status");
      if (!statuses.TryAdd(studentId, status))
        throw AppException.ValidationError("entries", "must list each student once");
    }

    return statuses;
  }
}
