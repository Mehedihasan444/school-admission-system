using System.Security.Claims;
using Admission.Domain;

namespace Admission.Common.Auth;

public sealed class CurrentUser(IHttpContextAccessor accessor)
{
  public Guid Id => Guid.Parse(GetClaim(AppClaims.UserId));

  public bool IsAdmin => GetClaim(AppClaims.Role) == nameof(UserRole.Admin);

  public bool IsTeacher => GetClaim(AppClaims.Role) == nameof(UserRole.Teacher);

  public string StudentId => GetClaim(AppClaims.StudentId);

  private string GetClaim(string type) =>
      accessor.HttpContext?.User.FindFirstValue(type)
      ?? throw new InvalidOperationException($"The current user has no '{type}' claim.");
}
