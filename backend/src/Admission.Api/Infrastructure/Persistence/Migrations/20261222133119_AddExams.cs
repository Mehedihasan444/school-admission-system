using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Admission.Infrastructure.Persistence.Migrations
{
  /// <inheritdoc />
  public partial class AddExams : Migration
  {
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.CreateTable(
          name: "exams",
          columns: table => new
          {
            id = table.Column<Guid>(type: "uuid", nullable: false),
            class_id = table.Column<Guid>(type: "uuid", nullable: false),
            name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
            held_on = table.Column<DateOnly>(type: "date", nullable: false),
            full_marks = table.Column<int>(type: "integer", nullable: false),
            published_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
          },
          constraints: table =>
          {
            table.PrimaryKey("pk_exams", x => x.id);
            table.CheckConstraint("ck_exams_full_marks", "full_marks BETWEEN 1 AND 1000");
            table.ForeignKey(
                      name: "fk_exams_classes_class_id",
                      column: x => x.class_id,
                      principalTable: "classes",
                      principalColumn: "id",
                      onDelete: ReferentialAction.Restrict);
          });

      migrationBuilder.CreateTable(
          name: "exam_marks",
          columns: table => new
          {
            exam_id = table.Column<Guid>(type: "uuid", nullable: false),
            subject_id = table.Column<Guid>(type: "uuid", nullable: false),
            student_user_id = table.Column<Guid>(type: "uuid", nullable: false),
            score = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
            entered_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
            entered_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
          },
          constraints: table =>
          {
            table.PrimaryKey("pk_exam_marks", x => new { x.exam_id, x.subject_id, x.student_user_id });
            table.CheckConstraint("ck_exam_marks_score", "score >= 0");
            table.ForeignKey(
                      name: "fk_exam_marks_exams_exam_id",
                      column: x => x.exam_id,
                      principalTable: "exams",
                      principalColumn: "id",
                      onDelete: ReferentialAction.Restrict);
            table.ForeignKey(
                      name: "fk_exam_marks_student_profiles_student_user_id",
                      column: x => x.student_user_id,
                      principalTable: "student_profiles",
                      principalColumn: "user_id",
                      onDelete: ReferentialAction.Restrict);
            table.ForeignKey(
                      name: "fk_exam_marks_subjects_subject_id",
                      column: x => x.subject_id,
                      principalTable: "subjects",
                      principalColumn: "id",
                      onDelete: ReferentialAction.Restrict);
            table.ForeignKey(
                      name: "fk_exam_marks_users_entered_by_user_id",
                      column: x => x.entered_by_user_id,
                      principalTable: "users",
                      principalColumn: "id",
                      onDelete: ReferentialAction.Restrict);
          });

      migrationBuilder.CreateIndex(
          name: "ix_exam_marks_entered_by_user_id",
          table: "exam_marks",
          column: "entered_by_user_id");

      migrationBuilder.CreateIndex(
          name: "ix_exam_marks_student_user_id",
          table: "exam_marks",
          column: "student_user_id");

      migrationBuilder.CreateIndex(
          name: "ix_exam_marks_subject_id",
          table: "exam_marks",
          column: "subject_id");

      migrationBuilder.CreateIndex(
          name: "uq_exams_class_name",
          table: "exams",
          columns: new[] { "class_id", "name" },
          unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.DropTable(
          name: "exam_marks");

      migrationBuilder.DropTable(
          name: "exams");
    }
  }
}
