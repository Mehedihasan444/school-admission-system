using Admission.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Admission.Infrastructure.Persistence.Configurations;

public sealed class AttendanceRecordConfiguration : IEntityTypeConfiguration<AttendanceRecord>
{
  public void Configure(EntityTypeBuilder<AttendanceRecord> builder)
  {
    builder.ToTable("attendance_records", table =>
        table.HasCheckConstraint("ck_attendance_records_status", "status IN ('PRESENT','ABSENT','LATE')"));
    builder.HasKey(x => new { x.SectionId, x.Date, x.StudentUserId });
    builder.Property(x => x.Status)
        .IsRequired()
        .HasMaxLength(20)
        .HasConversion(
            v => v.ToString().ToUpperInvariant(),
            v => Enum.Parse<AttendanceStatus>(v, true));
    builder.HasOne<Section>().WithMany().HasForeignKey(x => x.SectionId).OnDelete(DeleteBehavior.Restrict);
    builder.HasOne<StudentProfile>().WithMany().HasForeignKey(x => x.StudentUserId).OnDelete(DeleteBehavior.Restrict);
    builder.HasOne<User>().WithMany().HasForeignKey(x => x.MarkedByUserId).OnDelete(DeleteBehavior.Restrict);
    builder.HasIndex(x => new { x.StudentUserId, x.Date });
  }
}
