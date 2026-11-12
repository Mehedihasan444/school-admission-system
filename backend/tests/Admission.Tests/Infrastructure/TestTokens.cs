using Admission.Common.Auth;
using Admission.Domain;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Admission.Tests.Infrastructure;

/// <summary>Signs long-lived tokens, so tests that move the clock stay signed in.</summary>
public static class TestTokens
{
  public const string SigningKey = "test-signing-key-that-is-long-enough-123";

  public static string ForStudent(string studentId) => Create(UserRole.Student, studentId);

  public static string ForRole(UserRole role) => Create(role, null);

  private static string Create(UserRole role, string? studentId)
  {
    var claims = new Dictionary<string, object>
    {
      [AppClaims.UserId] = Guid.NewGuid().ToString(),
      [AppClaims.Role] = role.ToString()
    };
    if (studentId is not null)
      claims[AppClaims.StudentId] = studentId;

    return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
    {
      Issuer = TokenSettings.Issuer,
      Audience = TokenSettings.Audience,
      Claims = claims,
      Expires = DateTime.UtcNow.AddYears(1),
      SigningCredentials = new SigningCredentials(TokenSettings.CreateKey(SigningKey), SecurityAlgorithms.HmacSha256)
    });
  }
}
