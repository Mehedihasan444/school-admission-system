using System.Net;
using System.Net.Http.Json;
using Admission.Domain;
using Admission.Features.Sections.Contracts;

namespace Admission.Tests.Infrastructure;

/// <summary>Creates classes and sections through the API as an admin.</summary>
public sealed class SchoolSetup(ApiFactory factory)
{
  public HttpClient Admin { get; } = factory.CreateClient().WithRole(UserRole.Admin);

  public async Task<string> CreateClassAsync(string name = "Class 6") =>
      (await new TestClient(Admin).CreateClassAsync(name, 10)).Id;

  public async Task<SectionResponse> CreateSectionAsync(string classId, string name = "A") =>
      await HttpAssert.ReadAsync<SectionResponse>(HttpStatusCode.Created,
          await Admin.PostAsJsonAsync($"/classes/{classId}/sections", new { name }));
}
