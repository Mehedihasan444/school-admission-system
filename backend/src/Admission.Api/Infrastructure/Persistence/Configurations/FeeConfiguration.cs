using Admission.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Admission.Infrastructure.Persistence.Configurations;

public sealed class FeeConfiguration : IEntityTypeConfiguration<Fee>
{
  public const string TitleIndex = "uq_fees_class_title";

  public void Configure(EntityTypeBuilder<Fee> builder)
  {
    builder.ToTable("fees", table => table.HasCheckConstraint("ck_fees_amount", "amount > 0"));
    builder.HasKey(x => x.Id);
    builder.Property(x => x.Title).IsRequired().HasMaxLength(100);
    builder.Property(x => x.Amount).HasPrecision(10, 2);
    builder.HasOne<ClassEntity>().WithMany().HasForeignKey(x => x.ClassId).OnDelete(DeleteBehavior.Restrict);
    builder.HasIndex(x => new { x.ClassId, x.Title }).IsUnique().HasDatabaseName(TitleIndex);
  }
}
