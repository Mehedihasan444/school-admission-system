namespace Admission.Features.Exams.Contracts;

public sealed record StudentResultRow(Guid StudentId, string FullName, string? Section, ExamResult Result);
