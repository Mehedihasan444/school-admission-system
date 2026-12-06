using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Admission.Infrastructure.Persistence.Migrations
{
  /// <inheritdoc />
  public partial class AddAttendance : Migration
  {
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.CreateTable(
          name: "attendance_records",
          columns: table => new
          {
            section_id = table.Column<Guid>(type: "uuid", nullable: false),
            student_user_id = table.Column<Guid>(type: "uuid", nullable: false),
            date = table.Column<DateOnly>(type: "date", nullable: false),
            status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
            marked_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
            marked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
          },
          constraints: table =>
          {
            table.PrimaryKey("pk_attendance_records", x => new { x.section_id, x.date, x.student_user_id });
            table.CheckConstraint("ck_attendance_records_status", "status IN ('PRESENT','ABSENT','LATE')");
            table.ForeignKey(
                      name: "fk_attendance_records_sections_section_id",
                      column: x => x.section_id,
                      principalTable: "sections",
                      principalColumn: "id",
                      onDelete: ReferentialAction.Restrict);
            table.ForeignKey(
                      name: "fk_attendance_records_student_profiles_student_user_id",
                      column: x => x.student_user_id,
                      principalTable: "student_profiles",
                      principalColumn: "user_id",
                      onDelete: ReferentialAction.Restrict);
            table.ForeignKey(
                      name: "fk_attendance_records_users_marked_by_user_id",
                      column: x => x.marked_by_user_id,
                      principalTable: "users",
                      principalColumn: "id",
                      onDelete: ReferentialAction.Restrict);
          });

      migrationBuilder.CreateIndex(
          name: "ix_attendance_records_marked_by_user_id",
          table: "attendance_records",
          column: "marked_by_user_id");

      migrationBuilder.CreateIndex(
          name: "ix_attendance_records_student_user_id_date",
          table: "attendance_records",
          columns: new[] { "student_user_id", "date" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.DropTable(
          name: "attendance_records");
    }
  }
}
