namespace Admission.Domain;

public sealed class AttendanceRecord
{
  public Guid SectionId { get; set; }
  public Guid StudentUserId { get; set; }
  public DateOnly Date { get; set; }
  public AttendanceStatus Status { get; set; }
  public Guid MarkedByUserId { get; set; }
  public DateTimeOffset MarkedAt { get; set; }
}
