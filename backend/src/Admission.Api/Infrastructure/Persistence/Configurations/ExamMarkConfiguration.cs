using Admission.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Admission.Infrastructure.Persistence.Configurations;

public sealed class ExamMarkConfiguration : IEntityTypeConfiguration<ExamMark>
{
  public void Configure(EntityTypeBuilder<ExamMark> builder)
  {
    builder.ToTable("exam_marks", table =>
        table.HasCheckConstraint("ck_exam_marks_score", "score >= 0"));
    builder.HasKey(x => new { x.ExamId, x.SubjectId, x.StudentUserId });
    builder.Property(x => x.Score).HasPrecision(6, 2);
    builder.HasOne<Exam>().WithMany().HasForeignKey(x => x.ExamId).OnDelete(DeleteBehavior.Restrict);
    builder.HasOne<Subject>().WithMany().HasForeignKey(x => x.SubjectId).OnDelete(DeleteBehavior.Restrict);
    builder.HasOne<StudentProfile>().WithMany().HasForeignKey(x => x.StudentUserId).OnDelete(DeleteBehavior.Restrict);
    builder.HasOne<User>().WithMany().HasForeignKey(x => x.EnteredByUserId).OnDelete(DeleteBehavior.Restrict);
  }
}
