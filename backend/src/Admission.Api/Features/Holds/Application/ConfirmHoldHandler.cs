using Admission.Common.Errors;
using Admission.Common.Http;
using Admission.Domain;
using Admission.Features.Holds.Contracts;
using Admission.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Admission.Features.Holds.Application;

/// <summary>
/// Handles <c>POST /holds/{holdId}/confirm</c>. A single conditional UPDATE
/// decides the outcome, and the student profile is created in the same transaction.
/// </summary>
public sealed class ConfirmHoldHandler
{
  private readonly TimeProvider _clock;
  private readonly AdmissionDbContext _db;
  private readonly ILogger<ConfirmHoldHandler> _logger;

  public ConfirmHoldHandler(TimeProvider clock, AdmissionDbContext db, ILogger<ConfirmHoldHandler> logger)
  {
    _clock = clock;
    _db = db;
    _logger = logger;
  }

  public async Task<ConfirmHoldResponse> Handle(string holdId, string studentId, CancellationToken ct)
  {
    var now = _clock.GetUtcNow();

    if (!RouteParsing.TryParseId(holdId, out var holdGuid))
      throw AppException.HoldNotFound();

    await using var transaction = await _db.Database.BeginTransactionAsync(ct);
    var rows = await _db.Database.ExecuteSqlInterpolatedAsync(
        (FormattableString)$"UPDATE holds SET status = 'CONFIRMED', confirmed_at = {now} WHERE id = {holdGuid} AND student_id = {studentId} AND status = 'HELD' AND expires_at > {now}",
        ct);

    if (rows == 1)
    {
      await CreateProfileAsync(studentId, now, ct);
      await transaction.CommitAsync(ct);
      _logger.HoldConfirmed(holdGuid);
      return new ConfirmHoldResponse(holdId, HoldStatus.Confirmed);
    }

    // 0 rows affected - load to determine the exact error.
    var hold = await _db.Holds.FirstOrDefaultAsync(h => h.Id == holdGuid, ct);
    if (hold is null)
      throw AppException.HoldNotFound();

    if (hold.StudentId != studentId)
      throw AppException.HoldNotFound();

    var effective = HoldRules.EffectiveStatus(hold, now);
    return effective switch
    {
      HoldStatus.Confirmed => new ConfirmHoldResponse(holdId, HoldStatus.Confirmed),
      HoldStatus.Cancelled => throw AppException.HoldCancelled(),
      HoldStatus.Expired => throw AppException.HoldExpired(),
      _ => throw AppException.HoldExpired()
    };
  }

  private async Task CreateProfileAsync(string studentId, DateTimeOffset admittedAt, CancellationToken ct) =>
      await _db.Database.ExecuteSqlInterpolatedAsync(
          $"""
          INSERT INTO student_profiles (user_id, admitted_at)
          SELECT id, {admittedAt} FROM users WHERE student_id = {studentId}
          ON CONFLICT (user_id) DO NOTHING
          """,
          ct);
}
