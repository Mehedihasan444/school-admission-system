using Admission.Common.Errors;
using Admission.Domain;
using Admission.Features.Sections.Contracts;
using Admission.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Admission.Features.Sections.Application;

public sealed class SectionQueryService(AdmissionDbContext db)
{
  public async Task<IReadOnlyList<SectionResponse>> GetSectionsAsync(Guid classId, CancellationToken ct)
  {
    await EnsureClassExistsAsync(classId, ct);
    return await Project(db.Sections.Where(s => s.ClassId == classId)).ToListAsync(ct);
  }

  public async Task<SectionResponse> GetAsync(Guid id, CancellationToken ct) =>
      await Project(db.Sections.Where(s => s.Id == id)).FirstOrDefaultAsync(ct)
      ?? throw AppException.SectionNotFound();

  public async Task<IReadOnlyList<ClassStudentResponse>> GetClassStudentsAsync(Guid classId, CancellationToken ct)
  {
    await EnsureClassExistsAsync(classId, ct);
    return await (
        from hold in db.Holds
        join user in db.Users on hold.StudentId equals user.StudentId
        where hold.ClassId == classId && hold.Status == HoldStatus.Confirmed
        orderby user.FullName, user.Id
        select new ClassStudentResponse(
            user.Id,
            user.FullName,
            user.StudentId!,
            db.SectionStudents
                .Where(s => s.ClassId == classId && s.StudentUserId == user.Id)
                .Select(s => (Guid?)s.SectionId)
                .FirstOrDefault()))
        .ToListAsync(ct);
  }

  public async Task<IReadOnlyList<MySectionResponse>> GetForTeacherAsync(Guid teacherUserId, CancellationToken ct) =>
      await (
          from section in db.Sections
          join @class in db.Classes on section.ClassId equals @class.Id
          where db.RoutinePeriods.Any(p => p.SectionId == section.Id && p.TeacherUserId == teacherUserId)
          orderby @class.Name, section.Name
          select new MySectionResponse(section.Id, section.Name, @class.Name))
          .ToListAsync(ct);

  private async Task EnsureClassExistsAsync(Guid classId, CancellationToken ct)
  {
    if (!await db.Classes.AnyAsync(c => c.Id == classId, ct))
      throw AppException.ClassNotFound();
  }

  private IQueryable<SectionResponse> Project(IQueryable<Section> sections) =>
      sections.OrderBy(s => s.Name).Select(s => new SectionResponse(
          s.Id, s.ClassId, s.Name, db.SectionStudents.Count(x => x.SectionId == s.Id)));
}
