using System.Net;
using System.Net.Http.Json;
using Admission.Domain;
using Admission.Features.Sections.Contracts;
using Admission.Features.Subjects.Contracts;

namespace Admission.Tests.Infrastructure;

/// <summary>Creates classes, sections and subjects through the API as an admin.</summary>
public sealed class SchoolSetup(ApiFactory factory)
{
  public HttpClient Admin { get; } = factory.CreateClient().WithRole(UserRole.Admin);

  public async Task<string> CreateClassAsync(string name = "Class 6") =>
      (await new TestClient(Admin).CreateClassAsync(name, 10)).Id;

  public async Task<SectionResponse> CreateSectionAsync(string classId, string name = "A") =>
      await HttpAssert.ReadAsync<SectionResponse>(HttpStatusCode.Created,
          await Admin.PostAsJsonAsync($"/classes/{classId}/sections", new { name }));

  public async Task<SubjectResponse> CreateSubjectAsync(string classId, string name, string? teacherId) =>
      await HttpAssert.ReadAsync<SubjectResponse>(HttpStatusCode.Created,
          await Admin.PostAsJsonAsync($"/classes/{classId}/subjects", new { name, teacherId }));

  public Task<HttpResponseMessage> AddPeriodAsync(
      Guid sectionId, Guid subjectId, string startsAt, string endsAt, string day = "SUNDAY") =>
      Admin.PostAsJsonAsync($"/sections/{sectionId}/routine", new { subjectId, day, startsAt, endsAt });

  /// <summary>Admits a new student to the class and puts them in the section.</summary>
  public async Task<(HttpClient Client, Guid Id)> PlaceStudentAsync(
      string classId, Guid sectionId, string studentId, string fullName = "Rahim Uddin")
  {
    var (client, user) = await factory.RegisterStudentAsync(studentId, fullName);
    await client.AdmitAsync(classId);
    (await Admin.PutAsync($"/sections/{sectionId}/students/{user.Id}", null)).EnsureSuccessStatusCode();
    return (client, Guid.Parse(user.Id));
  }
}
