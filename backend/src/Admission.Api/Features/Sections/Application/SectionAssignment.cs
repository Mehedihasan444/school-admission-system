using Admission.Common.Errors;
using Admission.Domain;
using Admission.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Admission.Features.Sections.Application;

public sealed class SectionAssignment(AdmissionDbContext db)
{
  /// <summary>Puts a student in the section, moving them out of another section of the same class.</summary>
  public async Task AssignAsync(Guid sectionId, Guid studentUserId, CancellationToken ct)
  {
    var classId = await db.Sections.Where(s => s.Id == sectionId).Select(s => (Guid?)s.ClassId).FirstOrDefaultAsync(ct)
        ?? throw AppException.SectionNotFound();

    var isAdmitted = await db.Users.AnyAsync(u => u.Id == studentUserId && db.Holds.Any(h =>
        h.StudentId == u.StudentId && h.ClassId == classId && h.Status == HoldStatus.Confirmed), ct);
    if (!isAdmitted)
      throw AppException.StudentNotInClass();

    await db.Database.ExecuteSqlInterpolatedAsync(
        $"""
        INSERT INTO section_students (class_id, student_user_id, section_id)
        VALUES ({classId}, {studentUserId}, {sectionId})
        ON CONFLICT (class_id, student_user_id) DO UPDATE SET section_id = excluded.section_id
        """,
        ct);
  }

  public Task RemoveAsync(Guid sectionId, Guid studentUserId, CancellationToken ct) =>
      db.SectionStudents
          .Where(s => s.SectionId == sectionId && s.StudentUserId == studentUserId)
          .ExecuteDeleteAsync(ct);
}
