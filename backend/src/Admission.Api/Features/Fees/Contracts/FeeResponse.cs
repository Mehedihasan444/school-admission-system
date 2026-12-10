namespace Admission.Features.Fees.Contracts;

public sealed record FeeResponse(
    Guid Id,
    Guid ClassId,
    string Title,
    decimal Amount,
    DateOnly DueOn,
    int StudentCount,
    int PaidCount);
