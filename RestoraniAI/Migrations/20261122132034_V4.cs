using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestoraniAI.Migrations
{
    /// <inheritdoc />
    public partial class V4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Restorani_Gradovi_gradID",
                table: "Restorani");

            migrationBuilder.AlterColumn<int>(
                name: "gradID",
                table: "Restorani",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AddForeignKey(
                name: "FK_Restorani_Gradovi_gradID",
                table: "Restorani",
                column: "gradID",
                principalTable: "Gradovi",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Restorani_Gradovi_gradID",
                table: "Restorani");

            migrationBuilder.AlterColumn<int>(
                name: "gradID",
                table: "Restorani",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Restorani_Gradovi_gradID",
                table: "Restorani",
                column: "gradID",
                principalTable: "Gradovi",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
