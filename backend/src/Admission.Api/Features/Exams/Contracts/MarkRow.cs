namespace Admission.Features.Exams.Contracts;

public sealed record MarkRow(Guid StudentId, string FullName, string? Section, decimal? Score);
