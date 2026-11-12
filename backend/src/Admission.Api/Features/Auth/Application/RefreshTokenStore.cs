using System.Security.Cryptography;
using System.Text;
using Admission.Common.Options;
using Admission.Domain;
using Admission.Infrastructure.Persistence;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Admission.Features.Auth.Application;

public sealed class RefreshTokenStore(AdmissionDbContext db, IOptions<AuthOptions> options, TimeProvider clock)
{
  private const int TokenBytes = 32;

  public async Task<(string Token, DateTimeOffset ExpiresAt)> IssueAsync(Guid userId, CancellationToken ct)
  {
    var now = clock.GetUtcNow();
    var token = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(TokenBytes));
    var expiresAt = now.AddDays(options.Value.RefreshTokenDays);

    await db.RefreshTokens.Where(t => t.UserId == userId && t.ExpiresAt <= now).ExecuteDeleteAsync(ct);
    db.RefreshTokens.Add(new RefreshToken
    {
      Id = Guid.CreateVersion7(),
      UserId = userId,
      TokenHash = Hash(token),
      CreatedAt = now,
      ExpiresAt = expiresAt
    });
    await db.SaveChangesAsync(ct);

    return (token, expiresAt);
  }

  /// <summary>Removes the token and returns its owner. Only one of several parallel callers gets the owner.</summary>
  public async Task<Guid?> ConsumeAsync(string token, CancellationToken ct)
  {
    var hash = Hash(token);
    var now = clock.GetUtcNow();

    var owners = await db.Database
        .SqlQuery<Guid>($"DELETE FROM refresh_tokens WHERE token_hash = {hash} AND expires_at > {now} RETURNING user_id")
        .ToListAsync(ct);

    return owners.Count == 0 ? null : owners[0];
  }

  private static string Hash(string token) =>
      Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
