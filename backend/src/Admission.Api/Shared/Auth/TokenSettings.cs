using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Admission.Common.Auth;

public static class TokenSettings
{
  public const string Issuer = "school-admission";
  public const string Audience = "school-admission-web";

  public static SymmetricSecurityKey CreateKey(string signingKey) => new(Encoding.UTF8.GetBytes(signingKey));
}
