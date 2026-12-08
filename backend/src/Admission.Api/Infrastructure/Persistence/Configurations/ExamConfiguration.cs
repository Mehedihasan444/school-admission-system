using Admission.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Admission.Infrastructure.Persistence.Configurations;

public sealed class ExamConfiguration : IEntityTypeConfiguration<Exam>
{
  public const string NameIndex = "uq_exams_class_name";

  public void Configure(EntityTypeBuilder<Exam> builder)
  {
    builder.ToTable("exams", table =>
        table.HasCheckConstraint("ck_exams_full_marks", "full_marks BETWEEN 1 AND 1000"));
    builder.HasKey(x => x.Id);
    builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
    builder.HasOne<ClassEntity>().WithMany().HasForeignKey(x => x.ClassId).OnDelete(DeleteBehavior.Restrict);
    builder.HasIndex(x => new { x.ClassId, x.Name }).IsUnique().HasDatabaseName(NameIndex);
  }
}
