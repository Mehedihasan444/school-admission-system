using Admission.Common.Auth;
using Admission.Domain;
using Admission.Features.Attendance.Contracts;
using Admission.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Admission.Features.Attendance.Application;

public sealed class AttendanceQueryService(AdmissionDbContext db, TeachingAccess access)
{
  private const int RecentDays = 30;

  /// <summary>The students now in the section, with their status for the day if it was marked.</summary>
  public async Task<IReadOnlyList<AttendanceRow>> GetDayAsync(Guid sectionId, DateOnly date, CancellationToken ct)
  {
    await access.EnsureSectionAsync(sectionId, ct);
    return await (
        from member in db.SectionStudents
        join user in db.Users on member.StudentUserId equals user.Id
        where member.SectionId == sectionId
        orderby user.FullName, user.Id
        select new AttendanceRow(
            user.Id,
            user.FullName,
            db.AttendanceRecords
                .Where(r => r.SectionId == sectionId && r.Date == date && r.StudentUserId == user.Id)
                .Select(r => (AttendanceStatus?)r.Status)
                .FirstOrDefault()))
        .ToListAsync(ct);
  }

  public async Task<MyAttendanceResponse> GetForStudentAsync(Guid studentUserId, CancellationToken ct)
  {
    var records = db.AttendanceRecords.Where(r => r.StudentUserId == studentUserId);
    var counts = await records
        .GroupBy(r => r.Status)
        .Select(g => new { Status = g.Key, Count = g.Count() })
        .ToDictionaryAsync(x => x.Status, x => x.Count, ct);

    var recent = await (
        from record in records
        join section in db.Sections on record.SectionId equals section.Id
        join @class in db.Classes on section.ClassId equals @class.Id
        orderby record.Date descending, @class.Name
        select new MyAttendanceDay(record.Date, record.Status, @class.Name, section.Name))
        .Take(RecentDays)
        .ToListAsync(ct);

    return new MyAttendanceResponse(
        counts.GetValueOrDefault(AttendanceStatus.Present),
        counts.GetValueOrDefault(AttendanceStatus.Absent),
        counts.GetValueOrDefault(AttendanceStatus.Late),
        recent);
  }
}
