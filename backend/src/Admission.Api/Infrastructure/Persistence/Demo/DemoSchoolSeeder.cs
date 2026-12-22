using Admission.Common.Accounts;
using Admission.Common.Validation;
using Admission.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Admission.Infrastructure.Persistence.Demo;

/// <summary>Adds the demo accounts once, together with a class that gives each of them something to show.</summary>
public sealed class DemoSchoolSeeder(AdmissionDbContext db, IPasswordHasher<User> hasher, TimeProvider clock)
{
  private const int SeedAdvisoryLockId = 727276;

  public async Task SeedAsync(CancellationToken ct)
  {
    await using var transaction = await db.Database.BeginTransactionAsync(ct);
    await db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock({SeedAdvisoryLockId})", ct);

    var emails = DemoAccounts.Emails.Values;
    if (await db.Users.AnyAsync(u => emails.Contains(u.Email) || DemoPeople.StudentIds.Contains(u.StudentId!), ct))
      return;

    var people = DemoPeople.Create(hasher, clock.GetUtcNow());
    db.AddRange(people.All);
    db.AddRange(DemoSchool.Create(people, clock.GetUtcNow(), clock.GetToday()));

    await db.SaveChangesAsync(ct);
    await transaction.CommitAsync(ct);
  }
}
