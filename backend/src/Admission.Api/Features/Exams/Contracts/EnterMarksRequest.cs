namespace Admission.Features.Exams.Contracts;

public sealed record EnterMarksRequest(IReadOnlyList<MarkEntry>? Entries);
