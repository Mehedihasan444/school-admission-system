namespace Admission.Features.Fees.Contracts;

public sealed record MyFeeResponse(
    Guid Id,
    string Title,
    string ClassName,
    decimal Amount,
    DateOnly DueOn,
    bool IsOverdue,
    PaymentResponse? Payment);
