using Admission.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Admission.Infrastructure.Persistence.Configurations;

public sealed class FeePaymentConfiguration : IEntityTypeConfiguration<FeePayment>
{
  public const string ActivePaymentIndex = "uq_fee_payments_active";

  public void Configure(EntityTypeBuilder<FeePayment> builder)
  {
    builder.ToTable("fee_payments", table =>
        table.HasCheckConstraint("ck_fee_payments_voided", "(voided_at IS NULL) = (voided_by_user_id IS NULL)"));
    builder.HasKey(x => x.Id);
    builder.Property(x => x.ReceiptNo).UseIdentityAlwaysColumn();
    builder.HasIndex(x => x.ReceiptNo).IsUnique();
    builder.HasOne<Fee>().WithMany().HasForeignKey(x => x.FeeId).OnDelete(DeleteBehavior.Restrict);
    builder.HasOne<StudentProfile>().WithMany().HasForeignKey(x => x.StudentUserId).OnDelete(DeleteBehavior.Restrict);
    builder.HasOne<User>().WithMany().HasForeignKey(x => x.ReceivedByUserId).OnDelete(DeleteBehavior.Restrict);
    builder.HasOne<User>().WithMany().HasForeignKey(x => x.VoidedByUserId).OnDelete(DeleteBehavior.Restrict);
    builder.HasIndex(x => new { x.FeeId, x.StudentUserId })
        .IsUnique()
        .HasFilter("voided_at IS NULL")
        .HasDatabaseName(ActivePaymentIndex);
  }
}
