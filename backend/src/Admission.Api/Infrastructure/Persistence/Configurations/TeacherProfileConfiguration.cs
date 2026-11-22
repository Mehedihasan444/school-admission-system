using Admission.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Admission.Infrastructure.Persistence.Configurations;

public sealed class TeacherProfileConfiguration : IEntityTypeConfiguration<TeacherProfile>
{
  public void Configure(EntityTypeBuilder<TeacherProfile> builder)
  {
    builder.ToTable("teacher_profiles");
    builder.HasKey(x => x.UserId);
    builder.Property(x => x.UserId).ValueGeneratedNever();
    builder.Property(x => x.Phone).HasMaxLength(11);
    builder.Property(x => x.Subject).HasMaxLength(100);
    builder.HasOne<User>().WithOne().HasForeignKey<TeacherProfile>(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
  }
}
