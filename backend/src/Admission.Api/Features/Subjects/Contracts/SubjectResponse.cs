namespace Admission.Features.Subjects.Contracts;

public sealed record SubjectResponse(Guid Id, Guid ClassId, string Name, Guid? TeacherId, string? TeacherName);
