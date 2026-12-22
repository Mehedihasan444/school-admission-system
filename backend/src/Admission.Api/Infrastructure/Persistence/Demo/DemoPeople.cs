using Admission.Common.Accounts;
using Admission.Domain;
using Microsoft.AspNetCore.Identity;

namespace Admission.Infrastructure.Persistence.Demo;

/// <summary>The people of the demo class. The first student is the one visitors sign in as.</summary>
public sealed record DemoPeople(User Admin, User Teacher, User OtherTeacher, IReadOnlyList<User> Students)
{
  private const string OtherTeacherEmail = "demo.teacher2@school.example";

  private static readonly string[] studentNames =
  [
    "ডেমো শিক্ষার্থী", "আরিফ হোসেন", "নুসরাত জাহান", "তানভীর রহমান", "সাদিয়া আক্তার",
    "রাকিব হাসান", "মিম খাতুন", "ইমরান কবির", "ফারিয়া সুলতানা", "সাকিব আহমেদ"
  ];

  public static readonly string[] StudentIds =
      [.. studentNames.Select((_, i) => $"2013269999000{i + 1:0000}")];

  public IEnumerable<User> All => [Admin, Teacher, OtherTeacher, .. Students];

  public static DemoPeople Create(IPasswordHasher<User> hasher, DateTimeOffset now)
  {
    // Nobody knows this password, so these accounts open only through the demo sign-in.
    var passwordHash = hasher.HashPassword(new User(), Guid.NewGuid().ToString());

    User Person(string name, string email, UserRole role, string? studentId = null) => new()
    {
      Id = Guid.CreateVersion7(),
      FullName = name,
      Email = email,
      PasswordHash = passwordHash,
      Role = role,
      StudentId = studentId,
      CreatedAt = now
    };

    return new DemoPeople(
        Person("ডেমো অ্যাডমিন", DemoAccounts.Emails[UserRole.Admin], UserRole.Admin),
        Person("ডেমো শিক্ষক", DemoAccounts.Emails[UserRole.Teacher], UserRole.Teacher),
        Person("শারমিন সুলতানা", OtherTeacherEmail, UserRole.Teacher),
        [.. studentNames.Select((name, i) => Person(
            name,
            i == 0 ? DemoAccounts.Emails[UserRole.Student] : $"demo.student{i + 1}@school.example",
            UserRole.Student,
            StudentIds[i]))]);
  }
}
