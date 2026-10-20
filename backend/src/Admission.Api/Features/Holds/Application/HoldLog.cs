namespace Admission.Features.Holds.Application;

internal static partial class HoldLog
{
  [LoggerMessage(100, LogLevel.Information, "Hold {HoldId} created for class {ClassId}, expires at {ExpiresAt:O}")]
  public static partial void HoldCreated(this ILogger logger, Guid holdId, Guid classId, DateTimeOffset expiresAt);

  [LoggerMessage(101, LogLevel.Information, "Hold {HoldId} confirmed")]
  public static partial void HoldConfirmed(this ILogger logger, Guid holdId);

  [LoggerMessage(102, LogLevel.Information, "Hold {HoldId} cancelled")]
  public static partial void HoldCancelled(this ILogger logger, Guid holdId);

  [LoggerMessage(103, LogLevel.Information, "Apply rejected, class {ClassId} is full")]
  public static partial void ClassFull(this ILogger logger, Guid classId);
}
