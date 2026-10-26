using System.ComponentModel.DataAnnotations;

namespace Admission.Common.Options;

public sealed class AdmissionOptions
{
  public const string SectionName = "Admission";

  [Range(1, int.MaxValue)]
  public int HoldDurationSeconds { get; set; } = 600;

  [Range(1, int.MaxValue)]
  public int ExpirySweepSeconds { get; set; } = 5;

  public bool ExpiryWorkerEnabled { get; set; } = true;

  [Range(1, int.MaxValue)]
  public int ApplyRateLimitPermits { get; set; } = 10;

  [Range(1, int.MaxValue)]
  public int ApplyRateLimitWindowSeconds { get; set; } = 10;

  public bool SeedDemoData { get; set; }

  public string[] CorsAllowedOrigins { get; set; } = ["http://localhost:3000"];
}
