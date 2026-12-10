namespace Admission.Features.Fees.Contracts;

public sealed record PaymentResponse(long ReceiptNo, DateTimeOffset PaidAt);
