namespace Admission.Features.Fees.Contracts;

public sealed record FeeStudentRow(Guid StudentId, string FullName, string StudentNumber, PaymentResponse? Payment);
