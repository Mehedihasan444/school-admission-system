namespace Admission.Features.Teachers.Contracts;

public sealed record UpdateTeacherRequest(string? FullName, string? Phone, string? Subject, DateOnly? JoinedOn);
