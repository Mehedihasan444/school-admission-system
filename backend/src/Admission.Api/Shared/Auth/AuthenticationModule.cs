using Admission.Common.Errors;
using Admission.Common.Options;
using Admission.Domain;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Admission.Common.Auth;

public static class AuthenticationModule
{
  public static IServiceCollection AddAppAuthentication(
      this IServiceCollection services,
      IConfiguration configuration)
  {
    services.AddOptions<AuthOptions>()
        .Bind(configuration.GetSection(AuthOptions.SectionName))
        .ValidateDataAnnotations()
        .ValidateOnStart();

    services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
    services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
        .Configure<IOptions<AuthOptions>, TimeProvider>(ConfigureBearer);

    services.AddAuthorizationBuilder()
        .AddPolicy(AuthPolicies.Admin, policy => policy.RequireRole(nameof(UserRole.Admin)))
        .AddPolicy(AuthPolicies.Teacher, policy => policy.RequireRole(nameof(UserRole.Teacher)))
        .AddPolicy(AuthPolicies.Staff, policy => policy.RequireRole(nameof(UserRole.Admin), nameof(UserRole.Teacher)))
        .AddPolicy(AuthPolicies.Student, policy => policy
            .RequireRole(nameof(UserRole.Student))
            .RequireClaim(AppClaims.StudentId));

    services.AddHttpContextAccessor();
    services.AddScoped<CurrentUser>();
    services.AddScoped<TeachingAccess>();
    return services;
  }

  private static void ConfigureBearer(JwtBearerOptions options, IOptions<AuthOptions> auth, TimeProvider clock)
  {
    options.MapInboundClaims = false;
    options.TokenValidationParameters = new TokenValidationParameters
    {
      ValidIssuer = TokenSettings.Issuer,
      ValidAudience = TokenSettings.Audience,
      IssuerSigningKey = TokenSettings.CreateKey(auth.Value.SigningKey),
      ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
      NameClaimType = AppClaims.UserId,
      RoleClaimType = AppClaims.Role,
      LifetimeValidator = (_, expires, _, _) => expires > clock.GetUtcNow().UtcDateTime
    };
    options.Events = new JwtBearerEvents
    {
      OnChallenge = context =>
      {
        context.HandleResponse();
        return WriteErrorAsync(context.Response, StatusCodes.Status401Unauthorized,
            ErrorCodes.Unauthenticated, ErrorMessages.Unauthenticated);
      },
      OnForbidden = context => WriteErrorAsync(context.Response, StatusCodes.Status403Forbidden,
          ErrorCodes.Forbidden, ErrorMessages.Forbidden)
    };
  }

  private static Task WriteErrorAsync(HttpResponse response, int status, string code, string message)
  {
    response.StatusCode = status;
    return response.WriteAsJsonAsync(new ErrorResponse(new ErrorBody(code, message)));
  }
}
