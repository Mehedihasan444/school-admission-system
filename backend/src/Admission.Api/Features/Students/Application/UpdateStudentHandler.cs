using Admission.Common.Errors;
using Admission.Common.Validation;
using Admission.Features.Students.Contracts;
using Admission.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Admission.Features.Students.Application;

public sealed class UpdateStudentHandler(AdmissionDbContext db, StudentQueryService students, TimeProvider clock)
{
  private const int MaxGuardianNameLength = 200;
  private const int MaxAddressLength = 500;

  public async Task<StudentResponse> Handle(Guid id, UpdateStudentRequest request, CancellationToken ct)
  {
    var profile = await db.StudentProfiles.FirstOrDefaultAsync(p => p.UserId == id, ct)
        ?? throw AppException.StudentNotFound();
    var user = await db.Users.SingleAsync(u => u.Id == id, ct);

    user.FullName = ProfileRules.RequireName("fullName", request.FullName);
    profile.DateOfBirth = ProfileRules.OptionalPastDate("dateOfBirth", request.DateOfBirth, clock.GetToday());
    profile.GuardianName = ProfileRules.OptionalText("guardianName", request.GuardianName, MaxGuardianNameLength);
    profile.GuardianPhone = ProfileRules.OptionalPhone("guardianPhone", request.GuardianPhone);
    profile.Address = ProfileRules.OptionalText("address", request.Address, MaxAddressLength);

    await db.SaveChangesAsync(ct);
    return await students.GetAsync(id, ct);
  }
}
