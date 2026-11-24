namespace Admission.Features.Students.Contracts;

public sealed record UpdateStudentRequest(
    string? FullName,
    DateOnly? DateOfBirth,
    string? GuardianName,
    string? GuardianPhone,
    string? Address);
