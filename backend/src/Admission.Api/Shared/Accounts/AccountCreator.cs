using Admission.Common.Errors;
using Admission.Domain;
using Admission.Infrastructure.Persistence;
using Admission.Infrastructure.Persistence.Configurations;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Admission.Common.Accounts;

public sealed class AccountCreator(AdmissionDbContext db, IPasswordHasher<User> hasher, TimeProvider clock)
{
  public async Task<User> CreateAsync(AccountDetails details, UserRole role, string? studentId, CancellationToken ct)
  {
    var user = new User
    {
      Id = Guid.CreateVersion7(),
      FullName = details.FullName,
      Email = details.Email,
      Role = role,
      StudentId = studentId,
      CreatedAt = clock.GetUtcNow()
    };
    user.PasswordHash = hasher.HashPassword(user, details.Password);
    db.Users.Add(user);
    if (role == UserRole.Teacher)
      db.TeacherProfiles.Add(new TeacherProfile { UserId = user.Id });

    try
    {
      await db.SaveChangesAsync(ct);
    }
    catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } pg)
    {
      db.ChangeTracker.Clear();
      throw pg.ConstraintName == UserConfiguration.StudentIdIndex
          ? AppException.StudentIdTaken()
          : AppException.EmailTaken();
    }

    return user;
  }
}
