using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Auth.Contracts;
using Admission.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Admission.Features.Auth.Application;

public sealed class CurrentUserQuery(AdmissionDbContext db, CurrentUser currentUser)
{
  public async Task<UserResponse> GetAsync(CancellationToken ct)
  {
    var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == currentUser.Id, ct)
        ?? throw AppException.Unauthenticated();

    return UserResponse.From(user);
  }
}
