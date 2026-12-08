using Admission.Common.Errors;
using Admission.Domain;
using Admission.Features.Exams.Contracts;
using Admission.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Admission.Features.Exams.Application;

public sealed class ExamQueryService(AdmissionDbContext db)
{
  public async Task<IReadOnlyList<ExamResponse>> GetExamsAsync(Guid classId, CancellationToken ct)
  {
    if (!await db.Classes.AnyAsync(c => c.Id == classId, ct))
      throw AppException.ClassNotFound();

    return await Project(db.Exams.Where(e => e.ClassId == classId)).ToListAsync(ct);
  }

  public async Task<ExamResponse> GetAsync(Guid id, CancellationToken ct) =>
      await Project(db.Exams.Where(e => e.Id == id)).FirstOrDefaultAsync(ct)
      ?? throw AppException.ExamNotFound();

  private static IQueryable<ExamResponse> Project(IQueryable<Exam> exams) =>
      exams.OrderByDescending(e => e.HeldOn).ThenBy(e => e.Name).Select(e => new ExamResponse(
          e.Id, e.ClassId, e.Name, e.HeldOn, e.FullMarks, e.PublishedAt != null));
}
