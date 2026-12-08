namespace Admission.Domain;

public sealed class Exam
{
  public Guid Id { get; set; }
  public Guid ClassId { get; set; }
  public string Name { get; set; } = "";
  public DateOnly HeldOn { get; set; }

  /// <summary>Full marks of every subject in this exam.</summary>
  public int FullMarks { get; set; }

  public DateTimeOffset? PublishedAt { get; set; }
}
