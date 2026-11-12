using Admission.Domain;
using Admission.Features.Auth.Contracts;

namespace Admission.Features.Auth.Application;

public sealed class SessionFactory(AccessTokenIssuer accessTokens, RefreshTokenStore refreshTokens)
{
  public async Task<Session> CreateAsync(User user, CancellationToken ct)
  {
    var access = accessTokens.Issue(user);
    var refresh = await refreshTokens.IssueAsync(user.Id, ct);

    return new Session(
        new SessionResponse(access.Token, access.ExpiresAt, UserResponse.From(user)),
        refresh.Token,
        refresh.ExpiresAt);
  }
}
