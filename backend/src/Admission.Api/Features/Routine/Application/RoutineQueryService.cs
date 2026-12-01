using Admission.Common.Errors;
using Admission.Domain;
using Admission.Features.Routine.Contracts;
using Admission.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Admission.Features.Routine.Application;

public sealed class RoutineQueryService(AdmissionDbContext db)
{
  public async Task<IReadOnlyList<PeriodResponse>> GetForSectionAsync(Guid sectionId, CancellationToken ct)
  {
    if (!await db.Sections.AnyAsync(s => s.Id == sectionId, ct))
      throw AppException.SectionNotFound();

    return await Project(db.RoutinePeriods.Where(p => p.SectionId == sectionId)).ToListAsync(ct);
  }

  /// <summary>Periods a teacher gives, or periods of the sections a student is in.</summary>
  public async Task<IReadOnlyList<PeriodResponse>> GetForUserAsync(Guid userId, CancellationToken ct) =>
      await Project(db.RoutinePeriods.Where(p =>
          p.TeacherUserId == userId ||
          db.SectionStudents.Any(s => s.SectionId == p.SectionId && s.StudentUserId == userId))).ToListAsync(ct);

  public Task<PeriodResponse> GetAsync(Guid id, CancellationToken ct) =>
      Project(db.RoutinePeriods.Where(p => p.Id == id)).SingleAsync(ct);

  private IQueryable<PeriodResponse> Project(IQueryable<RoutinePeriod> periods) =>
      from period in periods
      join subject in db.Subjects on period.SubjectId equals subject.Id
      join teacher in db.Users on period.TeacherUserId equals teacher.Id
      join section in db.Sections on period.SectionId equals section.Id
      join @class in db.Classes on section.ClassId equals @class.Id
      orderby period.Day, period.StartsAt, period.Id
      select new PeriodResponse
      {
        Id = period.Id,
        Day = period.Day,
        StartsAt = period.StartsAt,
        EndsAt = period.EndsAt,
        SubjectId = subject.Id,
        SubjectName = subject.Name,
        TeacherId = teacher.Id,
        TeacherName = teacher.FullName,
        SectionId = section.Id,
        SectionName = section.Name,
        ClassName = @class.Name
      };
}
