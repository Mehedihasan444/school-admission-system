using Admission.Domain;

namespace Admission.Infrastructure.Persistence.Demo;

/// <summary>One class with a routine, attendance, exams, fees and notices for the demo accounts.</summary>
public static class DemoSchool
{
  private const int TotalSeats = 30;
  private const int FullMarks = 100;
  private const int AttendanceDays = 10;

  private static readonly DayOfWeek[] schoolDays =
      [DayOfWeek.Sunday, DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday];

  private static readonly (TimeOnly StartsAt, TimeOnly EndsAt)[] periods =
  [
    (new(9, 0), new(9, 45)),
    (new(9, 45), new(10, 30)),
    (new(10, 45), new(11, 30)),
    (new(11, 30), new(12, 15))
  ];

  public static IEnumerable<object> Create(DemoPeople people, DateTimeOffset now, DateOnly today)
  {
    var admittedAt = now.AddDays(-60);
    var demoClass = new ClassEntity
    {
      Id = Guid.CreateVersion7(),
      Name = "Class 8 - Day Shift",
      TotalSeats = TotalSeats,
      CreatedAt = admittedAt
    };
    var section = new Section { Id = Guid.CreateVersion7(), ClassId = demoClass.Id, Name = "A" };
    Subject[] subjects =
    [
      NewSubject(demoClass, "বাংলা", people.OtherTeacher),
      NewSubject(demoClass, "গণিত", people.Teacher),
      NewSubject(demoClass, "ইংরেজি", people.OtherTeacher),
      NewSubject(demoClass, "বিজ্ঞান", people.Teacher)
    ];

    return
    [
      demoClass,
      section,
      .. subjects,
      .. Teachers(people, today),
      .. Admissions(people, demoClass, section, admittedAt),
      .. Routine(section, subjects),
      .. Attendance(people, section, now, today),
      .. Exams(people, demoClass, subjects, now, today),
      .. Fees(people, demoClass, now, today),
      .. Notices(people, now)
    ];
  }

  private static Subject NewSubject(ClassEntity demoClass, string name, User teacher) =>
      new() { Id = Guid.CreateVersion7(), ClassId = demoClass.Id, Name = name, TeacherUserId = teacher.Id };

  private static IEnumerable<object> Teachers(DemoPeople people, DateOnly today) =>
  [
    new TeacherProfile { UserId = people.Teacher.Id, Subject = "গণিত", JoinedOn = today.AddYears(-3) },
    new TeacherProfile { UserId = people.OtherTeacher.Id, Subject = "বাংলা", JoinedOn = today.AddYears(-5) }
  ];

  private static IEnumerable<object> Admissions(
      DemoPeople people, ClassEntity demoClass, Section section, DateTimeOffset admittedAt) =>
      people.Students.SelectMany(student => new object[]
      {
        new Hold
        {
          Id = Guid.CreateVersion7(),
          ClassId = demoClass.Id,
          StudentId = student.StudentId!,
          Status = HoldStatus.Confirmed,
          CreatedAt = admittedAt,
          ExpiresAt = admittedAt.AddMinutes(10),
          ConfirmedAt = admittedAt.AddMinutes(2)
        },
        new StudentProfile { UserId = student.Id, AdmittedAt = admittedAt },
        new SectionStudent { ClassId = demoClass.Id, SectionId = section.Id, StudentUserId = student.Id }
      });

  private static IEnumerable<object> Routine(Section section, Subject[] subjects) =>
      schoolDays.SelectMany((day, d) => periods.Select((period, p) =>
      {
        var subject = subjects[(d + p) % subjects.Length];
        return new RoutinePeriod
        {
          Id = Guid.CreateVersion7(),
          SectionId = section.Id,
          SubjectId = subject.Id,
          TeacherUserId = subject.TeacherUserId!.Value,
          Day = day,
          StartsAt = period.StartsAt,
          EndsAt = period.EndsAt
        };
      }));

  private static IEnumerable<object> Attendance(
      DemoPeople people, Section section, DateTimeOffset now, DateOnly today) =>
      Enumerable.Range(0, int.MaxValue)
          .Select(daysAgo => today.AddDays(-daysAgo))
          .Where(date => schoolDays.Contains(date.DayOfWeek))
          .Take(AttendanceDays)
          .SelectMany((date, d) => people.Students.Select((student, s) => new AttendanceRecord
          {
            SectionId = section.Id,
            StudentUserId = student.Id,
            Date = date,
            Status = StatusFor((s * 3) + d),
            MarkedByUserId = people.Teacher.Id,
            MarkedAt = now
          }));

