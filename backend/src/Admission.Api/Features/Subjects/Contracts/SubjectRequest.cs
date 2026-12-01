namespace Admission.Features.Subjects.Contracts;

public sealed record SubjectRequest(string? Name, Guid? TeacherId);
