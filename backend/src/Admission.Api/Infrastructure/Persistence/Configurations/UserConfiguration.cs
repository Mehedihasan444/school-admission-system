using Admission.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Admission.Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
  public const string EmailIndex = "uq_users_email";
  public const string StudentIdIndex = "uq_users_student_id";

  public void Configure(EntityTypeBuilder<User> builder)
  {
    builder.ToTable("users", table =>
        table.HasCheckConstraint("ck_users_student_id", "(role = 'STUDENT') = (student_id IS NOT NULL)"));
    builder.HasKey(x => x.Id);
    builder.Property(x => x.FullName).IsRequired().HasMaxLength(200);
    builder.Property(x => x.Email).IsRequired().HasMaxLength(254);
    builder.Property(x => x.PasswordHash).IsRequired();
    builder.Property(x => x.Role)
        .IsRequired()
        .HasMaxLength(20)
        .HasConversion(
            v => v.ToString().ToUpperInvariant(),
            v => Enum.Parse<UserRole>(v, true));
    builder.Property(x => x.StudentId).HasColumnType("char(17)");
    builder.Property(x => x.CreatedAt).IsRequired();

    builder.HasIndex(x => x.Email).IsUnique().HasDatabaseName(EmailIndex);
    builder.HasIndex(x => x.StudentId).IsUnique().HasDatabaseName(StudentIdIndex);
  }
}
