using Admission.Common.Errors;
using Admission.Common.Paging;
using Admission.Domain;
using Admission.Features.Students.Contracts;
using Admission.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Admission.Features.Students.Application;

public sealed class StudentQueryService(AdmissionDbContext db)
{
  public async Task<PagedResponse<StudentResponse>> GetPageAsync(
      string? search, Guid? classId, PageRequest page, CancellationToken ct)
  {
    var users = AdmittedUsers();

    if (SearchPattern.Contains(search) is { } pattern)
      users = users.Where(u =>
          EF.Functions.ILike(u.FullName, pattern, SearchPattern.Escape) ||
          EF.Functions.ILike(u.Email, pattern, SearchPattern.Escape) ||
          EF.Functions.ILike(u.StudentId!, pattern, SearchPattern.Escape));

    if (classId is not null)
      users = users.Where(u => db.Holds.Any(h =>
          h.StudentId == u.StudentId && h.ClassId == classId && h.Status == HoldStatus.Confirmed));

    var total = await users.CountAsync(ct);
    var items = await Project(users.OrderBy(u => u.FullName).ThenBy(u => u.Id).Skip(page.Offset).Take(page.Size))
        .ToListAsync(ct);

    return new PagedResponse<StudentResponse>(items, total, page.Page, page.Size);
  }

  public async Task<StudentResponse> GetAsync(Guid id, CancellationToken ct) =>
      await Project(AdmittedUsers().Where(u => u.Id == id)).FirstOrDefaultAsync(ct)
      ?? throw AppException.StudentNotFound();

  private IQueryable<User> AdmittedUsers() =>
      db.Users.AsNoTracking().Where(u => db.StudentProfiles.Any(p => p.UserId == u.Id));

  private IQueryable<StudentResponse> Project(IQueryable<User> users) =>
      from user in users
      join profile in db.StudentProfiles on user.Id equals profile.UserId
      orderby user.FullName, user.Id
      select new StudentResponse
      {
        Id = user.Id,
        StudentId = user.StudentId!,
        FullName = user.FullName,
        Email = user.Email,
        DateOfBirth = profile.DateOfBirth,
        GuardianName = profile.GuardianName,
        GuardianPhone = profile.GuardianPhone,
        Address = profile.Address,
        AdmittedAt = profile.AdmittedAt,
        Classes = (from hold in db.Holds
                   join @class in db.Classes on hold.ClassId equals @class.Id
                   where hold.StudentId == user.StudentId && hold.Status == HoldStatus.Confirmed
                   orderby hold.ConfirmedAt
                   select new EnrolledClass(
                       @class.Id,
                       @class.Name,
                       (from assigned in db.SectionStudents
                        join section in db.Sections on assigned.SectionId equals section.Id
                        where assigned.ClassId == @class.Id && assigned.StudentUserId == user.Id
                        select section.Name).FirstOrDefault())).ToList()
      };
}
