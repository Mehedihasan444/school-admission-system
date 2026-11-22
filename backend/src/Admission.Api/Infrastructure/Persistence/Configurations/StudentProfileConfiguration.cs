using Admission.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Admission.Infrastructure.Persistence.Configurations;

public sealed class StudentProfileConfiguration : IEntityTypeConfiguration<StudentProfile>
{
  public void Configure(EntityTypeBuilder<StudentProfile> builder)
  {
    builder.ToTable("student_profiles");
    builder.HasKey(x => x.UserId);
    builder.Property(x => x.UserId).ValueGeneratedNever();
    builder.Property(x => x.GuardianName).HasMaxLength(200);
    builder.Property(x => x.GuardianPhone).HasMaxLength(11);
    builder.Property(x => x.Address).HasMaxLength(500);
    builder.Property(x => x.AdmittedAt).IsRequired();
    builder.HasOne<User>().WithOne().HasForeignKey<StudentProfile>(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
  }
}
