using Admission.Domain;
using Xunit;

namespace Admission.Tests.Features.Exams;

public class GradeRulesTests
{
  [Theory]
  [InlineData(100, 100, "A+")]
  [InlineData(80, 100, "A+")]
  [InlineData(79.99, 100, "A")]
  [InlineData(33, 100, "D")]
  [InlineData(32.99, 100, "F")]
  [InlineData(0, 100, "F")]
  [InlineData(40, 50, "A+")]
  [InlineData(16.5, 50, "D")]
  public void ScoreIsGradedByPercent(decimal score, int fullMarks, string letter) =>
      Assert.Equal(letter, GradeRules.ForScore(score, fullMarks).Letter);

  [Fact]
  public void OverallIsTheAveragePoint()
  {
    var overall = GradeRules.Overall([new Grade("A+", 5), new Grade("A", 4), new Grade("A", 4)]);

    Assert.Equal(new Grade("A", 4.33m), overall);
  }

  [Fact]
  public void RoundingDoesNotRaiseTheLetter()
  {
    // 299 subjects with A+ and one with A average 4.9967, shown as 5.00.
    var subjects = Enumerable.Repeat(new Grade("A+", 5), 299).Append(new Grade("A", 4)).ToList();

    Assert.Equal(new Grade("A", 5.00m), GradeRules.Overall(subjects));
  }

  [Fact]
  public void FailingOneSubjectFailsTheExam() =>
      Assert.Equal(new Grade("F", 0), GradeRules.Overall([new Grade("A+", 5), new Grade("F", 0)]));
}
