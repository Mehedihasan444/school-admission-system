using Admission.Common.Accounts;
using Admission.Common.Errors;
using Admission.Domain;
using Admission.Features.Auth.Contracts;

namespace Admission.Features.Auth.Application;

public sealed class RegisterStudentHandler(AccountCreator accounts, SessionFactory sessions)
{
  public async Task<Session> Handle(RegisterRequest request, CancellationToken ct)
  {
    var details = AccountValidator.Validate(request.FullName, request.Email, request.Password);
    if (!StudentIdRules.IsValid(request.StudentId))
      throw AppException.InvalidStudentId();

    var user = await accounts.CreateAsync(details, UserRole.Student, request.StudentId, ct);
    return await sessions.CreateAsync(user, ct);
  }
}
