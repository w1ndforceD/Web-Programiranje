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
                name: "FK_Racun_BankeTB_bankaID",
                table: "Racun");

            migrationBuilder.DropForeignKey(
                name: "FK_Racun_Klijent_klijentID",
                table: "Racun");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Racun",
                table: "Racun");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Klijent",
                table: "Klijent");

            migrationBuilder.RenameTable(
                name: "Racun",
                newName: "RacunTB");

            migrationBuilder.RenameTable(
                name: "Klijent",
                newName: "KlijentTB");

            migrationBuilder.RenameIndex(
                name: "IX_Racun_klijentID",
                table: "RacunTB",
                newName: "IX_RacunTB_klijentID");

            migrationBuilder.RenameIndex(
                name: "IX_Racun_bankaID",
                table: "RacunTB",
                newName: "IX_RacunTB_bankaID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RacunTB",
                table: "RacunTB",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_KlijentTB",
                table: "KlijentTB",
                column: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_RacunTB_BankeTB_bankaID",
                table: "RacunTB",
                column: "bankaID",
                principalTable: "BankeTB",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_RacunTB_KlijentTB_klijentID",
                table: "RacunTB",
                column: "klijentID",
                principalTable: "KlijentTB",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RacunTB_BankeTB_bankaID",
                table: "RacunTB");

            migrationBuilder.DropForeignKey(
                name: "FK_RacunTB_KlijentTB_klijentID",
                table: "RacunTB");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RacunTB",
                table: "RacunTB");

            migrationBuilder.DropPrimaryKey(
                name: "PK_KlijentTB",
                table: "KlijentTB");

            migrationBuilder.RenameTable(
                name: "RacunTB",
                newName: "Racun");

            migrationBuilder.RenameTable(
                name: "KlijentTB",
                newName: "Klijent");

            migrationBuilder.RenameIndex(
                name: "IX_RacunTB_klijentID",
                table: "Racun",
                newName: "IX_Racun_klijentID");

            migrationBuilder.RenameIndex(
                name: "IX_RacunTB_bankaID",
                table: "Racun",
                newName: "IX_Racun_bankaID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Racun",
                table: "Racun",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Klijent",
                table: "Klijent",
                column: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Racun_BankeTB_bankaID",
                table: "Racun",
                column: "bankaID",
                principalTable: "BankeTB",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Racun_Klijent_klijentID",
                table: "Racun",
                column: "klijentID",
                principalTable: "Klijent",
                principalColumn: "ID");
        }
    }
}
