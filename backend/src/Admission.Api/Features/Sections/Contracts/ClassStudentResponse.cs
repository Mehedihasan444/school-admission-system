namespace Admission.Features.Sections.Contracts;

public sealed record ClassStudentResponse(Guid Id, string FullName, string StudentId, Guid? SectionId);
