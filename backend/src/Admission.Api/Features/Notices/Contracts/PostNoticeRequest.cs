using Admission.Domain;

namespace Admission.Features.Notices.Contracts;

public sealed record PostNoticeRequest(string? Title, string? Body, NoticeAudience? Audience);
