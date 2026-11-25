using Admission.Common.Errors;
using Admission.Common.Validation;
using Admission.Features.Teachers.Contracts;
using Admission.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Admission.Features.Teachers.Application;

public sealed class UpdateTeacherHandler(AdmissionDbContext db, TeacherQueryService teachers, TimeProvider clock)
{
  private const int MaxSubjectLength = 100;

  public async Task<TeacherResponse> Handle(Guid id, UpdateTeacherRequest request, CancellationToken ct)
  {
    var profile = await db.TeacherProfiles.FirstOrDefaultAsync(p => p.UserId == id, ct)
        ?? throw AppException.TeacherNotFound();
    var user = await db.Users.SingleAsync(u => u.Id == id, ct);

    user.FullName = ProfileRules.RequireName("fullName", request.FullName);
    profile.Phone = ProfileRules.OptionalPhone("phone", request.Phone);
    profile.Subject = ProfileRules.OptionalText("subject", request.Subject, MaxSubjectLength);
    profile.JoinedOn = ProfileRules.OptionalPastDate("joinedOn", request.JoinedOn, clock.GetToday());

    await db.SaveChangesAsync(ct);
    return await teachers.GetAsync(id, ct);
  }
}
