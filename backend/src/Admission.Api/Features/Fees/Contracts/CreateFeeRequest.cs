namespace Admission.Features.Fees.Contracts;

public sealed record CreateFeeRequest(string? Title, decimal? Amount, DateOnly? DueOn);
