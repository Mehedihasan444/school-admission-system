using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Admission.Infrastructure.Persistence.Migrations
{
  /// <inheritdoc />
  public partial class AddNotices : Migration
  {
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.CreateTable(
          name: "notices",
          columns: table => new
          {
            id = table.Column<Guid>(type: "uuid", nullable: false),
            title = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
            body = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
            audience = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
            posted_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
            posted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
          },
          constraints: table =>
          {
            table.PrimaryKey("pk_notices", x => x.id);
            table.CheckConstraint("ck_notices_audience", "audience IN ('EVERYONE','TEACHERS','STUDENTS')");
            table.ForeignKey(
                      name: "fk_notices_users_posted_by_user_id",
                      column: x => x.posted_by_user_id,
                      principalTable: "users",
                      principalColumn: "id",
                      onDelete: ReferentialAction.Restrict);
          });

      migrationBuilder.CreateIndex(
          name: "ix_notices_posted_at",
          table: "notices",
          column: "posted_at");

      migrationBuilder.CreateIndex(
          name: "ix_notices_posted_by_user_id",
          table: "notices",
          column: "posted_by_user_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.DropTable(
          name: "notices");
    }
  }
}
