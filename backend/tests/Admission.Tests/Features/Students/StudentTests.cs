using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Admission.Common.Paging;
using Admission.Domain;
using Admission.Features.Students.Contracts;
using Admission.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Admission.Tests.Features.Students;

[Collection("Postgres")]
public class StudentTests(PostgresFixture fixture) : PostgresTestBase(fixture)
{
  private const string Rahim = "71000000000000001";
  private const string Salma = "71000000000000002";

  private HttpClient Admin => Factory.CreateClient().WithRole(UserRole.Admin);

  [Fact]
  public async Task ProfileAppearsWhenTheAdmissionIsConfirmed()
  {
    var classId = await CreateClassAsync("Class 6");
    var (client, _) = await Factory.RegisterStudentAsync(Rahim);

    await new TestClient(client).ApplyAsync(classId);
    await AssertErrorAsync(await client.GetAsync("/me/student"), HttpStatusCode.NotFound, "STUDENT_NOT_FOUND");
    Assert.Empty((await ListAsync("/students")).Items);

    var hold = (await new TestClient(client).MyHoldsAsync()).Single();
    await new TestClient(client).ConfirmRawAsync(hold.HoldId);

    var profile = await client.GetFromJsonAsync<StudentResponse>("/me/student");
    Assert.Equal(Rahim, profile!.StudentId);
    Assert.Equal("Class 6", Assert.Single(profile.Classes).Name);
  }

