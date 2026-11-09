namespace Admission.Domain;

public sealed class User
{
  public Guid Id { get; set; }
  public string FullName { get; set; } = "";
  public string Email { get; set; } = "";
  public string PasswordHash { get; set; } = "";
  public UserRole Role { get; set; }
  public string? StudentId { get; set; }
  public DateTimeOffset CreatedAt { get; set; }
}
