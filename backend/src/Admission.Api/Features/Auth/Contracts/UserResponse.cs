using Admission.Domain;

namespace Admission.Features.Auth.Contracts;

public sealed record UserResponse(string Id, string FullName, string Email, UserRole Role, string? StudentId)
{
  public static UserResponse From(User user) =>
      new(user.Id.ToString(), user.FullName, user.Email, user.Role, user.StudentId);
}
