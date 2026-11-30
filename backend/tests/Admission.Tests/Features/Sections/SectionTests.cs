using System.Net;
using System.Net.Http.Json;
using Admission.Domain;
using Admission.Features.Sections.Contracts;
using Admission.Features.Students.Contracts;
using Admission.Tests.Infrastructure;
using Xunit;

namespace Admission.Tests.Features.Sections;

[Collection("Postgres")]
public class SectionTests : PostgresTestBase
{
  private const string Rahim = "72000000000000001";

  private readonly SchoolSetup _school;

  public SectionTests(PostgresFixture fixture) : base(fixture) => _school = new SchoolSetup(Factory);

  [Fact]
  public async Task NamesAreUniqueWithinAClass()
  {
    var classId = await _school.CreateClassAsync();
    var otherClassId = await _school.CreateClassAsync("Class 7");
    await _school.CreateSectionAsync(classId);
    var second = await _school.CreateSectionAsync(classId, "B");
    await _school.CreateSectionAsync(otherClassId);

    await HttpAssert.ErrorAsync(HttpStatusCode.Conflict, "SECTION_NAME_TAKEN",
        await _school.Admin.PostAsJsonAsync($"/classes/{classId}/sections", new { name = " A " }));
    await HttpAssert.ErrorAsync(HttpStatusCode.Conflict, "SECTION_NAME_TAKEN",
        await _school.Admin.PutAsJsonAsync($"/sections/{second.Id}", new { name = "A" }));
  }

  [Fact]
  public async Task MovingAStudentKeepsThemInOneSection()
  {
    var classId = await _school.CreateClassAsync();
    var a = await _school.CreateSectionAsync(classId);
    var b = await _school.CreateSectionAsync(classId, "B");
    var (client, user) = await AdmitAsync(classId);

    Assert.Equal(HttpStatusCode.NoContent, (await AssignAsync(a.Id, user)).StatusCode);
    Assert.Equal(HttpStatusCode.NoContent, (await AssignAsync(b.Id, user)).StatusCode);

    var student = Assert.Single(await GetStudentsAsync(classId));
    Assert.Equal(b.Id, student.SectionId);
    var sections = await _school.Admin.GetFromJsonAsync<List<SectionResponse>>($"/classes/{classId}/sections");
    Assert.Equal([0, 1], sections!.Select(s => s.StudentCount));
    var profile = await client.GetFromJsonAsync<StudentResponse>("/me/student");
    Assert.Equal("B", Assert.Single(profile!.Classes).Section);
  }

  [Fact]
  public async Task OnlyAdmittedStudentsCanBeAssigned()
  {
    var section = await _school.CreateSectionAsync(await _school.CreateClassAsync());
    var (_, user) = await AdmitAsync(await _school.CreateClassAsync("Class 7"));

    await HttpAssert.ErrorAsync(HttpStatusCode.Conflict, "STUDENT_NOT_IN_CLASS", await AssignAsync(section.Id, user));
  }

  [Fact]
  public async Task SectionWithStudentsCannotBeDeleted()
  {
    var classId = await _school.CreateClassAsync();
    var section = await _school.CreateSectionAsync(classId);
    var (_, user) = await AdmitAsync(classId);
    await AssignAsync(section.Id, user);

    await HttpAssert.ErrorAsync(HttpStatusCode.Conflict, "SECTION_IN_USE",
        await _school.Admin.DeleteAsync($"/sections/{section.Id}"));

    await _school.Admin.DeleteAsync($"/sections/{section.Id}/students/{user}");
    Assert.Null(Assert.Single(await GetStudentsAsync(classId)).SectionId);
    Assert.Equal(HttpStatusCode.NoContent, (await _school.Admin.DeleteAsync($"/sections/{section.Id}")).StatusCode);
    await HttpAssert.ErrorAsync(HttpStatusCode.NotFound, "SECTION_NOT_FOUND",
        await _school.Admin.DeleteAsync($"/sections/{section.Id}"));
  }

  [Fact]
  public async Task UnknownClassIsNotFound()
  {
    var path = $"/classes/{Guid.NewGuid()}/sections";

    await HttpAssert.ErrorAsync(HttpStatusCode.NotFound, "CLASS_NOT_FOUND", await _school.Admin.GetAsync(path));
    await HttpAssert.ErrorAsync(HttpStatusCode.NotFound, "CLASS_NOT_FOUND",
        await _school.Admin.PostAsJsonAsync(path, new { name = "A" }));
  }

  [Fact]
  public async Task TeachersReadAndStudentsAreRefused()
  {
    var path = $"/classes/{await _school.CreateClassAsync()}/sections";
    var teacher = Factory.CreateClient().WithRole(UserRole.Teacher);

    Assert.Equal(HttpStatusCode.OK, (await teacher.GetAsync(path)).StatusCode);
    Assert.Equal(HttpStatusCode.Forbidden, (await teacher.PostAsJsonAsync(path, new { name = "A" })).StatusCode);
    var student = Factory.CreateClient().WithStudentId(Rahim);
    Assert.Equal(HttpStatusCode.Forbidden, (await student.GetAsync(path)).StatusCode);
  }

  private async Task<(HttpClient Client, string UserId)> AdmitAsync(string classId)
  {
    var (client, user) = await Factory.RegisterStudentAsync(Rahim);
    await client.AdmitAsync(classId);
    return (client, user.Id);
  }

  private Task<HttpResponseMessage> AssignAsync(Guid sectionId, string userId) =>
      _school.Admin.PutAsync($"/sections/{sectionId}/students/{userId}", null);

  private async Task<List<ClassStudentResponse>> GetStudentsAsync(string classId) =>
      await _school.Admin.GetFromJsonAsync<List<ClassStudentResponse>>($"/classes/{classId}/students") ?? [];
}
