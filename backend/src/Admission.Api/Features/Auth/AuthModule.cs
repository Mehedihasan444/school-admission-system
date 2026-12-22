using Admission.Common.Accounts;
using Admission.Domain;
using Admission.Features.Auth.Application;
using Admission.Features.Auth.Endpoints;
using Admission.Features.Auth.Startup;
using Microsoft.AspNetCore.Identity;

namespace Admission.Features.Auth;

public static class AuthModule
{
  public static IServiceCollection AddAuthModule(this IServiceCollection services) =>
      services
          .AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>()
          .AddSingleton<AccessTokenIssuer>()
          .AddScoped<AccountCreator>()
          .AddScoped<RefreshTokenStore>()
          .AddScoped<SessionFactory>()
          .AddScoped<RegisterStudentHandler>()
          .AddScoped<LoginHandler>()
          .AddScoped<DemoLoginHandler>()
          .AddScoped<RefreshSessionHandler>()
          .AddScoped<CurrentUserQuery>()
          .AddScoped<CreateStaffHandler>()
          .AddScoped<AdminAccountInitializer>();

  public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
  {
    RegisterEndpoint.Map(app);
    LoginEndpoint.Map(app);
    DemoLoginEndpoint.Map(app);
    RefreshEndpoint.Map(app);
    LogoutEndpoint.Map(app);
    MeEndpoint.Map(app);
    CreateStaffEndpoint.Map(app);
    return app;
  }

  public static async Task EnsureAdminAccountAsync(this WebApplication app, CancellationToken ct)
  {
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<AdminAccountInitializer>().EnsureCreatedAsync(ct);
  }
}
