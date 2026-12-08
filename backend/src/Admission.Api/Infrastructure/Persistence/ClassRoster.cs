using Admission.Domain;

namespace Admission.Infrastructure.Persistence;

public static class ClassRoster
{
  /// <summary>Accounts of the students with a confirmed admission to the class.</summary>
  public static IQueryable<User> AdmittedStudents(this AdmissionDbContext db, Guid classId) =>
      db.Users.Where(u => db.Holds.Any(h =>
          h.StudentId == u.StudentId && h.ClassId == classId && h.Status == HoldStatus.Confirmed));
}
