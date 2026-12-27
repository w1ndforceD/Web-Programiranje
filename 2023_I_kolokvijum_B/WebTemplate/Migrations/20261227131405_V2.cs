using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebTemplate.Migrations
{
    /// <inheritdoc />
    public partial class V2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UpisiTB_Studenti_studentID",
                table: "UpisiTB");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Studenti",
                table: "Studenti");

            migrationBuilder.RenameTable(
                name: "Studenti",
                newName: "StudentiTB");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentiTB",
                table: "StudentiTB",
                column: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_UpisiTB_StudentiTB_studentID",
                table: "UpisiTB",
                column: "studentID",
                principalTable: "StudentiTB",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UpisiTB_StudentiTB_studentID",
                table: "UpisiTB");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentiTB",
                table: "StudentiTB");

            migrationBuilder.RenameTable(
                name: "StudentiTB",
                newName: "Studenti");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Studenti",
                table: "Studenti",
                column: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_UpisiTB_Studenti_studentID",
                table: "UpisiTB",
                column: "studentID",
                principalTable: "Studenti",
                principalColumn: "ID");
        }
    }
}
