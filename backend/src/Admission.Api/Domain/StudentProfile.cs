namespace Admission.Domain;

public sealed class StudentProfile
{
  public Guid UserId { get; set; }
  public DateOnly? DateOfBirth { get; set; }
  public string? GuardianName { get; set; }
  public string? GuardianPhone { get; set; }
  public string? Address { get; set; }
  public DateTimeOffset AdmittedAt { get; set; }
}
