using System.Net;
using System.Net.Http.Json;
using Admission.Features.Subjects.Contracts;
using Admission.Tests.Infrastructure;
using Xunit;

namespace Admission.Tests.Features.Subjects;

[Collection("Postgres")]
public class SubjectTests : PostgresTestBase
{
  private readonly SchoolSetup _school;

  public SubjectTests(PostgresFixture fixture) : base(fixture) => _school = new SchoolSetup(Factory);

  [Fact]
  public async Task SubjectShowsItsTeacher()
  {
    var (_, karim) = await Factory.CreateTeacherAsync("karim@school.test");
    var classId = await _school.CreateClassAsync();

    await _school.CreateSubjectAsync(classId, "Math", karim.Id);

    var subjects = await _school.Admin.GetFromJsonAsync<List<SubjectResponse>>($"/classes/{classId}/subjects");
    Assert.Equal("Karim Ahmed", Assert.Single(subjects!).TeacherName);
  }

  [Fact]
  public async Task DuplicateNameAndUnknownTeacherAreRejected()
  {
    var classId = await _school.CreateClassAsync();
    await _school.CreateSubjectAsync(classId, "Math", null);

    await HttpAssert.ErrorAsync(HttpStatusCode.Conflict, "SUBJECT_NAME_TAKEN",
        await _school.Admin.PostAsJsonAsync($"/classes/{classId}/subjects", new { name = "Math" }));
    await HttpAssert.ErrorAsync(HttpStatusCode.NotFound, "TEACHER_NOT_FOUND",
        await _school.Admin.PostAsJsonAsync($"/classes/{classId}/subjects",
            new { name = "Bangla", teacherId = Guid.NewGuid() }));
  }
}
