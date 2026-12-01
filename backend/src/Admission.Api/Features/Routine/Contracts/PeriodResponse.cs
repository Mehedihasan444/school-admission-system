namespace Admission.Features.Routine.Contracts;

public sealed record PeriodResponse
{
  public required Guid Id { get; init; }
  public required DayOfWeek Day { get; init; }
  public required TimeOnly StartsAt { get; init; }
  public required TimeOnly EndsAt { get; init; }
  public required Guid SubjectId { get; init; }
  public required string SubjectName { get; init; }
  public required Guid TeacherId { get; init; }
  public required string TeacherName { get; init; }
  public required Guid SectionId { get; init; }
  public required string SectionName { get; init; }
  public required string ClassName { get; init; }
}
