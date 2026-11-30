using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Admission.Infrastructure.Persistence.Migrations
{
  /// <inheritdoc />
  public partial class AddRoutine : Migration
  {
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.CreateTable(
          name: "sections",
          columns: table => new
          {
            id = table.Column<Guid>(type: "uuid", nullable: false),
            class_id = table.Column<Guid>(type: "uuid", nullable: false),
            name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
          },
          constraints: table =>
          {
            table.PrimaryKey("pk_sections", x => x.id);
            table.UniqueConstraint("ak_sections_id_class_id", x => new { x.id, x.class_id });
            table.ForeignKey(
                      name: "fk_sections_classes_class_id",
                      column: x => x.class_id,
                      principalTable: "classes",
                      principalColumn: "id",
                      onDelete: ReferentialAction.Restrict);
          });

      migrationBuilder.CreateTable(
          name: "subjects",
          columns: table => new
          {
            id = table.Column<Guid>(type: "uuid", nullable: false),
            class_id = table.Column<Guid>(type: "uuid", nullable: false),
            name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
            teacher_user_id = table.Column<Guid>(type: "uuid", nullable: true)
          },
          constraints: table =>
          {
            table.PrimaryKey("pk_subjects", x => x.id);
            table.ForeignKey(
                      name: "fk_subjects_classes_class_id",
                      column: x => x.class_id,
                      principalTable: "classes",
                      principalColumn: "id",
                      onDelete: ReferentialAction.Restrict);
            table.ForeignKey(
                      name: "fk_subjects_teacher_profiles_teacher_user_id",
                      column: x => x.teacher_user_id,
                      principalTable: "teacher_profiles",
                      principalColumn: "user_id",
                      onDelete: ReferentialAction.Restrict);
          });

      migrationBuilder.CreateTable(
          name: "section_students",
          columns: table => new
          {
            class_id = table.Column<Guid>(type: "uuid", nullable: false),
            student_user_id = table.Column<Guid>(type: "uuid", nullable: false),
            section_id = table.Column<Guid>(type: "uuid", nullable: false)
          },
          constraints: table =>
          {
            table.PrimaryKey("pk_section_students", x => new { x.class_id, x.student_user_id });
            table.ForeignKey(
                      name: "fk_section_students_sections_section_id_class_id",
                      columns: x => new { x.section_id, x.class_id },
                      principalTable: "sections",
                      principalColumns: new[] { "id", "class_id" },
                      onDelete: ReferentialAction.Restrict);
            table.ForeignKey(
                      name: "fk_section_students_student_profiles_student_user_id",
                      column: x => x.student_user_id,
                      principalTable: "student_profiles",
                      principalColumn: "user_id",
                      onDelete: ReferentialAction.Restrict);
          });

      migrationBuilder.CreateTable(
          name: "routine_periods",
          columns: table => new
          {
            id = table.Column<Guid>(type: "uuid", nullable: false),
            section_id = table.Column<Guid>(type: "uuid", nullable: false),
            subject_id = table.Column<Guid>(type: "uuid", nullable: false),
            teacher_user_id = table.Column<Guid>(type: "uuid", nullable: false),
            day = table.Column<int>(type: "integer", nullable: false),
            starts_at = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
            ends_at = table.Column<TimeOnly>(type: "time without time zone", nullable: false)
          },
          constraints: table =>
          {
            table.PrimaryKey("pk_routine_periods", x => x.id);
            table.CheckConstraint("ck_routine_periods_time", "starts_at < ends_at");
            table.ForeignKey(
                      name: "fk_routine_periods_sections_section_id",
                      column: x => x.section_id,
                      principalTable: "sections",
                      principalColumn: "id",
                      onDelete: ReferentialAction.Restrict);
            table.ForeignKey(
                      name: "fk_routine_periods_subjects_subject_id",
                      column: x => x.subject_id,
                      principalTable: "subjects",
                      principalColumn: "id",
                      onDelete: ReferentialAction.Restrict);
            table.ForeignKey(
                      name: "fk_routine_periods_teacher_profiles_teacher_user_id",
                      column: x => x.teacher_user_id,
                      principalTable: "teacher_profiles",
                      principalColumn: "user_id",
                      onDelete: ReferentialAction.Restrict);
          });

      migrationBuilder.CreateIndex(
          name: "ix_routine_periods_section_id",
          table: "routine_periods",
          column: "section_id");

      migrationBuilder.CreateIndex(
          name: "ix_routine_periods_subject_id",
          table: "routine_periods",
          column: "subject_id");

      migrationBuilder.CreateIndex(
          name: "ix_routine_periods_teacher_user_id",
          table: "routine_periods",
          column: "teacher_user_id");

      migrationBuilder.CreateIndex(
          name: "ix_section_students_section_id_class_id",
          table: "section_students",
          columns: new[] { "section_id", "class_id" });

      migrationBuilder.CreateIndex(
          name: "ix_section_students_student_user_id",
          table: "section_students",
          column: "student_user_id");

      migrationBuilder.CreateIndex(
          name: "uq_sections_class_name",
          table: "sections",
          columns: new[] { "class_id", "name" },
          unique: true);

      migrationBuilder.CreateIndex(
          name: "ix_subjects_teacher_user_id",
          table: "subjects",
          column: "teacher_user_id");

      migrationBuilder.CreateIndex(
          name: "uq_subjects_class_name",
          table: "subjects",
          columns: new[] { "class_id", "name" },
          unique: true);

      // A section or a teacher cannot have two periods at the same time.
      migrationBuilder.Sql("""
                CREATE EXTENSION IF NOT EXISTS btree_gist;

                ALTER TABLE routine_periods ADD CONSTRAINT ex_routine_periods_section EXCLUDE USING gist (
                  section_id WITH =,
                  day WITH =,
                  int4range(extract(epoch FROM starts_at)::int, extract(epoch FROM ends_at)::int) WITH &&
                );

                ALTER TABLE routine_periods ADD CONSTRAINT ex_routine_periods_teacher EXCLUDE USING gist (
                  teacher_user_id WITH =,
                  day WITH =,
                  int4range(extract(epoch FROM starts_at)::int, extract(epoch FROM ends_at)::int) WITH &&
                );
                """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.DropTable(
          name: "routine_periods");

      migrationBuilder.DropTable(
          name: "section_students");

      migrationBuilder.DropTable(
          name: "subjects");

      migrationBuilder.DropTable(
          name: "sections");
    }
  }
}
