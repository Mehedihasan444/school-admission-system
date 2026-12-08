using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Domain;
using Admission.Features.Exams.Contracts;
using Admission.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Admission.Features.Exams.Application;

public sealed class MarkService(
    AdmissionDbContext db,
    TeachingAccess access,
    CurrentUser currentUser,
    TimeProvider clock)
{
  public async Task<IReadOnlyList<MarkRow>> GetAsync(Guid examId, Guid subjectId, CancellationToken ct)
  {
    var exam = await db.Exams.AsNoTracking().FirstOrDefaultAsync(e => e.Id == examId, ct)
        ?? throw AppException.ExamNotFound();
    await access.EnsureSubjectAsync(exam.ClassId, subjectId, ct);

    return await (
        from student in db.AdmittedStudents(exam.ClassId)
        orderby student.FullName, student.Id
        select new MarkRow(
            student.Id,
            student.FullName,
            (from member in db.SectionStudents
             join section in db.Sections on member.SectionId equals section.Id
             where member.ClassId == exam.ClassId && member.StudentUserId == student.Id
             select section.Name).FirstOrDefault(),
            db.ExamMarks
                .Where(m => m.ExamId == examId && m.SubjectId == subjectId && m.StudentUserId == student.Id)
                .Select(m => (decimal?)m.Score)
                .FirstOrDefault()))
        .ToListAsync(ct);
  }

  public async Task EnterAsync(Guid examId, Guid subjectId, EnterMarksRequest request, CancellationToken ct)
  {
    await using var transaction = await db.Database.BeginTransactionAsync(ct);

    // The shared lock keeps the exam from being published while marks change.
    var exam = await db.Exams.FromSql($"SELECT * FROM exams WHERE id = {examId} FOR SHARE")
        .AsNoTracking().FirstOrDefaultAsync(ct)
        ?? throw AppException.ExamNotFound();
    await access.EnsureSubjectAsync(exam.ClassId, subjectId, ct);
    if (exam.PublishedAt is not null)
      throw AppException.ExamPublished();

    var scores = ReadEntries(request, exam.FullMarks);
    var studentIds = scores.Keys.Order().ToArray();
    if (await db.AdmittedStudents(exam.ClassId).CountAsync(u => studentIds.Contains(u.Id), ct) != studentIds.Length)
      throw AppException.StudentNotInClass();

    var values = studentIds.Select(id => scores[id]).ToArray();
    await db.Database.ExecuteSqlInterpolatedAsync(
        $"""
        INSERT INTO exam_marks (exam_id, subject_id, student_user_id, score, entered_by_user_id, entered_at)
        SELECT {examId}, {subjectId}, entry.student_id, entry.score, {currentUser.Id}, {clock.GetUtcNow()}
        FROM unnest({studentIds}, {values}) AS entry(student_id, score)
        ON CONFLICT (exam_id, subject_id, student_user_id) DO UPDATE
        SET score = excluded.score, entered_by_user_id = excluded.entered_by_user_id, entered_at = excluded.entered_at
        """,
        ct);
    await transaction.CommitAsync(ct);
  }

  private static Dictionary<Guid, decimal> ReadEntries(EnterMarksRequest request, int fullMarks)
  {
    if (request.Entries is not { Count: > 0 } entries)
      throw AppException.ValidationError("entries", "must have at least one student");

    var scores = new Dictionary<Guid, decimal>();
    foreach (var entry in entries)
    {
      if (entry is not { StudentId: { } studentId, Score: { } score }
          || score < 0 || score > fullMarks || decimal.Round(score, 2) != score)
        throw AppException.ValidationError("entries", $"each score must be 0 to {fullMarks} with at most two decimals");
      if (!scores.TryAdd(studentId, score))
        throw AppException.ValidationError("entries", "must list each student once");
    }

    return scores;
  }
}
