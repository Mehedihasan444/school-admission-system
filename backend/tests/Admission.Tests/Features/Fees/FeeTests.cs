using System.Net;
using System.Net.Http.Json;
using Admission.Features.Fees.Contracts;
using Admission.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Admission.Tests.Features.Fees;

[Collection("Postgres")]
public class FeeTests : PostgresTestBase
{
  private readonly SchoolSetup _school;

  public FeeTests(PostgresFixture fixture) : base(fixture) => _school = new SchoolSetup(Factory);

  [Fact]
  public async Task PaymentClearsTheStudentsDue()
  {
    var s = await CreateSchoolAsync();
    var fee = await CreateFeeAsync(s.ClassId, dueOn: "2020-01-31");
    Assert.True(Assert.Single(await GetMineAsync(s.Rahim)).IsOverdue);

    var receipt = await PayOkAsync(s, fee.Id);

    var mine = Assert.Single(await GetMineAsync(s.Rahim));
    Assert.False(mine.IsOverdue);
    Assert.Equal(receipt.ReceiptNo, mine.Payment!.ReceiptNo);
    var listed = Assert.Single(await ReadAsync<List<FeeResponse>>(s.Admin, $"/classes/{s.ClassId}/fees"));
    Assert.Equal((1, 1, 1500.50m), (listed.StudentCount, listed.PaidCount, listed.Amount));
  }

  [Fact]
  public async Task AFeeIsPaidOnlyOnce()
  {
    var s = await CreateSchoolAsync();
    var fee = await CreateFeeAsync(s.ClassId);

    var responses = await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => PayAsync(s, fee.Id)));

    Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Created);
    foreach (var response in responses.Where(r => r.StatusCode != HttpStatusCode.Created))
      await HttpAssert.ErrorAsync(HttpStatusCode.Conflict, "FEE_ALREADY_PAID", response);
  }

  [Fact]
  public async Task VoidedPaymentIsKeptAndCanBePaidAgain()
  {
    var s = await CreateSchoolAsync();
    var fee = await CreateFeeAsync(s.ClassId);
    var first = await PayOkAsync(s, fee.Id);

    Assert.Equal(HttpStatusCode.NoContent, (await s.Admin.DeleteAsync($"/payments/{first.ReceiptNo}")).StatusCode);
    await HttpAssert.ErrorAsync(HttpStatusCode.NotFound, "PAYMENT_NOT_FOUND",
        await s.Admin.DeleteAsync($"/payments/{first.ReceiptNo}"));
    Assert.Null(Assert.Single(await GetMineAsync(s.Rahim)).Payment);

    var second = await PayOkAsync(s, fee.Id);

    Assert.NotEqual(first.ReceiptNo, second.ReceiptNo);
    await using var db = Fixture.CreateDbContext();
    Assert.Equal(2, await db.FeePayments.CountAsync());
    await HttpAssert.ErrorAsync(HttpStatusCode.Conflict, "FEE_HAS_PAYMENTS",
        await s.Admin.DeleteAsync($"/fees/{fee.Id}"));
  }

  [Fact]
  public async Task FeesOfOtherClassesDoNotApply()
  {
    var s = await CreateSchoolAsync();
    var fee = await CreateFeeAsync(await _school.CreateClassAsync("Class 7"));

    Assert.Empty(await GetMineAsync(s.Rahim));
    Assert.Empty(await ReadAsync<List<FeeStudentRow>>(s.Admin, $"/fees/{fee.Id}/students"));
    await HttpAssert.ErrorAsync(HttpStatusCode.Conflict, "STUDENT_NOT_IN_CLASS", await PayAsync(s, fee.Id));
    Assert.Equal(HttpStatusCode.NoContent, (await s.Admin.DeleteAsync($"/fees/{fee.Id}")).StatusCode);
  }

  [Theory]
  [InlineData("Exam fee", 0)]
  [InlineData("Exam fee", -5)]
  [InlineData("Exam fee", 10.001)]
  [InlineData("Exam fee", 1000001)]
  [InlineData(" ", 100)]
  public async Task FeeDetailsAreValidated(string title, decimal amount)
  {
    var classId = await _school.CreateClassAsync();

    await HttpAssert.ErrorAsync(HttpStatusCode.BadRequest, "VALIDATION_ERROR",
        await _school.Admin.PostAsJsonAsync($"/classes/{classId}/fees", new { title, amount, dueOn = "2026-12-31" }));
  }

  [Fact]
  public async Task OnlyAdminsHandleMoney()
  {
    var s = await CreateSchoolAsync();
    var fee = await CreateFeeAsync(s.ClassId);
    var (teacher, _) = await Factory.CreateTeacherAsync("karim@school.test");

    foreach (var client in new[] { teacher, s.Rahim })
    {
      Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync($"/fees/{fee.Id}/students")).StatusCode);
      Assert.Equal(HttpStatusCode.Forbidden, (await PayAsync(s with { Admin = client }, fee.Id)).StatusCode);
    }
  }

  private sealed record School(string ClassId, HttpClient Admin, HttpClient Rahim, Guid RahimId);

  private async Task<School> CreateSchoolAsync()
  {
    var (admin, _) = await Factory.CreateAdminAsync();
    var classId = await _school.CreateClassAsync();
    var (rahim, user) = await Factory.RegisterStudentAsync("76000000000000001");
    await rahim.AdmitAsync(classId);
    return new School(classId, admin, rahim, Guid.Parse(user.Id));
  }

  private async Task<FeeResponse> CreateFeeAsync(string classId, string dueOn = "2026-12-31") =>
      await HttpAssert.ReadAsync<FeeResponse>(HttpStatusCode.Created, await _school.Admin.PostAsJsonAsync(
          $"/classes/{classId}/fees", new { title = "January tuition", amount = 1500.50m, dueOn }));

  private static Task<HttpResponseMessage> PayAsync(School s, Guid fee) =>
      s.Admin.PostAsJsonAsync($"/fees/{fee}/payments", new { studentId = s.RahimId });

  private static async Task<PaymentResponse> PayOkAsync(School s, Guid fee) =>
      await HttpAssert.ReadAsync<PaymentResponse>(HttpStatusCode.Created, await PayAsync(s, fee));

  private static Task<List<MyFeeResponse>> GetMineAsync(HttpClient student) =>
      ReadAsync<List<MyFeeResponse>>(student, "/me/fees");

  private static async Task<T> ReadAsync<T>(HttpClient client, string path) =>
      await HttpAssert.ReadAsync<T>(HttpStatusCode.OK, await client.GetAsync(path));
}
