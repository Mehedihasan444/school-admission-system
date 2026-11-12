using Admission.Common.Accounts;
using Admission.Common.Errors;
using Admission.Common.Options;
using Admission.Domain;
using Admission.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Admission.Features.Auth.Startup;

public sealed class AdminAccountInitializer(
    AdmissionDbContext db,
    AccountCreator accounts,
    IOptions<AuthOptions> options)
{
  private const string DefaultName = "Administrator";

  public async Task EnsureCreatedAsync(CancellationToken ct)
  {
    var settings = options.Value;
    if (string.IsNullOrWhiteSpace(settings.AdminEmail) || string.IsNullOrWhiteSpace(settings.AdminPassword))
      return;

    var details = AccountValidator.Validate(DefaultName, settings.AdminEmail, settings.AdminPassword);
    if (await db.Users.AnyAsync(u => u.Email == details.Email, ct))
      return;

    try
    {
      await accounts.CreateAsync(details, UserRole.Admin, studentId: null, ct);
    }
    catch (AppException ex) when (ex.Code == ErrorCodes.EmailTaken)
    {
      // Another API process created it first.
    }
  }
}
