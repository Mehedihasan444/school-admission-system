using Admission.Common.Errors;
using Admission.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Admission.Common.Auth;

/// <summary>Teachers work with the sections in their own routine and the subjects assigned to them. Admins work with all of them.</summary>
public sealed class TeachingAccess(AdmissionDbContext db, CurrentUser currentUser)
{
  public async Task EnsureSectionAsync(Guid sectionId, CancellationToken ct)
  {
    if (!await db.Sections.AnyAsync(s => s.Id == sectionId, ct))
      throw AppException.SectionNotFound();
    if (currentUser.IsAdmin)
      return;

    var userId = currentUser.Id;
    if (!await db.RoutinePeriods.AnyAsync(p => p.SectionId == sectionId && p.TeacherUserId == userId, ct))
      throw AppException.NotYourSection();
  }

  public async Task EnsureSubjectAsync(Guid classId, Guid subjectId, CancellationToken ct)
  {
    var subject = await db.Subjects.AsNoTracking()
        .FirstOrDefaultAsync(s => s.Id == subjectId && s.ClassId == classId, ct)
        ?? throw AppException.SubjectNotFound();
    if (!currentUser.IsAdmin && subject.TeacherUserId != currentUser.Id)
      throw AppException.NotYourSubject();
  }
}
