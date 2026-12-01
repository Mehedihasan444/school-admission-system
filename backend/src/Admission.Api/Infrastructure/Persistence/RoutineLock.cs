using Microsoft.EntityFrameworkCore;

namespace Admission.Infrastructure.Persistence;

public static class RoutineLock
{
  private const long Key = 727276;

  /// <summary>
  /// Routine changes run one at a time until the transaction ends. The exclusion constraints alone
  /// would keep the data correct, but two overlapping inserts could deadlock on them.
  /// </summary>
  public static Task LockRoutineAsync(this AdmissionDbContext db, CancellationToken ct) =>
      db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock({Key})", ct);
}
