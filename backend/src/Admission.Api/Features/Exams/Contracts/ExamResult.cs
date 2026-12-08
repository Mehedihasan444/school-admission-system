namespace Admission.Features.Exams.Contracts;

public sealed record ExamResult(decimal Total, decimal Gpa, string Grade, IReadOnlyList<SubjectResult> Subjects);
