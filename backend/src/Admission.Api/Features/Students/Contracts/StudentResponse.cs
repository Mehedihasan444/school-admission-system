namespace Admission.Features.Students.Contracts;

public sealed record StudentResponse
{
  public required Guid Id { get; init; }
  public required string StudentId { get; init; }
  public required string FullName { get; init; }
  public required string Email { get; init; }
  public required DateOnly? DateOfBirth { get; init; }
  public required string? GuardianName { get; init; }
  public required string? GuardianPhone { get; init; }
  public required string? Address { get; init; }
  public required DateTimeOffset AdmittedAt { get; init; }
  public required IReadOnlyList<EnrolledClass> Classes { get; init; }
}
