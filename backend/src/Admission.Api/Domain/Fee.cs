namespace Admission.Domain;

/// <summary>A charge for every student admitted to the class.</summary>
public sealed class Fee
{
  public Guid Id { get; set; }
  public Guid ClassId { get; set; }
  public string Title { get; set; } = "";
  public decimal Amount { get; set; }
  public DateOnly DueOn { get; set; }
}
