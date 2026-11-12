using Admission.Common.Errors;
using Admission.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Admission.Features.Auth.Application;

public sealed class RefreshSessionHandler(
    AdmissionDbContext db,
    RefreshTokenStore refreshTokens,
    SessionFactory sessions)
{
  public async Task<Session> Handle(string? refreshToken, CancellationToken ct)
  {
    if (string.IsNullOrEmpty(refreshToken))
      throw AppException.Unauthenticated();

    await using var transaction = await db.Database.BeginTransactionAsync(ct);
    var userId = await refreshTokens.ConsumeAsync(refreshToken, ct) ?? throw AppException.Unauthenticated();
    var user = await db.Users.SingleAsync(u => u.Id == userId, ct);
    var session = await sessions.CreateAsync(user, ct);
    await transaction.CommitAsync(ct);

    return session;
  }
}
