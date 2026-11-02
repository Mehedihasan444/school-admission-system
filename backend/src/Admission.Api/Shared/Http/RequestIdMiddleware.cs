namespace Admission.Common.Http;

public sealed class RequestIdMiddleware(RequestDelegate next, ILogger<RequestIdMiddleware> logger)
{
  public const string HeaderName = "X-Request-Id";
  private const int MaxLength = 64;

  private static readonly Func<ILogger, string, IDisposable?> beginRequestScope =
      LoggerMessage.DefineScope<string>("Request {RequestId}");

  public async Task InvokeAsync(HttpContext context)
  {
    var incoming = context.Request.Headers[HeaderName].ToString();
    if (IsSafe(incoming))
      context.TraceIdentifier = incoming;

    var requestId = context.TraceIdentifier;
    context.Response.OnStarting(() =>
    {
      context.Response.Headers[HeaderName] = requestId;
      return Task.CompletedTask;
    });

    using (beginRequestScope(logger, requestId))
    {
      await next(context);
    }
  }

  // The value ends up in logs, so arbitrary client input is not accepted.
  private static bool IsSafe(string value) =>
      value.Length is > 0 and <= MaxLength &&
      value.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_');
}
