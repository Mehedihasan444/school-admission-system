using Admission.Features.Auth.Contracts;

namespace Admission.Features.Auth.Application;

public sealed record Session(SessionResponse Response, string RefreshToken, DateTimeOffset RefreshTokenExpiresAt);
