using Admission.Domain;

namespace Admission.Features.Notices.Contracts;

public sealed record NoticeResponse(
    Guid Id,
    string Title,
    string Body,
    NoticeAudience Audience,
    string PostedBy,
    DateTimeOffset PostedAt);