  private static AttendanceStatus StatusFor(int number) => (number % 11) switch
  {
    4 => AttendanceStatus.Absent,
    7 => AttendanceStatus.Late,
    _ => AttendanceStatus.Present
  };

  private static IEnumerable<object> Exams(
      DemoPeople people, ClassEntity demoClass, Subject[] subjects, DateTimeOffset now, DateOnly today)
  {
    var halfYearly = NewExam(demoClass, "অর্ধবার্ষিক পরীক্ষা", today.AddDays(-30));
    halfYearly.PublishedAt = now.AddDays(-20);

    // No marks yet, so the teacher has a sheet to fill in.
    var classTest = NewExam(demoClass, "শ্রেণি পরীক্ষা", today.AddDays(-2));

    var marks = subjects.SelectMany((subject, i) => people.Students.Select((student, s) => new ExamMark
    {
      ExamId = halfYearly.Id,
      SubjectId = subject.Id,
      StudentUserId = student.Id,
      Score = 57 + (((s * 7) + (i * 11)) % 41),
      EnteredByUserId = subject.TeacherUserId!.Value,
      EnteredAt = now.AddDays(-25)
    }));

    return [halfYearly, classTest, .. marks];
  }

  private static Exam NewExam(ClassEntity demoClass, string name, DateOnly heldOn) =>
      new() { Id = Guid.CreateVersion7(), ClassId = demoClass.Id, Name = name, HeldOn = heldOn, FullMarks = FullMarks };

  private static IEnumerable<object> Fees(
      DemoPeople people, ClassEntity demoClass, DateTimeOffset now, DateOnly today)
  {
    var examFee = NewFee(demoClass, "পরীক্ষার ফি", 500, today.AddDays(-10));
    var tuition = NewFee(demoClass, "মাসিক বেতন", 1200, today.AddDays(10));

    return
    [
      examFee,
      tuition,
      .. people.Students.Take(8).Select(student => NewPayment(examFee, student, people.Admin, now.AddDays(-12))),
      .. people.Students.Skip(1).Take(5).Select(student => NewPayment(tuition, student, people.Admin, now.AddDays(-1)))
    ];
  }

  private static Fee NewFee(ClassEntity demoClass, string title, decimal amount, DateOnly dueOn) =>
      new() { Id = Guid.CreateVersion7(), ClassId = demoClass.Id, Title = title, Amount = amount, DueOn = dueOn };

  private static FeePayment NewPayment(Fee fee, User student, User receivedBy, DateTimeOffset paidAt) => new()
  {
    Id = Guid.CreateVersion7(),
    FeeId = fee.Id,
    StudentUserId = student.Id,
    ReceivedByUserId = receivedBy.Id,
    PaidAt = paidAt
  };

  private static IEnumerable<object> Notices(DemoPeople people, DateTimeOffset now) =>
  [
    NewNotice(people.Admin, NoticeAudience.Everyone, "বার্ষিক ক্রীড়া প্রতিযোগিতা",
        "আগামী মাসে স্কুলের মাঠে বার্ষিক ক্রীড়া প্রতিযোগিতা হবে। আগ্রহীরা শ্রেণিশিক্ষকের কাছে নাম দিন।", now.AddDays(-3)),
    NewNotice(people.Admin, NoticeAudience.Teachers, "শিক্ষক সভা",
        "বৃহস্পতিবার শেষ ক্লাসের পর শিক্ষক মিলনায়তনে সভা হবে।", now.AddDays(-2)),
    NewNotice(people.Admin, NoticeAudience.Students, "মাসিক বেতন জমা",
        "এই মাসের বেতন নির্ধারিত তারিখের মধ্যে অফিসে জমা দিন।", now.AddDays(-1))
  ];

  private static Notice NewNotice(
      User postedBy, NoticeAudience audience, string title, string body, DateTimeOffset postedAt) => new()
      {
        Id = Guid.CreateVersion7(),
        Title = title,
        Body = body,
        Audience = audience,
        PostedByUserId = postedBy.Id,
        PostedAt = postedAt
      };
}
