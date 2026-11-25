using Admission.Common.Errors;
using Admission.Common.Paging;
using Admission.Domain;
using Admission.Features.Teachers.Contracts;
using Admission.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Admission.Features.Teachers.Application;

public sealed class TeacherQueryService(AdmissionDbContext db)
{
  public async Task<PagedResponse<TeacherResponse>> GetPageAsync(
      string? search, PageRequest page, CancellationToken ct)
  {
    var users = Teachers();

    if (SearchPattern.Contains(search) is { } pattern)
      users = users.Where(u =>
          EF.Functions.ILike(u.FullName, pattern, SearchPattern.Escape) ||
          EF.Functions.ILike(u.Email, pattern, SearchPattern.Escape));

    var total = await users.CountAsync(ct);
    var items = await Project(users.OrderBy(u => u.FullName).ThenBy(u => u.Id).Skip(page.Offset).Take(page.Size))
        .ToListAsync(ct);

    return new PagedResponse<TeacherResponse>(items, total, page.Page, page.Size);
  }

  public async Task<TeacherResponse> GetAsync(Guid id, CancellationToken ct) =>
      await Project(Teachers().Where(u => u.Id == id)).FirstOrDefaultAsync(ct)
      ?? throw AppException.TeacherNotFound();

  private IQueryable<User> Teachers() =>
      db.Users.AsNoTracking().Where(u => db.TeacherProfiles.Any(p => p.UserId == u.Id));

  private IQueryable<TeacherResponse> Project(IQueryable<User> users) =>
      from user in users
      join profile in db.TeacherProfiles on user.Id equals profile.UserId
      orderby user.FullName, user.Id
      select new TeacherResponse
      {
        Id = user.Id,
        FullName = user.FullName,
        Email = user.Email,
        Phone = profile.Phone,
        Subject = profile.Subject,
        JoinedOn = profile.JoinedOn
      };
}
