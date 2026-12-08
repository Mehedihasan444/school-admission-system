using Admission.Common.Errors;
using Admission.Common.Validation;
using Admission.Domain;
using Admission.Features.Exams.Contracts;
using Admission.Infrastructure.Persistence;
using Admission.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Admission.Features.Exams.Application;

public sealed class ExamEditor(AdmissionDbContext db, ExamQueryService exams, TimeProvider clock)
{
  private const int MaxNameLength = 100;
  private const int MaxFullMarks = 1000;

  public async Task<ExamResponse> CreateAsync(Guid classId, CreateExamRequest request, CancellationToken ct)
  {
    var exam = new Exam
    {
      Id = Guid.CreateVersion7(),
      ClassId = classId,
      Name = ProfileRules.RequireText("name", request.Name, MaxNameLength),
      HeldOn = request.HeldOn ?? throw AppException.ValidationError("heldOn", "must be a date such as 2026-12-22"),
      FullMarks = request.FullMarks is >= 1 and <= MaxFullMarks and var fullMarks
          ? fullMarks
          : throw AppException.ValidationError("fullMarks", $"must be 1 to {MaxFullMarks}")
    };
    if (!await db.Classes.AnyAsync(c => c.Id == classId, ct))
      throw AppException.ClassNotFound();

    db.Exams.Add(exam);
    try
    {
      await db.SaveChangesAsync(ct);
    }
    catch (DbUpdateException ex) when (ex.ViolatesConstraint(ExamConfiguration.NameIndex))
    {
      throw AppException.ExamNameTaken();
    }

    return await exams.GetAsync(exam.Id, ct);
  }

  public async Task DeleteAsync(Guid id, CancellationToken ct)
  {
    try
    {
      if (await db.Exams.Where(e => e.Id == id).ExecuteDeleteAsync(ct) == 0)
        throw AppException.ExamNotFound();
    }
    catch (PostgresException ex) when (ex.ViolatesForeignKey())
    {
      throw AppException.ExamHasMarks();
    }
  }

  /// <summary>Shows the results to students. Every student needs a mark in every subject first.</summary>
  public async Task PublishAsync(Guid id, CancellationToken ct)
  {
    await using var transaction = await db.Database.BeginTransactionAsync(ct);
    var exam = await db.Exams.FromSql($"SELECT * FROM exams WHERE id = {id} FOR UPDATE").FirstOrDefaultAsync(ct)
        ?? throw AppException.ExamNotFound();
    if (exam.PublishedAt is not null)
      return;

    if (!await HasAllMarksAsync(exam, ct))
      throw AppException.MarksIncomplete();

    exam.PublishedAt = clock.GetUtcNow();
    await db.SaveChangesAsync(ct);
    await transaction.CommitAsync(ct);
  }

  public async Task UnpublishAsync(Guid id, CancellationToken ct)
  {
    var updated = await db.Exams.Where(e => e.Id == id)
        .ExecuteUpdateAsync(set => set.SetProperty(e => e.PublishedAt, (DateTimeOffset?)null), ct);
    if (updated == 0)
      throw AppException.ExamNotFound();
  }

  private async Task<bool> HasAllMarksAsync(Exam exam, CancellationToken ct)
  {
    var papers =
        from student in db.AdmittedStudents(exam.ClassId)
        from subject in db.Subjects.Where(s => s.ClassId == exam.ClassId)
        select new { StudentId = student.Id, SubjectId = subject.Id };

    return await papers.AnyAsync(ct) && !await papers.AnyAsync(p => !db.ExamMarks.Any(m =>
        m.ExamId == exam.Id && m.SubjectId == p.SubjectId && m.StudentUserId == p.StudentId), ct);
  }
}
