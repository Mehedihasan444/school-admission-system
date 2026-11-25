namespace Admission.Features.Teachers.Contracts;

public sealed record TeacherResponse
{
  public required Guid Id { get; init; }
  public required string FullName { get; init; }
  public required string Email { get; init; }
  public required string? Phone { get; init; }
  public required string? Subject { get; init; }
  public required DateOnly? JoinedOn { get; init; }
}
