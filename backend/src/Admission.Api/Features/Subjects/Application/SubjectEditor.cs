using Admission.Common.Errors;
using Admission.Common.Validation;
using Admission.Domain;
using Admission.Features.Subjects.Contracts;
using Admission.Infrastructure.Persistence;
using Admission.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Admission.Features.Subjects.Application;

public sealed class SubjectEditor(AdmissionDbContext db, SubjectQueryService subjects)
{
  private const int MaxNameLength = 100;

  public async Task<SubjectResponse> CreateAsync(Guid classId, SubjectRequest request, CancellationToken ct)
  {
    var name = ProfileRules.RequireText("name", request.Name, MaxNameLength);
    if (!await db.Classes.AnyAsync(c => c.Id == classId, ct))
      throw AppException.ClassNotFound();
    await EnsureTeacherExistsAsync(request.TeacherId, ct);

    var subject = new Subject
    {
      Id = Guid.CreateVersion7(),
      ClassId = classId,
      Name = name,
      TeacherUserId = request.TeacherId
    };
    db.Subjects.Add(subject);
    await SaveAsync(ct);
    return await subjects.GetAsync(subject.Id, ct);
  }

  public async Task<SubjectResponse> UpdateAsync(Guid id, SubjectRequest request, CancellationToken ct)
  {
    var name = ProfileRules.RequireText("name", request.Name, MaxNameLength);
    await EnsureTeacherExistsAsync(request.TeacherId, ct);

    await using var transaction = await db.Database.BeginTransactionAsync(ct);
    await db.LockRoutineAsync(ct);
    var subject = await db.Subjects.FirstOrDefaultAsync(s => s.Id == id, ct)
        ?? throw AppException.SubjectNotFound();

    if (subject.TeacherUserId != request.TeacherId)
      await ChangeTeacherOfPeriodsAsync(id, request.TeacherId, ct);

    subject.Name = name;
    subject.TeacherUserId = request.TeacherId;
    await SaveAsync(ct);
    await transaction.CommitAsync(ct);
    return await subjects.GetAsync(id, ct);
  }

  public async Task DeleteAsync(Guid id, CancellationToken ct)
  {
    try
    {
      if (await db.Subjects.Where(s => s.Id == id).ExecuteDeleteAsync(ct) == 0)
        throw AppException.SubjectNotFound();
    }
    catch (PostgresException ex) when (ex.ViolatesForeignKey())
    {
      throw AppException.SubjectInUse();
    }
  }

  private async Task ChangeTeacherOfPeriodsAsync(Guid subjectId, Guid? teacherId, CancellationToken ct)
  {
    var periods = db.RoutinePeriods.Where(p => p.SubjectId == subjectId);
    if (teacherId is not { } newTeacherId)
    {
      if (await periods.AnyAsync(ct))
        throw AppException.SubjectInUse();
      return;
    }

    try
    {
      await periods.ExecuteUpdateAsync(set => set.SetProperty(p => p.TeacherUserId, newTeacherId), ct);
    }
    catch (PostgresException ex) when (ex.ViolatesConstraint(RoutinePeriodConfiguration.TeacherOverlap))
    {
      throw AppException.TeacherBusy();
    }
  }

  private async Task EnsureTeacherExistsAsync(Guid? teacherId, CancellationToken ct)
  {
    if (teacherId is not null && !await db.TeacherProfiles.AnyAsync(t => t.UserId == teacherId, ct))
      throw AppException.TeacherNotFound();
  }

  private async Task SaveAsync(CancellationToken ct)
  {
    try
    {
      await db.SaveChangesAsync(ct);
    }
    catch (DbUpdateException ex) when (ex.ViolatesConstraint(SubjectConfiguration.NameIndex))
    {
      throw AppException.SubjectNameTaken();
    }
  }
}
