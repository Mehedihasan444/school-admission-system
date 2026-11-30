using Admission.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Admission.Infrastructure.Persistence.Configurations;

public sealed class SectionConfiguration : IEntityTypeConfiguration<Section>
{
  public const string NameIndex = "uq_sections_class_name";

  public void Configure(EntityTypeBuilder<Section> builder)
  {
    builder.ToTable("sections");
    builder.HasKey(x => x.Id);
    builder.HasAlternateKey(x => new { x.Id, x.ClassId });
    builder.Property(x => x.Name).IsRequired().HasMaxLength(50);
    builder.HasOne<ClassEntity>().WithMany().HasForeignKey(x => x.ClassId).OnDelete(DeleteBehavior.Restrict);
    builder.HasIndex(x => new { x.ClassId, x.Name }).IsUnique().HasDatabaseName(NameIndex);
  }
}
