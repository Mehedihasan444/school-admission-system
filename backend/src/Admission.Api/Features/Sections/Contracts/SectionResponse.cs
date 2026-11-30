namespace Admission.Features.Sections.Contracts;

public sealed record SectionResponse(Guid Id, Guid ClassId, string Name, int StudentCount);
