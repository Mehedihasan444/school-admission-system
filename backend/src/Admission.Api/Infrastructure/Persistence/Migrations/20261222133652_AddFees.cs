using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Admission.Infrastructure.Persistence.Migrations
{
  /// <inheritdoc />
  public partial class AddFees : Migration
  {
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.CreateTable(
          name: "fees",
          columns: table => new
          {
            id = table.Column<Guid>(type: "uuid", nullable: false),
            class_id = table.Column<Guid>(type: "uuid", nullable: false),
            title = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
            amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
            due_on = table.Column<DateOnly>(type: "date", nullable: false)
          },
          constraints: table =>
          {
            table.PrimaryKey("pk_fees", x => x.id);
            table.CheckConstraint("ck_fees_amount", "amount > 0");
            table.ForeignKey(
                      name: "fk_fees_classes_class_id",
                      column: x => x.class_id,
                      principalTable: "classes",
                      principalColumn: "id",
                      onDelete: ReferentialAction.Restrict);
          });

      migrationBuilder.CreateTable(
          name: "fee_payments",
          columns: table => new
          {
            id = table.Column<Guid>(type: "uuid", nullable: false),
            receipt_no = table.Column<long>(type: "bigint", nullable: false)
                  .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
            fee_id = table.Column<Guid>(type: "uuid", nullable: false),
            student_user_id = table.Column<Guid>(type: "uuid", nullable: false),
            received_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
            paid_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
            voided_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
            voided_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
          },
          constraints: table =>
          {
            table.PrimaryKey("pk_fee_payments", x => x.id);
            table.CheckConstraint("ck_fee_payments_voided", "(voided_at IS NULL) = (voided_by_user_id IS NULL)");
            table.ForeignKey(
                      name: "fk_fee_payments_fees_fee_id",
                      column: x => x.fee_id,
                      principalTable: "fees",
                      principalColumn: "id",
                      onDelete: ReferentialAction.Restrict);
            table.ForeignKey(
                      name: "fk_fee_payments_student_profiles_student_user_id",
                      column: x => x.student_user_id,
                      principalTable: "student_profiles",
                      principalColumn: "user_id",
                      onDelete: ReferentialAction.Restrict);
            table.ForeignKey(
                      name: "fk_fee_payments_users_received_by_user_id",
                      column: x => x.received_by_user_id,
                      principalTable: "users",
                      principalColumn: "id",
                      onDelete: ReferentialAction.Restrict);
            table.ForeignKey(
                      name: "fk_fee_payments_users_voided_by_user_id",
                      column: x => x.voided_by_user_id,
                      principalTable: "users",
                      principalColumn: "id",
                      onDelete: ReferentialAction.Restrict);
          });

      migrationBuilder.CreateIndex(
          name: "ix_fee_payments_receipt_no",
          table: "fee_payments",
          column: "receipt_no",
          unique: true);

      migrationBuilder.CreateIndex(
          name: "ix_fee_payments_received_by_user_id",
          table: "fee_payments",
          column: "received_by_user_id");

      migrationBuilder.CreateIndex(
          name: "ix_fee_payments_student_user_id",
          table: "fee_payments",
          column: "student_user_id");

      migrationBuilder.CreateIndex(
          name: "ix_fee_payments_voided_by_user_id",
          table: "fee_payments",
          column: "voided_by_user_id");

      migrationBuilder.CreateIndex(
          name: "uq_fee_payments_active",
          table: "fee_payments",
          columns: new[] { "fee_id", "student_user_id" },
          unique: true,
          filter: "voided_at IS NULL");

      migrationBuilder.CreateIndex(
          name: "uq_fees_class_title",
          table: "fees",
          columns: new[] { "class_id", "title" },
          unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.DropTable(
          name: "fee_payments");

      migrationBuilder.DropTable(
          name: "fees");
    }
  }
}
