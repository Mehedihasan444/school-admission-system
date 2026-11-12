using Admission.Common.Http;
using Microsoft.AspNetCore.Builder;

namespace Admission.Common;

public static class SharedMiddleware
{
  public static IApplicationBuilder UseSharedMiddleware(this IApplicationBuilder app)
  {
    app.UseMiddleware<RequestIdMiddleware>();
    app.UseExceptionHandler();
    app.UseCors("cors");
    app.UseAuthentication();
    app.UseAuthorization();
    app.UseRateLimiter();
    return app;
  }
}
