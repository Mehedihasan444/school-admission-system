using Admission.Common.Errors;

namespace Admission.Common.Auth;

public static class AuthEndpointExtensions
{
  public static RouteHandlerBuilder RequireSignIn(this RouteHandlerBuilder builder) =>
      builder.RequireAuthorization().Produces<ErrorResponse>(StatusCodes.Status401Unauthorized);

  public static RouteHandlerBuilder RequireAdmin(this RouteHandlerBuilder builder) =>
      builder.RequireRolePolicy(AuthPolicies.Admin);

  public static RouteHandlerBuilder RequireStudent(this RouteHandlerBuilder builder) =>
      builder.RequireRolePolicy(AuthPolicies.Student);

  public static RouteHandlerBuilder RequireTeacher(this RouteHandlerBuilder builder) =>
      builder.RequireRolePolicy(AuthPolicies.Teacher);

  public static RouteHandlerBuilder RequireStaff(this RouteHandlerBuilder builder) =>
      builder.RequireRolePolicy(AuthPolicies.Staff);

  private static RouteHandlerBuilder RequireRolePolicy(this RouteHandlerBuilder builder, string policy) =>
      builder.RequireAuthorization(policy)
          .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
          .Produces<ErrorResponse>(StatusCodes.Status403Forbidden);
}
