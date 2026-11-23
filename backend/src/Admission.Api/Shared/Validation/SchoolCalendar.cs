namespace Admission.Common.Validation;

public static class SchoolCalendar
{
  private static readonly TimeSpan dhakaOffset = TimeSpan.FromHours(6);

  public static DateOnly GetToday(this TimeProvider clock) =>
      DateOnly.FromDateTime(clock.GetUtcNow().ToOffset(dhakaOffset).DateTime);
}
