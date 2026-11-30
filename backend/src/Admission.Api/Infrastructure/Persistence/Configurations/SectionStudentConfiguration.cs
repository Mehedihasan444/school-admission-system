using Admission.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Admission.Infrastructure.Persistence.Configurations;

public sealed class SectionStudentConfiguration : IEntityTypeConfiguration<SectionStudent>
{
  public void Configure(EntityTypeBuilder<SectionStudent> builder)
  {
    builder.ToTable("section_students");

    // One section per class for each student.
    builder.HasKey(x => new { x.ClassId, x.StudentUserId });
    builder.HasOne<Section>().WithMany()
        .HasForeignKey(x => new { x.SectionId, x.ClassId })
        .HasPrincipalKey(x => new { x.Id, x.ClassId })
        .OnDelete(DeleteBehavior.Restrict);
    builder.HasOne<StudentProfile>().WithMany().HasForeignKey(x => x.StudentUserId).OnDelete(DeleteBehavior.Restrict);
  }
}
