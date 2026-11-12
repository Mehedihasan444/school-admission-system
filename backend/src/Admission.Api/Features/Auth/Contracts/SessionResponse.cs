namespace Admission.Features.Auth.Contracts;

public sealed record SessionResponse(string AccessToken, DateTimeOffset ExpiresAt, UserResponse User);
