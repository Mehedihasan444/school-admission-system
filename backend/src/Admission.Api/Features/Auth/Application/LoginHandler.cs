using Admission.Common.Accounts;
using Admission.Common.Errors;
using Admission.Domain;
using Admission.Features.Auth.Contracts;
using Admission.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Admission.Features.Auth.Application;

public sealed class LoginHandler(AdmissionDbContext db, IPasswordHasher<User> hasher, SessionFactory sessions)
{
  private static readonly User unknownUser = new()
  {
    PasswordHash = new PasswordHasher<User>().HashPassword(new User(), Guid.NewGuid().ToString())
  };

  public async Task<Session> Handle(LoginRequest request, CancellationToken ct)
  {
    var email = AccountValidator.NormalizeEmail(request.Email);
    var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

    // Hash even for unknown emails, so response time does not reveal which emails exist.
    var target = user ?? unknownUser;
    var result = hasher.VerifyHashedPassword(target, target.PasswordHash, request.Password ?? "");
    if (user is null || result == PasswordVerificationResult.Failed)
      throw AppException.InvalidCredentials();

    return await sessions.CreateAsync(user, ct);
  }
}
