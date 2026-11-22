using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Admission.Infrastructure.Persistence.Migrations
{
  /// <inheritdoc />
  public partial class AddProfiles : Migration
  {
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.CreateTable(
          name: "student_profiles",
          columns: table => new
          {
            user_id = table.Column<Guid>(type: "uuid", nullable: false),
            date_of_birth = table.Column<DateOnly>(type: "date", nullable: true),
            guardian_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
            guardian_phone = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
            address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
            admitted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
          },
          constraints: table =>
          {
            table.PrimaryKey("pk_student_profiles", x => x.user_id);
            table.ForeignKey(
                      name: "fk_student_profiles_users_user_id",
                      column: x => x.user_id,
                      principalTable: "users",
                      principalColumn: "id",
                      onDelete: ReferentialAction.Cascade);
          });

      migrationBuilder.CreateTable(
          name: "teacher_profiles",
          columns: table => new
          {
            user_id = table.Column<Guid>(type: "uuid", nullable: false),
            phone = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
            subject = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
            joined_on = table.Column<DateOnly>(type: "date", nullable: true)
          },
          constraints: table =>
          {
            table.PrimaryKey("pk_teacher_profiles", x => x.user_id);
            table.ForeignKey(
                      name: "fk_teacher_profiles_users_user_id",
                      column: x => x.user_id,
                      principalTable: "users",
                      principalColumn: "id",
                      onDelete: ReferentialAction.Cascade);
          });

      // Accounts that were admitted or created before profiles existed.
      migrationBuilder.Sql("""
                INSERT INTO student_profiles (user_id, admitted_at)
                SELECT u.id, MIN(h.confirmed_at)
                FROM users u
                JOIN holds h ON h.student_id = u.student_id AND h.status = 'CONFIRMED'
                GROUP BY u.id;

                INSERT INTO teacher_profiles (user_id)
                SELECT id FROM users WHERE role = 'TEACHER';
                """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.DropTable(
          name: "student_profiles");

      migrationBuilder.DropTable(
          name: "teacher_profiles");
    }
  }
}
