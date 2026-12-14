using Admission.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Admission.Infrastructure.Persistence.Configurations;

public sealed class NoticeConfiguration : IEntityTypeConfiguration<Notice>
{
  public void Configure(EntityTypeBuilder<Notice> builder)
  {
    builder.ToTable("notices", table =>
        table.HasCheckConstraint("ck_notices_audience", "audience IN ('EVERYONE','TEACHERS','STUDENTS')"));
    builder.HasKey(x => x.Id);
    builder.Property(x => x.Title).IsRequired().HasMaxLength(150);
    builder.Property(x => x.Body).IsRequired().HasMaxLength(4000);
    builder.Property(x => x.Audience)
        .IsRequired()
        .HasMaxLength(20)
        .HasConversion(
            v => v.ToString().ToUpperInvariant(),
            v => Enum.Parse<NoticeAudience>(v, true));
    builder.HasOne<User>().WithMany().HasForeignKey(x => x.PostedByUserId).OnDelete(DeleteBehavior.Restrict);
    builder.HasIndex(x => x.PostedAt);
  }
}
