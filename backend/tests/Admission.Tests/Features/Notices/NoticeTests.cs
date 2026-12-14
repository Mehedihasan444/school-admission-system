using System.Net;
using System.Net.Http.Json;
using Admission.Domain;
using Admission.Features.Notices.Contracts;
using Admission.Tests.Infrastructure;
using Xunit;

namespace Admission.Tests.Features.Notices;

[Collection("Postgres")]
public class NoticeTests(PostgresFixture fixture) : PostgresTestBase(fixture)
{
  [Fact]
  public async Task NoticesReachTheirAudienceNewestFirst()
  {
    var (admin, adminUser) = await Factory.CreateAdminAsync();
    var (teacher, _) = await Factory.CreateTeacherAsync("karim@school.test");
    var (student, _) = await Factory.RegisterStudentAsync("77000000000000001");
    await PostOkAsync(admin, "Holiday", "EVERYONE");
    await PostOkAsync(admin, "Staff meeting", "TEACHERS");
    var last = await PostOkAsync(admin, "Picnic", "STUDENTS");

    Assert.Equal(adminUser.FullName, last.PostedBy);
    Assert.Equal(["Picnic", "Staff meeting", "Holiday"], await GetTitlesAsync(admin));
    Assert.Equal(["Staff meeting", "Holiday"], await GetTitlesAsync(teacher));
    Assert.Equal(["Picnic", "Holiday"], await GetTitlesAsync(student));
  }

  [Fact]
  public async Task DeletedNoticeDisappears()
  {
    var (admin, _) = await Factory.CreateAdminAsync();
    var notice = await PostOkAsync(admin, "Holiday", "EVERYONE");

    Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/notices/{notice.Id}")).StatusCode);

    Assert.Empty(await GetTitlesAsync(admin));
    await HttpAssert.ErrorAsync(HttpStatusCode.NotFound, "NOTICE_NOT_FOUND",
        await admin.DeleteAsync($"/notices/{notice.Id}"));
  }

  [Fact]
  public async Task IncompleteNoticesAreRejected()
  {
    var (admin, _) = await Factory.CreateAdminAsync();

    await HttpAssert.ErrorAsync(HttpStatusCode.BadRequest, "VALIDATION_ERROR", await PostAsync(admin, " ", "EVERYONE"));
    await HttpAssert.ErrorAsync(HttpStatusCode.BadRequest, "VALIDATION_ERROR", await PostAsync(admin, "Holiday", null));
  }

  [Fact]
  public async Task OnlyAdminsPost()
  {
    var (teacher, _) = await Factory.CreateTeacherAsync("karim@school.test");

    Assert.Equal(HttpStatusCode.Forbidden, (await PostAsync(teacher, "Holiday", "EVERYONE")).StatusCode);
    Assert.Equal(HttpStatusCode.Unauthorized, (await Factory.CreateClient().GetAsync("/notices")).StatusCode);
  }

  private static Task<HttpResponseMessage> PostAsync(HttpClient client, string title, string? audience) =>
      client.PostAsJsonAsync("/notices", new { title, body = "Details follow.", audience });

  private static async Task<NoticeResponse> PostOkAsync(HttpClient client, string title, string audience)
  {
    var notice = await HttpAssert.ReadAsync<NoticeResponse>(
        HttpStatusCode.Created, await PostAsync(client, title, audience));
    Assert.Equal(Enum.Parse<NoticeAudience>(audience, true), notice.Audience);
    return notice;
  }

  private static async Task<IEnumerable<string>> GetTitlesAsync(HttpClient client)
  {
    var notices = await HttpAssert.ReadAsync<List<NoticeResponse>>(
        HttpStatusCode.OK, await client.GetAsync("/notices"));
    return notices.Select(n => n.Title);
  }
}
