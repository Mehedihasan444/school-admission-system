namespace Admission.Domain;

public static class StudentIdRules
{
  private const int Length = 17;

  public static bool IsValid(string? value) =>
      value is { Length: Length } && value.All(char.IsAsciiDigit);
}
