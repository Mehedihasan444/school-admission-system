using Admission.Common.Accounts;
using Admission.Common.Errors;
using Admission.Common.Options;
using Admission.Domain;
using Admission.Features.Auth.Contracts;
using Admission.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Admission.Features.Auth.Application;

public sealed class DemoLoginHandler(AdmissionDbContext db, SessionFactory sessions, IOptions<AuthOptions> options)
{
  public async Task<IReadOnlyList<UserRole>> ListRolesAsync(CancellationToken ct)
  {
    var roles = new List<UserRole>();
    foreach (var role in DemoAccounts.Emails.Keys)
    {
      if (await FindAsync(role, ct) is not null)
        roles.Add(role);
    }

    return roles;
  }

  public async Task<Session> Handle(DemoLoginRequest request, CancellationToken ct)
  {
    var user = await FindAsync(ParseRole(request.Role), ct) ?? throw AppException.DemoNotAvailable();
    return await sessions.CreateAsync(user, ct);
  }

  // The role is checked too, because anyone can register a student with a demo email.
  private async Task<User?> FindAsync(UserRole role, CancellationToken ct)
  {
    if (!options.Value.DemoAccounts)
      return null;

    var email = DemoAccounts.Emails[role];
    return await db.Users.FirstOrDefaultAsync(u => u.Email == email && u.Role == role, ct);
  }

  private static UserRole ParseRole(string? role) => role switch
  {
    "ADMIN" => UserRole.Admin,
    "TEACHER" => UserRole.Teacher,
    "STUDENT" => UserRole.Student,
    _ => throw AppException.ValidationError("role", "must be ADMIN, TEACHER or STUDENT")
  };
}
