using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Admission.Infrastructure.Persistence.Migrations
{
  /// <inheritdoc />
  public partial class AddUsers : Migration
  {
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.CreateTable(
          name: "users",
          columns: table => new
          {
            id = table.Column<Guid>(type: "uuid", nullable: false),
            full_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
            email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
            password_hash = table.Column<string>(type: "text", nullable: false),
            role = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
            student_id = table.Column<string>(type: "char(17)", nullable: true),
            created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
          },
          constraints: table =>
          {
            table.PrimaryKey("pk_users", x => x.id);
            table.CheckConstraint("ck_users_student_id", "(role = 'STUDENT') = (student_id IS NOT NULL)");
          });

      migrationBuilder.CreateTable(
          name: "refresh_tokens",
          columns: table => new
          {
            id = table.Column<Guid>(type: "uuid", nullable: false),
            user_id = table.Column<Guid>(type: "uuid", nullable: false),
            token_hash = table.Column<string>(type: "char(64)", nullable: false),
            created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
            expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
          },
          constraints: table =>
          {
            table.PrimaryKey("pk_refresh_tokens", x => x.id);
            table.ForeignKey(
                      name: "fk_refresh_tokens_users_user_id",
                      column: x => x.user_id,
                      principalTable: "users",
                      principalColumn: "id",
                      onDelete: ReferentialAction.Cascade);
          });

      migrationBuilder.CreateIndex(
          name: "ix_refresh_tokens_user_id",
          table: "refresh_tokens",
          column: "user_id");

      migrationBuilder.CreateIndex(
          name: "uq_refresh_tokens_token_hash",
          table: "refresh_tokens",
          column: "token_hash",
          unique: true);

      migrationBuilder.CreateIndex(
          name: "uq_users_email",
          table: "users",
          column: "email",
          unique: true);

      migrationBuilder.CreateIndex(
          name: "uq_users_student_id",
          table: "users",
          column: "student_id",
          unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.DropTable(
          name: "refresh_tokens");

      migrationBuilder.DropTable(
          name: "users");
    }
  }
}
