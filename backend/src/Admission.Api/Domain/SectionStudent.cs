namespace Admission.Domain;

public sealed class SectionStudent
{
  public Guid ClassId { get; set; }
  public Guid StudentUserId { get; set; }
  public Guid SectionId { get; set; }
}
