namespace Admission.Features.Exams.Contracts;

public sealed record ExamResponse(Guid Id, Guid ClassId, string Name, DateOnly HeldOn, int FullMarks, bool IsPublished);
