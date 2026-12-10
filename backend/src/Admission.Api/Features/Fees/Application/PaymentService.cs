using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Domain;
using Admission.Features.Fees.Contracts;
using Admission.Infrastructure.Persistence;
using Admission.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Admission.Features.Fees.Application;

public sealed class PaymentService(AdmissionDbContext db, CurrentUser currentUser, TimeProvider clock)
{
  public async Task<PaymentResponse> RecordAsync(Guid feeId, RecordPaymentRequest request, CancellationToken ct)
  {
    var studentId = request.StudentId
        ?? throw AppException.ValidationError("studentId", "is required");
    var fee = await db.Fees.AsNoTracking().FirstOrDefaultAsync(f => f.Id == feeId, ct)
        ?? throw AppException.FeeNotFound();
    if (!await db.AdmittedStudents(fee.ClassId).AnyAsync(u => u.Id == studentId, ct))
      throw AppException.StudentNotInClass();

    var payment = new FeePayment
    {
      Id = Guid.CreateVersion7(),
      FeeId = feeId,
      StudentUserId = studentId,
      ReceivedByUserId = currentUser.Id,
      PaidAt = clock.GetUtcNow()
    };
    db.FeePayments.Add(payment);
    try
    {
      await db.SaveChangesAsync(ct);
    }
    catch (DbUpdateException ex) when (ex.ViolatesConstraint(FeePaymentConfiguration.ActivePaymentIndex))
    {
      throw AppException.FeeAlreadyPaid();
    }

    return new PaymentResponse(payment.ReceiptNo, payment.PaidAt);
  }

  public async Task VoidAsync(long receiptNo, CancellationToken ct)
  {
    var userId = currentUser.Id;
    var now = clock.GetUtcNow();
    var updated = await db.FeePayments
        .Where(p => p.ReceiptNo == receiptNo && p.VoidedAt == null)
        .ExecuteUpdateAsync(set => set
            .SetProperty(p => p.VoidedAt, now)
            .SetProperty(p => p.VoidedByUserId, userId), ct);
    if (updated == 0)
      throw AppException.PaymentNotFound();
  }
}
