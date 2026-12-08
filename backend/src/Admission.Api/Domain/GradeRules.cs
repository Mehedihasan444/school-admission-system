namespace Admission.Domain;

/// <summary>The five-point grading scale used by schools in Bangladesh.</summary>
public static class GradeRules
{
  private static readonly (decimal MinPercent, Grade Grade)[] _scale =
  [
      (80, new Grade("A+", 5.0m)),
      (70, new Grade("A", 4.0m)),
      (60, new Grade("A-", 3.5m)),
      (50, new Grade("B", 3.0m)),
      (40, new Grade("C", 2.0m)),
      (33, new Grade("D", 1.0m)),
      (0, new Grade("F", 0.0m))
  ];

  public static Grade ForScore(decimal score, int fullMarks) =>
      _scale.First(step => score * 100 >= step.MinPercent * fullMarks).Grade;

  /// <summary>The average point of all subjects. Failing one subject fails the exam.</summary>
  public static Grade Overall(IReadOnlyCollection<Grade> subjects)
  {
    if (subjects.Count == 0 || subjects.Any(g => g.Point == 0))
      return new Grade("F", 0);

    var average = subjects.Average(g => g.Point);
    var letter = _scale.First(step => average >= step.Grade.Point).Grade.Letter;
    return new Grade(letter, Math.Round(average, 2, MidpointRounding.AwayFromZero));
  }
}
