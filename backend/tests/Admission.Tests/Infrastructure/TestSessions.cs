using System.Net.Http.Headers;
using System.Net.Http.Json;
using Admission.Domain;
using Admission.Features.Auth.Contracts;

namespace Admission.Tests.Infrastructure;

public static class TestSessions
{
  /// <summary>Opens a real student account and returns a client signed in to it.</summary>
  public static async Task<(HttpClient Client, UserResponse User)> RegisterStudentAsync(
      this ApiFactory factory, string studentId, string fullName = "Rahim Uddin")
  {
    var client = factory.CreateClient();
    var response = await client.PostAsJsonAsync("/auth/register",
        new { fullName, email = $"{studentId}@example.com", password = TestAccounts.Password, studentId });
    return (client, await SignInAsync(client, response));
  }

  public static Task<(HttpClient Client, UserResponse User)> CreateTeacherAsync(
      this ApiFactory factory, string email, string fullName = "Karim Ahmed") =>
      factory.CreateStaffAsync("TEACHER", email, fullName);

  /// <summary>Unlike a generated admin token, this one belongs to a user in the database.</summary>
  public static Task<(HttpClient Client, UserResponse User)> CreateAdminAsync(this ApiFactory factory) =>
      factory.CreateStaffAsync("ADMIN", "head@school.test", "Head Teacher");

  private static async Task<(HttpClient Client, UserResponse User)> CreateStaffAsync(
      this ApiFactory factory, string role, string email, string fullName)
  {
    var created = await factory.CreateClient().WithRole(UserRole.Admin).PostAsJsonAsync("/users",
        new { fullName, email, password = TestAccounts.Password, role });
    created.EnsureSuccessStatusCode();

    var client = factory.CreateClient();
    var response = await client.PostAsJsonAsync("/auth/login", new { email, password = TestAccounts.Password });
    return (client, await SignInAsync(client, response));
  }

  /// <summary>Applies and pays, so the student is admitted to the class.</summary>
  public static async Task AdmitAsync(this HttpClient student, string classId)
  {
    var api = new TestClient(student);
    var hold = await api.ApplyAsync(classId);
    (await api.ConfirmRawAsync(hold.HoldId)).EnsureSuccessStatusCode();
  }

  private static async Task<UserResponse> SignInAsync(HttpClient client, HttpResponseMessage response)
  {
    response.EnsureSuccessStatusCode();
    var session = await response.Content.ReadFromJsonAsync<SessionResponse>(TestClient.JsonSerializerOptions)
        ?? throw new InvalidOperationException("Empty session response");
    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);
    return session.User;
  }
}
