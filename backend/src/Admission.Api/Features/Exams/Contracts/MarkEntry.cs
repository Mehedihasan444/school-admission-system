namespace Admission.Features.Exams.Contracts;

public sealed record MarkEntry(Guid? StudentId, decimal? Score);
