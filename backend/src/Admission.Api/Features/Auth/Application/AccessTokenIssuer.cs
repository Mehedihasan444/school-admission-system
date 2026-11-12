using Admission.Common.Auth;
using Admission.Common.Options;
using Admission.Domain;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Admission.Features.Auth.Application;

public sealed class AccessTokenIssuer(IOptions<AuthOptions> options, TimeProvider clock)
{
  public (string Token, DateTimeOffset ExpiresAt) Issue(User user)
  {
    var now = clock.GetUtcNow();
    var expiresAt = now.AddMinutes(options.Value.AccessTokenMinutes);
    var claims = new Dictionary<string, object>
    {
      [AppClaims.UserId] = user.Id.ToString(),
      [AppClaims.Role] = user.Role.ToString()
    };
    if (user.StudentId is not null)
      claims[AppClaims.StudentId] = user.StudentId;

    var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
    {
      Issuer = TokenSettings.Issuer,
      Audience = TokenSettings.Audience,
      Claims = claims,
      IssuedAt = now.UtcDateTime,
      NotBefore = now.UtcDateTime,
      Expires = expiresAt.UtcDateTime,
      SigningCredentials = new SigningCredentials(
          TokenSettings.CreateKey(options.Value.SigningKey), SecurityAlgorithms.HmacSha256)
    });

    return (token, expiresAt);
  }
}
