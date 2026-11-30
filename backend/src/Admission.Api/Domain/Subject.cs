namespace Admission.Domain;

public sealed class Subject
{
  public Guid Id { get; set; }
  public Guid ClassId { get; set; }
  public string Name { get; set; } = "";
  public Guid? TeacherUserId { get; set; }
}
