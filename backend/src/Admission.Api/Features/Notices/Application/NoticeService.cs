using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Common.Validation;
using Admission.Domain;
using Admission.Features.Notices.Contracts;
using Admission.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Admission.Features.Notices.Application;

public sealed class NoticeService(AdmissionDbContext db, CurrentUser currentUser, TimeProvider clock)
{
  private const int MaxTitleLength = 150;
  private const int MaxBodyLength = 4000;
  private const int ListSize = 50;

  /// <summary>The latest notices for the signed-in user. Admins see all of them.</summary>
  public async Task<IReadOnlyList<NoticeResponse>> GetLatestAsync(CancellationToken ct)
  {
    var notices = db.Notices.AsQueryable();
    if (!currentUser.IsAdmin)
    {
      var audience = currentUser.IsTeacher ? NoticeAudience.Teachers : NoticeAudience.Students;
      notices = notices.Where(n => n.Audience == NoticeAudience.Everyone || n.Audience == audience);
    }

    return await Project(notices).Take(ListSize).ToListAsync(ct);
  }

  public async Task<NoticeResponse> PostAsync(PostNoticeRequest request, CancellationToken ct)
  {
    var notice = new Notice
    {
      Id = Guid.CreateVersion7(),
      Title = ProfileRules.RequireText("title", request.Title, MaxTitleLength),
      Body = ProfileRules.RequireText("body", request.Body, MaxBodyLength),
      Audience = request.Audience ?? throw AppException.ValidationError("audience", "is required"),
      PostedByUserId = currentUser.Id,
      PostedAt = clock.GetUtcNow()
    };
    db.Notices.Add(notice);
    await db.SaveChangesAsync(ct);
    return await Project(db.Notices.Where(n => n.Id == notice.Id)).SingleAsync(ct);
  }

  public async Task DeleteAsync(Guid id, CancellationToken ct)
  {
    if (await db.Notices.Where(n => n.Id == id).ExecuteDeleteAsync(ct) == 0)
      throw AppException.NoticeNotFound();
  }

  private IQueryable<NoticeResponse> Project(IQueryable<Notice> notices) =>
      from notice in notices
      join author in db.Users on notice.PostedByUserId equals author.Id
      orderby notice.PostedAt descending, notice.Id descending
      select new NoticeResponse(
          notice.Id, notice.Title, notice.Body, notice.Audience, author.FullName, notice.PostedAt);
}
