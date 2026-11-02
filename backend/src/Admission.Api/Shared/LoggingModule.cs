namespace Admission.Common;

public static class LoggingModule
{
  public static ILoggingBuilder AddAppLogging(this ILoggingBuilder logging) =>
      logging
          .AddSimpleConsole(options =>
          {
            options.IncludeScopes = true;
            options.UseUtcTimestamp = true;
            options.TimestampFormat = "yyyy-MM-ddTHH:mm:ssZ ";
          })
          .AddFilter("Microsoft.AspNetCore", LogLevel.Warning)
          .AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.Warning);
}
