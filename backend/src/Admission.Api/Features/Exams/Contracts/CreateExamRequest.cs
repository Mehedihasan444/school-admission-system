namespace Admission.Features.Exams.Contracts;

public sealed record CreateExamRequest(string? Name, DateOnly? HeldOn, int? FullMarks);
