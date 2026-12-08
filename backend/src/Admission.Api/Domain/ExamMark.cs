namespace Admission.Domain;

public sealed class ExamMark
{
  public Guid ExamId { get; set; }
  public Guid SubjectId { get; set; }
  public Guid StudentUserId { get; set; }
  public decimal Score { get; set; }
  public Guid EnteredByUserId { get; set; }
  public DateTimeOffset EnteredAt { get; set; }
}
