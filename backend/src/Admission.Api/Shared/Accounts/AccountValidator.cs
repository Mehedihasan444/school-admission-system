using System.Net.Mail;
using Admission.Common.Errors;

namespace Admission.Common.Accounts;

public static class AccountValidator
{
  private const int MaxNameLength = 200;
  private const int MaxEmailLength = 254;
  private const int MinPasswordLength = 8;
  private const int MaxPasswordLength = 128;

  public static AccountDetails Validate(string? fullName, string? email, string? password)
  {
    var name = fullName?.Trim() ?? "";
    if (name.Length is 0 or > MaxNameLength)
      throw AppException.ValidationError("fullName", $"must be 1 to {MaxNameLength} characters");

    var normalizedEmail = NormalizeEmail(email);
    if (!IsEmail(normalizedEmail))
      throw AppException.ValidationError("email", "must be a valid email address");

    if (password is null || password.Length is < MinPasswordLength or > MaxPasswordLength)
      throw AppException.ValidationError("password", $"must be {MinPasswordLength} to {MaxPasswordLength} characters");

    return new AccountDetails(name, normalizedEmail, password);
  }

  public static string NormalizeEmail(string? email) => email?.Trim().ToLowerInvariant() ?? "";

  private static bool IsEmail(string value) =>
      value.Length <= MaxEmailLength &&
      MailAddress.TryCreate(value, out var address) &&
      address.Address == value;
}
