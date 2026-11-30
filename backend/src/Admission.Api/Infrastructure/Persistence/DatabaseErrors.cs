using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Admission.Infrastructure.Persistence;

public static class DatabaseErrors
{
  public static bool ViolatesConstraint(this Exception exception, string constraintName) =>
      Find(exception)?.ConstraintName == constraintName;

  public static bool ViolatesForeignKey(this Exception exception) =>
      Find(exception)?.SqlState is PostgresErrorCodes.ForeignKeyViolation or PostgresErrorCodes.RestrictViolation;

  private static PostgresException? Find(Exception exception) =>
      exception as PostgresException ?? (exception as DbUpdateException)?.InnerException as PostgresException;
}
