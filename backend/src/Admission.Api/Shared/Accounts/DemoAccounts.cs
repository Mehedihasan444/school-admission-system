using Admission.Domain;

namespace Admission.Common.Accounts;

/// <summary>Accounts that visitors can open from the sign-in page without a password.</summary>
public static class DemoAccounts
{
  public static readonly IReadOnlyDictionary<UserRole, string> Emails = new Dictionary<UserRole, string>
  {
    [UserRole.Admin] = "demo.admin@school.example",
    [UserRole.Teacher] = "demo.teacher@school.example",
    [UserRole.Student] = "demo.student@school.example"
  };
}
