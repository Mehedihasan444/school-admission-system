using Admission.Common.Accounts;
using Admission.Common.Errors;
using Admission.Domain;
using Admission.Features.Auth.Contracts;

namespace Admission.Features.Auth.Application;

public sealed class CreateStaffHandler(AccountCreator accounts)
{
  public async Task<UserResponse> Handle(CreateStaffRequest request, CancellationToken ct)
  {
    var details = AccountValidator.Validate(request.FullName, request.Email, request.Password);
    var user = await accounts.CreateAsync(details, ParseStaffRole(request.Role), studentId: null, ct);
    return UserResponse.From(user);
  }

  private static UserRole ParseStaffRole(string? role) => role switch
  {
    "ADMIN" => UserRole.Admin,
    "TEACHER" => UserRole.Teacher,
    _ => throw AppException.ValidationError("role", "must be ADMIN or TEACHER")
  };
}
