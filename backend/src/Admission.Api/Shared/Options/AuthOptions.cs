using System.ComponentModel.DataAnnotations;

namespace Admission.Common.Options;

public sealed class AuthOptions
{
  public const string SectionName = "Auth";

  [Required, MinLength(32)]
  public string SigningKey { get; set; } = "";

  [Range(1, 1440)]
  public int AccessTokenMinutes { get; set; } = 15;

  [Range(1, 365)]
  public int RefreshTokenDays { get; set; } = 7;

  [Range(1, int.MaxValue)]
  public int RateLimitPermits { get; set; } = 20;

  [Range(1, int.MaxValue)]
  public int RateLimitWindowSeconds { get; set; } = 60;

  public string? AdminEmail { get; set; }

  public string? AdminPassword { get; set; }

  /// <summary>Lets anyone sign in to a demo admin, teacher or student.</summary>
  public bool DemoAccounts { get; set; }
}
