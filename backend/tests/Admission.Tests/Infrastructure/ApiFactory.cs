using System;
using System.Linq;
using System.Net.Http.Headers;
using Admission.Common.Options;
using Admission.Domain;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Admission.Tests.Infrastructure;

/// <summary>
/// Hosts the real <c>Program</c> against the test PostgreSQL database.
/// Uses a one-second hold duration, disables the expiry background worker and
/// replaces the clock with <see cref="FakeTimeProvider"/> so tests control time.
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>
{
  private readonly PostgresFixture _fixture;

  public ApiFactory(PostgresFixture fixture)
  {
    _fixture = fixture;

    // Program reads configuration while the builder is created, so these must
    // be in place before the host is built.
    Environment.SetEnvironmentVariable("ConnectionStrings__Default", _fixture.ConnectionString);
    Environment.SetEnvironmentVariable("HOLD_DURATION_SECONDS", "1");
    Environment.SetEnvironmentVariable("Auth__SigningKey", TestTokens.SigningKey);
    Environment.SetEnvironmentVariable("Auth__AdminEmail", TestAccounts.AdminEmail);
    Environment.SetEnvironmentVariable("Auth__AdminPassword", TestAccounts.Password);
    Environment.SetEnvironmentVariable("Admission__ExpiryWorkerEnabled", "false");
  }

  public FakeTimeProvider GetTimeProvider() =>
      Services.GetRequiredService<FakeTimeProvider>();

  protected override void ConfigureWebHost(IWebHostBuilder builder)
  {
    builder.UseEnvironment("Testing");
    builder.ConfigureServices(services =>
    {
      services.AddSingleton<FakeTimeProvider>();

      var systemClock = services.SingleOrDefault(d => d.ServiceType == typeof(TimeProvider));
      if (systemClock is not null)
      {
        services.Remove(systemClock);
      }

      services.AddSingleton<TimeProvider>(sp => sp.GetRequiredService<FakeTimeProvider>());
      services.PostConfigure<AdmissionOptions>(options =>
      {
        options.ExpiryWorkerEnabled = false;
        // High enough that the parallel duplicate tests reach the database.
        options.ApplyRateLimitPermits = 60;
      });
    });

    base.ConfigureWebHost(builder);
  }
}

/// <summary>
/// Signs every request from this client in as a student.
/// </summary>
public static class HttpClientExtensions
{
  public static HttpClient WithStudentId(this HttpClient client, string studentId)
  {
    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.ForStudent(studentId));
    return client;
  }

  public static HttpClient WithRole(this HttpClient client, UserRole role)
  {
    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.ForRole(role));
    return client;
  }
}
