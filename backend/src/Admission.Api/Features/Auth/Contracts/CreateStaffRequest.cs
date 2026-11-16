namespace Admission.Features.Auth.Contracts;

public sealed record CreateStaffRequest(string? FullName, string? Email, string? Password, string? Role);
