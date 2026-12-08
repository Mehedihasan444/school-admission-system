namespace Admission.Features.Subjects.Contracts;

public sealed record MySubjectResponse(Guid Id, string Name, Guid ClassId, string ClassName);
