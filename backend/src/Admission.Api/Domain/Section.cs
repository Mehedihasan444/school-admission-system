namespace Admission.Domain;

public sealed class Section
{
  public Guid Id { get; set; }
  public Guid ClassId { get; set; }
  public string Name { get; set; } = "";
}
