using Admission.Common.Errors;
using Admission.Domain;
using Admission.Features.Subjects.Contracts;
using Admission.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Admission.Features.Subjects.Application;

public sealed class SubjectQueryService(AdmissionDbContext db)
{
  public async Task<IReadOnlyList<SubjectResponse>> GetSubjectsAsync(Guid classId, CancellationToken ct)
  {
    if (!await db.Classes.AnyAsync(c => c.Id == classId, ct))
      throw AppException.ClassNotFound();

    return await Project(db.Subjects.Where(s => s.ClassId == classId)).ToListAsync(ct);
  }

  public async Task<SubjectResponse> GetAsync(Guid id, CancellationToken ct) =>
      await Project(db.Subjects.Where(s => s.Id == id)).FirstOrDefaultAsync(ct)
      ?? throw AppException.SubjectNotFound();

  private IQueryable<SubjectResponse> Project(IQueryable<Subject> subjects) =>
      subjects.OrderBy(s => s.Name).Select(s => new SubjectResponse(
          s.Id,
          s.ClassId,
          s.Name,
          s.TeacherUserId,
          db.Users.Where(u => u.Id == s.TeacherUserId).Select(u => u.FullName).FirstOrDefault()));
}
