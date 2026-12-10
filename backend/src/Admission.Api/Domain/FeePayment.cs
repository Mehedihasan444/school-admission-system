namespace Admission.Domain;

public sealed class FeePayment
{
  public Guid Id { get; set; }
  public long ReceiptNo { get; set; }
  public Guid FeeId { get; set; }
  public Guid StudentUserId { get; set; }
  public Guid ReceivedByUserId { get; set; }
  public DateTimeOffset PaidAt { get; set; }

  /// <summary>Set when the payment was recorded by mistake. The row is kept.</summary>
  public DateTimeOffset? VoidedAt { get; set; }

  public Guid? VoidedByUserId { get; set; }
}
