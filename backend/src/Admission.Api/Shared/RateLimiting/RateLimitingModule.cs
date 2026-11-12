using System.Globalization;
using System.Threading.RateLimiting;
using Admission.Common.Errors;
using Admission.Common.Http;
using Admission.Common.Options;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace Admission.Common.RateLimiting;

public static class RateLimitingModule
{
  public static IServiceCollection AddRequestRateLimiting(this IServiceCollection services) =>
      services.AddRateLimiter(options =>
      {
        options.AddPolicy(RateLimitPolicies.Apply, CreateApplyPartition);
        options.AddPolicy(RateLimitPolicies.Auth, CreateAuthPartition);
        options.OnRejected = WriteRejectionAsync;
      });

  private static RateLimitPartition<string> CreateApplyPartition(HttpContext context)
  {
    var settings = context.RequestServices.GetRequiredService<AdmissionOptions>();

    return RateLimitPartition.GetFixedWindowLimiter(GetClientKey(context), _ => new FixedWindowRateLimiterOptions
    {
      PermitLimit = settings.ApplyRateLimitPermits,
      Window = TimeSpan.FromSeconds(settings.ApplyRateLimitWindowSeconds)
    });
  }

  private static RateLimitPartition<string> CreateAuthPartition(HttpContext context)
  {
    var settings = context.RequestServices.GetRequiredService<IOptions<AuthOptions>>().Value;

    return RateLimitPartition.GetFixedWindowLimiter(GetIpKey(context), _ => new FixedWindowRateLimiterOptions
    {
      PermitLimit = settings.RateLimitPermits,
      Window = TimeSpan.FromSeconds(settings.RateLimitWindowSeconds)
    });
  }

  // Many guardians can share one school or cafe IP, so the student id comes first.
  private static string GetClientKey(HttpContext context)
  {
    var studentId = context.Request.Headers[StudentIdFilter.HeaderName].ToString();
    return StudentIdFilter.IsValidStudentId(studentId)
        ? $"student:{studentId}"
        : GetIpKey(context);
  }

  private static string GetIpKey(HttpContext context) => $"ip:{context.Connection.RemoteIpAddress}";

  private static async ValueTask WriteRejectionAsync(OnRejectedContext context, CancellationToken ct)
  {
    var response = context.HttpContext.Response;
    response.StatusCode = StatusCodes.Status429TooManyRequests;

    if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
      response.Headers.RetryAfter = Math.Ceiling(retryAfter.TotalSeconds).ToString(CultureInfo.InvariantCulture);

    await response.WriteAsJsonAsync(
        new ErrorResponse(new ErrorBody(ErrorCodes.RateLimited, ErrorMessages.RateLimited)), ct);
  }
}
