namespace Admission.Domain;

public sealed class RoutinePeriod
{
  public Guid Id { get; set; }
  public Guid SectionId { get; set; }
  public Guid SubjectId { get; set; }

  /// <summary>Always the subject's teacher. Stored here so the database can reject overlapping periods.</summary>
  public Guid TeacherUserId { get; set; }

  public DayOfWeek Day { get; set; }
  public TimeOnly StartsAt { get; set; }
  public TimeOnly EndsAt { get; set; }
}
