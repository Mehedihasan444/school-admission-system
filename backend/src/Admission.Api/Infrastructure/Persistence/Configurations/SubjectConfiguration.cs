using Admission.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Admission.Infrastructure.Persistence.Configurations;

public sealed class SubjectConfiguration : IEntityTypeConfiguration<Subject>
{
  public const string NameIndex = "uq_subjects_class_name";

  public void Configure(EntityTypeBuilder<Subject> builder)
  {
    builder.ToTable("subjects");
    builder.HasKey(x => x.Id);
    builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
    builder.HasOne<ClassEntity>().WithMany().HasForeignKey(x => x.ClassId).OnDelete(DeleteBehavior.Restrict);
    builder.HasOne<TeacherProfile>().WithMany().HasForeignKey(x => x.TeacherUserId).OnDelete(DeleteBehavior.Restrict);
    builder.HasIndex(x => new { x.ClassId, x.Name }).IsUnique().HasDatabaseName(NameIndex);
  }
}