  [Fact]
  public async Task ParallelConfirmationsCreateOneProfile()
  {
    var (client, user) = await Factory.RegisterStudentAsync(Rahim);
    var api = new TestClient(client);
    var first = await api.ApplyAsync(await CreateClassAsync("Class 6"));
    var second = await api.ApplyAsync(await CreateClassAsync("Class 7"));

    var results = await Task.WhenAll(
        new[] { first, first, second, second }.Select(h => api.ConfirmRawAsync(h.HoldId)));

    Assert.All(results, r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));
    await using var db = Fixture.CreateDbContext();
    Assert.Equal(1, await db.StudentProfiles.CountAsync(p => p.UserId == Guid.Parse(user.Id)));
    Assert.Equal(2, (await ListAsync("/students")).Items.Single().Classes.Count);
  }

  [Theory]
  [InlineData("search=rahim", 1)]
  [InlineData("search=71000000000000002", 1)]
  [InlineData("search=example.com", 2)]
  [InlineData("search=%25", 0)]
  [InlineData("search=_", 0)]
  public async Task SearchMatchesNameEmailAndStudentId(string query, int expected)
  {
    await AdmitTwoStudentsAsync();

    Assert.Equal(expected, (await ListAsync($"/students?{query}")).Total);
  }

  [Fact]
  public async Task ListFiltersByClassAndPages()
  {
    var (rahimsClass, _) = await AdmitTwoStudentsAsync();

    Assert.Equal(Rahim, Assert.Single((await ListAsync($"/students?classId={rahimsClass}")).Items).StudentId);

    var secondPage = await ListAsync("/students?page=2&pageSize=1");
    Assert.Equal(2, secondPage.Total);
    Assert.Equal(Salma, Assert.Single(secondPage.Items).StudentId);
  }

  [Theory]
  [InlineData("page=0")]
  [InlineData("pageSize=101")]
  [InlineData("page=abc")]
  [InlineData("classId=abc")]
  public async Task InvalidQueryIsRejected(string query)
  {
    await AssertErrorAsync(await Admin.GetAsync($"/students?{query}"), HttpStatusCode.BadRequest, "VALIDATION_ERROR");
  }

  [Fact]
  public async Task AdminUpdatesTheProfile()
  {
    var user = await AdmitAsync();

    var response = await Admin.PutAsJsonAsync($"/students/{user}", new
    {
      fullName = " Rahim Khan ",
      dateOfBirth = "2015-03-26",
      guardianName = "Abdul Khan",
      guardianPhone = "01712345678",
      address = "  "
    });

    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    var updated = await Admin.GetFromJsonAsync<StudentResponse>($"/students/{user}");
    Assert.Equal("Rahim Khan", updated!.FullName);
    Assert.Equal(new DateOnly(2015, 3, 26), updated.DateOfBirth);
    Assert.Equal("01712345678", updated.GuardianPhone);
    Assert.Null(updated.Address);
  }

  [Theory]
  [InlineData("""{"fullName": ""}""")]
  [InlineData("""{"fullName": "Rahim", "guardianPhone": "12345"}""")]
  [InlineData("""{"fullName": "Rahim", "dateOfBirth": "2999-01-01"}""")]
  [InlineData("""{"fullName": "Rahim", "dateOfBirth": "not a date"}""")]
  public async Task InvalidUpdateIsRejected(string json)
  {
    var user = await AdmitAsync();

    var response = await Admin.PutAsync($"/students/{user}",
        new StringContent(json, System.Text.Encoding.UTF8, "application/json"));

    await AssertErrorAsync(response, HttpStatusCode.BadRequest, "VALIDATION_ERROR");
  }

  [Fact]
  public async Task UnknownStudentIsNotFound()
  {
    var path = $"/students/{Guid.NewGuid()}";

    await AssertErrorAsync(await Admin.GetAsync(path), HttpStatusCode.NotFound, "STUDENT_NOT_FOUND");
    await AssertErrorAsync(await Admin.PutAsJsonAsync(path, new { fullName = "Rahim" }),
        HttpStatusCode.NotFound, "STUDENT_NOT_FOUND");
  }

  [Fact]
  public async Task TeachersCanReadButNotChangeStudents()
  {
    var user = await AdmitAsync();
    var teacher = Factory.CreateClient().WithRole(UserRole.Teacher);

    Assert.Equal(HttpStatusCode.OK, (await teacher.GetAsync($"/students/{user}")).StatusCode);
    var update = await teacher.PutAsJsonAsync($"/students/{user}", new { fullName = "X" });
    Assert.Equal(HttpStatusCode.Forbidden, update.StatusCode);
  }

  [Fact]
  public async Task StudentsCannotReadOtherStudents()
  {
    var user = await AdmitAsync();
    var (other, _) = await Factory.RegisterStudentAsync(Salma);

    Assert.Equal(HttpStatusCode.Forbidden, (await other.GetAsync("/students")).StatusCode);
    Assert.Equal(HttpStatusCode.Forbidden, (await other.GetAsync($"/students/{user}")).StatusCode);
  }

  private async Task<Guid> AdmitAsync()
  {
    var (client, user) = await Factory.RegisterStudentAsync(Rahim);
    await client.AdmitAsync(await CreateClassAsync("Class 6"));
    return Guid.Parse(user.Id);
  }

  private async Task<(string RahimsClass, string SalmasClass)> AdmitTwoStudentsAsync()
  {
    var rahimsClass = await CreateClassAsync("Class 6");
    var salmasClass = await CreateClassAsync("Class 7");
    await (await Factory.RegisterStudentAsync(Rahim)).Client.AdmitAsync(rahimsClass);
    await (await Factory.RegisterStudentAsync(Salma, "Salma Begum")).Client.AdmitAsync(salmasClass);
    return (rahimsClass, salmasClass);
  }

  private async Task<string> CreateClassAsync(string name) =>
      (await new TestClient(Factory.CreateClient()).CreateClassAsync(name, 10)).Id;

  private async Task<PagedResponse<StudentResponse>> ListAsync(string path) =>
      await Admin.GetFromJsonAsync<PagedResponse<StudentResponse>>(path)
      ?? throw new InvalidOperationException("Empty student list");

  private static async Task AssertErrorAsync(HttpResponseMessage response, HttpStatusCode status, string code)
  {
    Assert.Equal(status, response.StatusCode);
    var body = await response.Content.ReadFromJsonAsync<JsonElement>();
    Assert.Equal(code, body.GetProperty("error").GetProperty("code").GetString());
  }
}
