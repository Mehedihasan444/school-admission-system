using System.Text.RegularExpressions;
using Admission.Common.Errors;

namespace Admission.Common.Validation;

public static partial class ProfileRules
{
  private const int MaxNameLength = 200;

  public static string RequireName(string field, string? value) => RequireText(field, value, MaxNameLength);

  public static string RequireText(string field, string? value, int maxLength)
  {
    var text = value?.Trim() ?? "";
    if (text.Length == 0 || text.Length > maxLength)
      throw AppException.ValidationError(field, $"must be 1 to {maxLength} characters");
    return text;
  }

  public static string? OptionalText(string field, string? value, int maxLength)
  {
    var text = value?.Trim();
    if (string.IsNullOrEmpty(text))
      return null;
    if (text.Length > maxLength)
      throw AppException.ValidationError(field, $"must be at most {maxLength} characters");
    return text;
  }

  public static string? OptionalPhone(string field, string? value)
  {
    var phone = value?.Trim();
    if (string.IsNullOrEmpty(phone))
      return null;
    if (!MobileNumber().IsMatch(phone))
      throw AppException.ValidationError(field, "must be an 11-digit mobile number such as 01712345678");
    return phone;
  }

  public static DateOnly? OptionalPastDate(string field, DateOnly? value, DateOnly today)
  {
    if (value is { } date && (date.Year < 1900 || date > today))
      throw AppException.ValidationError(field, "must be a date between 1900 and today");
    return value;
  }

  [GeneratedRegex(@"\A01[3-9][0-9]{8}\z")]
  private static partial Regex MobileNumber();
}
