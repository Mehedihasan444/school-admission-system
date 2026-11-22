namespace Admission.Domain;

public sealed class TeacherProfile
{
  public Guid UserId { get; set; }
  public string? Phone { get; set; }
  public string? Subject { get; set; }
  public DateOnly? JoinedOn { get; set; }
}
