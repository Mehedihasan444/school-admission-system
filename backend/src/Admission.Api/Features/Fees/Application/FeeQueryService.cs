using Admission.Common.Errors;
using Admission.Common.Validation;
using Admission.Domain;
using Admission.Features.Fees.Contracts;
using Admission.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Admission.Features.Fees.Application;

public sealed class FeeQueryService(AdmissionDbContext db, TimeProvider clock)
{
  private IQueryable<FeePayment> ActivePayments => db.FeePayments.Where(p => p.VoidedAt == null);

  public async Task<IReadOnlyList<FeeResponse>> GetFeesAsync(Guid classId, CancellationToken ct)
  {
    if (!await db.Classes.AnyAsync(c => c.Id == classId, ct))
      throw AppException.ClassNotFound();

    return await Project(db.Fees.Where(f => f.ClassId == classId)).ToListAsync(ct);
  }

  public async Task<FeeResponse> GetAsync(Guid id, CancellationToken ct) =>
      await Project(db.Fees.Where(f => f.Id == id)).FirstOrDefaultAsync(ct)
      ?? throw AppException.FeeNotFound();

  public async Task<IReadOnlyList<FeeStudentRow>> GetStudentsAsync(Guid feeId, CancellationToken ct)
  {
    var fee = await db.Fees.AsNoTracking().FirstOrDefaultAsync(f => f.Id == feeId, ct)
        ?? throw AppException.FeeNotFound();

    return await (
        from student in db.AdmittedStudents(fee.ClassId)
        join payment in ActivePayments.Where(p => p.FeeId == feeId)
            on student.Id equals payment.StudentUserId into payments
        from payment in payments.DefaultIfEmpty()
        orderby student.FullName, student.Id
        select new FeeStudentRow(
            student.Id,
            student.FullName,
            student.StudentId!,
            payment == null ? null : new PaymentResponse(payment.ReceiptNo, payment.PaidAt)))
        .ToListAsync(ct);
  }

  public async Task<IReadOnlyList<MyFeeResponse>> GetForStudentAsync(
      Guid userId, string studentId, CancellationToken ct)
  {
    var today = clock.GetToday();
    return await (
        from fee in db.Fees
        join @class in db.Classes on fee.ClassId equals @class.Id
        join payment in ActivePayments.Where(p => p.StudentUserId == userId)
            on fee.Id equals payment.FeeId into payments
        from payment in payments.DefaultIfEmpty()
        where db.Holds.Any(h =>
            h.ClassId == fee.ClassId && h.StudentId == studentId && h.Status == HoldStatus.Confirmed)
        orderby fee.DueOn descending, fee.Title
        select new MyFeeResponse(
            fee.Id,
            fee.Title,
            @class.Name,
            fee.Amount,
            fee.DueOn,
            payment == null && fee.DueOn < today,
            payment == null ? null : new PaymentResponse(payment.ReceiptNo, payment.PaidAt)))
        .ToListAsync(ct);
  }

  private IQueryable<FeeResponse> Project(IQueryable<Fee> fees) =>
      fees.OrderByDescending(f => f.DueOn).ThenBy(f => f.Title).Select(f => new FeeResponse(
          f.Id,
          f.ClassId,
          f.Title,
          f.Amount,
          f.DueOn,
          db.Users.Count(u => db.Holds.Any(h =>
              h.StudentId == u.StudentId && h.ClassId == f.ClassId && h.Status == HoldStatus.Confirmed)),
          ActivePayments.Count(p => p.FeeId == f.Id)));
}
