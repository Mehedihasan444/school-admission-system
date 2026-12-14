namespace Admission.Domain;

public sealed class Notice
{
  public Guid Id { get; set; }
  public string Title { get; set; } = "";
  public string Body { get; set; } = "";
  public NoticeAudience Audience { get; set; }
  public Guid PostedByUserId { get; set; }
  public DateTimeOffset PostedAt { get; set; }
}
