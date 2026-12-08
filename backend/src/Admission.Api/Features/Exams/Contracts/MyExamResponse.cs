namespace Admission.Features.Exams.Contracts;

public sealed record MyExamResponse(
    Guid ExamId,
    string Name,
    string ClassName,
    DateOnly HeldOn,
    int FullMarks,
    ExamResult Result);
