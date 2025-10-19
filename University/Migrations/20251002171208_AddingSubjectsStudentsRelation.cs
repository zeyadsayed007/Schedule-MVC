using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace University.Migrations
{
    /// <inheritdoc />
    public partial class AddingSubjectsStudentsRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Department",
                table: "students",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "SubjectId",
                table: "students",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_students_SubjectId",
                table: "students",
                column: "SubjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_students_Subjects_SubjectId",
                table: "students",
                column: "SubjectId",
                principalTable: "Subjects",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_students_Subjects_SubjectId",
                table: "students");

            migrationBuilder.DropIndex(
                name: "IX_students_SubjectId",
                table: "students");

            migrationBuilder.DropColumn(
                name: "Department",
                table: "students");

            migrationBuilder.DropColumn(
                name: "SubjectId",
                table: "students");
        }
    }
}
