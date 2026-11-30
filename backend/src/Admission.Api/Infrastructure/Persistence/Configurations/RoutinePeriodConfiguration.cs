using Admission.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Admission.Infrastructure.Persistence.Configurations;

public sealed class RoutinePeriodConfiguration : IEntityTypeConfiguration<RoutinePeriod>
{
  // Exclusion constraints, created with SQL in the AddRoutine migration.
  public const string SectionOverlap = "ex_routine_periods_section";
  public const string TeacherOverlap = "ex_routine_periods_teacher";

  public void Configure(EntityTypeBuilder<RoutinePeriod> builder)
  {
    builder.ToTable("routine_periods", table =>
        table.HasCheckConstraint("ck_routine_periods_time", "starts_at < ends_at"));
    builder.HasKey(x => x.Id);
    builder.HasOne<Section>().WithMany().HasForeignKey(x => x.SectionId).OnDelete(DeleteBehavior.Restrict);
    builder.HasOne<Subject>().WithMany().HasForeignKey(x => x.SubjectId).OnDelete(DeleteBehavior.Restrict);
    builder.HasOne<TeacherProfile>().WithMany().HasForeignKey(x => x.TeacherUserId).OnDelete(DeleteBehavior.Restrict);
  }
}
