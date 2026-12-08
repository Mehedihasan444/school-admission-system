using Admission.Common.Errors;
using Admission.Domain;
using Admission.Features.Exams.Contracts;
using Admission.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Admission.Features.Exams.Application;

public sealed class ResultQueryService(AdmissionDbContext db)
{
  private sealed record Mark(Guid ExamId, Guid StudentId, string Subject, decimal Score);

  /// <summary>Results of a published exam, best first.</summary>
  public async Task<IReadOnlyList<StudentResultRow>> GetForExamAsync(Guid examId, CancellationToken ct)
  {
    var exam = await db.Exams.AsNoTracking().FirstOrDefaultAsync(e => e.Id == examId, ct)
        ?? throw AppException.ExamNotFound();
    if (exam.PublishedAt is null)
      throw AppException.ExamNotPublished();

    var marks = (await ReadMarksAsync(db.ExamMarks.Where(m => m.ExamId == examId), ct)).ToLookup(m => m.StudentId);
    var students = await (
        from user in db.Users
        where db.ExamMarks.Any(m => m.ExamId == examId && m.StudentUserId == user.Id)
        select new
        {
          user.Id,
          user.FullName,
          Section = (from member in db.SectionStudents
                     join section in db.Sections on member.SectionId equals section.Id
                     where member.ClassId == exam.ClassId && member.StudentUserId == user.Id
                     select section.Name).FirstOrDefault()
        }).ToListAsync(ct);

    return students
        .Select(s => new StudentResultRow(s.Id, s.FullName, s.Section, Summarize(marks[s.Id], exam.FullMarks)))
        .OrderByDescending(r => r.Result.Gpa)
        .ThenByDescending(r => r.Result.Total)
        .ThenBy(r => r.FullName, StringComparer.Ordinal)
        .ToList();
  }

  public async Task<IReadOnlyList<MyExamResponse>> GetForStudentAsync(Guid studentUserId, CancellationToken ct)
  {
    var marks = (await ReadMarksAsync(db.ExamMarks.Where(m => m.StudentUserId == studentUserId), ct))
        .ToLookup(m => m.ExamId);
    var exams = await (
        from exam in db.Exams
        join @class in db.Classes on exam.ClassId equals @class.Id
        where exam.PublishedAt != null
            && db.ExamMarks.Any(m => m.ExamId == exam.Id && m.StudentUserId == studentUserId)
        orderby exam.HeldOn descending, exam.Name
        select new { Exam = exam, ClassName = @class.Name }).AsNoTracking().ToListAsync(ct);

    return exams.Select(x => new MyExamResponse(
        x.Exam.Id,
        x.Exam.Name,
        x.ClassName,
        x.Exam.HeldOn,
        x.Exam.FullMarks,
        Summarize(marks[x.Exam.Id], x.Exam.FullMarks))).ToList();
  }

  private async Task<List<Mark>> ReadMarksAsync(IQueryable<ExamMark> marks, CancellationToken ct) =>
      await (
          from mark in marks
          join subject in db.Subjects on mark.SubjectId equals subject.Id
          orderby subject.Name
          select new Mark(mark.ExamId, mark.StudentUserId, subject.Name, mark.Score)).ToListAsync(ct);

  private static ExamResult Summarize(IEnumerable<Mark> marks, int fullMarks)
  {
    var graded = marks.Select(m => (Mark: m, Grade: GradeRules.ForScore(m.Score, fullMarks))).ToList();
    var overall = GradeRules.Overall(graded.ConvertAll(x => x.Grade));
    return new ExamResult(
        graded.Sum(x => x.Mark.Score),
        overall.Point,
        overall.Letter,
        graded.ConvertAll(x => new SubjectResult(x.Mark.Subject, x.Mark.Score, x.Grade.Letter)));
  }
}
