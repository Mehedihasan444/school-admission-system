using Admission.Common.Validation;
using Admission.Domain;
using Admission.Features.Dashboard.Contracts;
using Admission.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Admission.Features.Dashboard.Application;

public sealed class DashboardQueryService(AdmissionDbContext db, TimeProvider clock)
{
  public async Task<DashboardResponse> GetAsync(CancellationToken ct)
  {
    var confirmed = db.Holds.Where(h => h.Status == HoldStatus.Confirmed);

    return new DashboardResponse(
        await db.Classes.CountAsync(ct),
        await db.Users.CountAsync(u => u.Role == UserRole.Teacher, ct),
        await confirmed.Select(h => h.StudentId).Distinct().CountAsync(ct),
        await db.Classes.SumAsync(c => c.TotalSeats, ct),
        await confirmed.CountAsync(ct),
        await GetAttendanceAsync(ct),
        await GetFeesAsync(ct));
  }

  private async Task<AttendanceSummary> GetAttendanceAsync(CancellationToken ct)
  {
    var today = clock.GetToday();
    var counts = await db.AttendanceRecords
        .Where(r => r.Date == today)
        .GroupBy(r => r.Status)
        .Select(g => new { Status = g.Key, Count = g.Count() })
        .ToDictionaryAsync(x => x.Status, x => x.Count, ct);

    return new AttendanceSummary(
        counts.GetValueOrDefault(AttendanceStatus.Present),
        counts.GetValueOrDefault(AttendanceStatus.Late),
        counts.GetValueOrDefault(AttendanceStatus.Absent));
  }

  private async Task<FeeSummary> GetFeesAsync(CancellationToken ct)
  {
    var payments = db.FeePayments.Where(p => p.VoidedAt == null);
    var collected = await (
        from payment in payments
        join fee in db.Fees on payment.FeeId equals fee.Id
        select fee.Amount).SumAsync(ct);
    var outstanding = await (
        from fee in db.Fees
        join hold in db.Holds on fee.ClassId equals hold.ClassId
        join student in db.Users on hold.StudentId equals student.StudentId
        where hold.Status == HoldStatus.Confirmed
            && !payments.Any(p => p.FeeId == fee.Id && p.StudentUserId == student.Id)
        select fee.Amount).SumAsync(ct);

    return new FeeSummary(collected, outstanding);
  }
}
