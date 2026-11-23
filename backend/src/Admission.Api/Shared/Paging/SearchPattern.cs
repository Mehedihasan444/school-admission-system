namespace Admission.Common.Paging;

public static class SearchPattern
{
  public const string Escape = "\\";

  /// <summary>Builds a "contains" pattern in which the user's own % and _ are plain characters.</summary>
  public static string? Contains(string? search)
  {
    if (string.IsNullOrWhiteSpace(search))
      return null;

    var text = search.Trim()
        .Replace(@"\", @"\\", StringComparison.Ordinal)
        .Replace("%", @"\%", StringComparison.Ordinal)
        .Replace("_", @"\_", StringComparison.Ordinal);
    return $"%{text}%";
  }
}
