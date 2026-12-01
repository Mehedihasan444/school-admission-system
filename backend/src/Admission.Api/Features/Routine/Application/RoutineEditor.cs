using Admission.Common.Errors;
using Admission.Domain;
using Admission.Features.Routine.Contracts;
using Admission.Infrastructure.Persistence;
using Admission.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Admission.Features.Routine.Application;

public sealed class RoutineEditor(AdmissionDbContext db, RoutineQueryService routine)
{
  public async Task<PeriodResponse> AddAsync(Guid sectionId, CreatePeriodRequest request, CancellationToken ct)
  {
    var (day, startsAt, endsAt) = Validate(request);

    await using var transaction = await db.Database.BeginTransactionAsync(ct);
    await db.LockRoutineAsync(ct);

    var section = await db.Sections.AsNoTracking().FirstOrDefaultAsync(s => s.Id == sectionId, ct)
        ?? throw AppException.SectionNotFound();
    var subject = await db.Subjects.AsNoTracking()
        .FirstOrDefaultAsync(s => s.Id == request.SubjectId && s.ClassId == section.ClassId, ct)
        ?? throw AppException.SubjectNotFound();

    var period = new RoutinePeriod
    {
      Id = Guid.CreateVersion7(),
      SectionId = sectionId,
      SubjectId = subject.Id,
      TeacherUserId = subject.TeacherUserId ?? throw AppException.SubjectHasNoTeacher(),
      Day = day,
      StartsAt = startsAt,
      EndsAt = endsAt
    };
    db.RoutinePeriods.Add(period);
    await SaveAsync(ct);
    await transaction.CommitAsync(ct);
    return await routine.GetAsync(period.Id, ct);
  }

  public async Task RemoveAsync(Guid periodId, CancellationToken ct)
  {
    if (await db.RoutinePeriods.Where(p => p.Id == periodId).ExecuteDeleteAsync(ct) == 0)
      throw AppException.PeriodNotFound();
  }

  private static (DayOfWeek Day, TimeOnly StartsAt, TimeOnly EndsAt) Validate(CreatePeriodRequest request)
  {
    if (request.Day is not { } day || !Enum.IsDefined(day))
      throw AppException.ValidationError("day", "must be a day of the week such as SUNDAY");

    var startsAt = RequireTime("startsAt", request.StartsAt);
    var endsAt = RequireTime("endsAt", request.EndsAt);
    if (startsAt >= endsAt)
      throw AppException.ValidationError("endsAt", "must be after startsAt");

    return (day, startsAt, endsAt);
  }

  private static TimeOnly RequireTime(string field, TimeOnly? value) =>
      value is { } time && time.Ticks % TimeSpan.TicksPerMinute == 0
          ? time
          : throw AppException.ValidationError(field, "must be a time in whole minutes such as 09:30:00");

  private async Task SaveAsync(CancellationToken ct)
  {
    try
    {
      await db.SaveChangesAsync(ct);
    }
    catch (DbUpdateException ex) when (ex.ViolatesConstraint(RoutinePeriodConfiguration.SectionOverlap))
    {
      throw AppException.SectionBusy();
    }
    catch (DbUpdateException ex) when (ex.ViolatesConstraint(RoutinePeriodConfiguration.TeacherOverlap))
    {
      throw AppException.TeacherBusy();
    }
  }
}
