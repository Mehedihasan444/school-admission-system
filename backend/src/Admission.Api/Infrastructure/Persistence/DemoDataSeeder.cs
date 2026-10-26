using Admission.Domain;
using Microsoft.EntityFrameworkCore;

namespace Admission.Infrastructure.Persistence;

/// <summary>Adds sample classes to an empty database so a fresh install has something to show.</summary>
public sealed class DemoDataSeeder(AdmissionDbContext db, TimeProvider clock)
{
  private const int SeedAdvisoryLockId = 727275;

  private static readonly (string Name, int TotalSeats)[] demoClasses =
  [
    ("Class 1 - Morning Shift", 40),
    ("Class 3 - Day Shift", 35),
    ("Class 6 - Morning Shift", 60),
    ("Class 9 - Science", 2)
  ];

  public async Task SeedAsync(CancellationToken ct)
  {
    await using var transaction = await db.Database.BeginTransactionAsync(ct);
    await db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock({SeedAdvisoryLockId})", ct);

    if (await db.Classes.AnyAsync(ct))
      return;

    var now = clock.GetUtcNow();
    db.Classes.AddRange(demoClasses.Select(c => new ClassEntity
    {
      Id = Guid.CreateVersion7(),
      Name = c.Name,
      TotalSeats = c.TotalSeats,
      CreatedAt = now
    }));

    await db.SaveChangesAsync(ct);
    await transaction.CommitAsync(ct);
  }
}
