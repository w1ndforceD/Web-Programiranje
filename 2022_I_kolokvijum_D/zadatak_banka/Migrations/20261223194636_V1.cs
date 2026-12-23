using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebTemplate.Migrations
{
    /// <inheritdoc />
    public partial class V1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BankeTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    naziv = table.Column<string>(type: "TEXT", nullable: false),
                    lokacija = table.Column<string>(type: "TEXT", nullable: false),
                    brojTelefona = table.Column<int>(type: "INTEGER", nullable: false),
                    brojZaposlenih = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BankeTB", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Klijent",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ime = table.Column<string>(type: "TEXT", nullable: false),
                    Prezime = table.Column<string>(type: "TEXT", nullable: false),
                    DatumRodjenja = table.Column<DateTime>(type: "TEXT", nullable: false),
                    brojTelefona = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Klijent", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Racun",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DatumOtvaranjaRacuna = table.Column<DateTime>(type: "TEXT", nullable: false),
                    brojRacuna = table.Column<decimal>(type: "TEXT", nullable: false),
                    StanjeNaRacunu = table.Column<decimal>(type: "TEXT", nullable: false),
                    klijentID = table.Column<int>(type: "INTEGER", nullable: true),
                    bankaID = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Racun", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Racun_BankeTB_bankaID",
                        column: x => x.bankaID,
                        principalTable: "BankeTB",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Racun_Klijent_klijentID",
                        column: x => x.klijentID,
                        principalTable: "Klijent",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Racun_bankaID",
                table: "Racun",
                column: "bankaID");

            migrationBuilder.CreateIndex(
                name: "IX_Racun_klijentID",
                table: "Racun",
                column: "klijentID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Racun");

            migrationBuilder.DropTable(
                name: "BankeTB");

            migrationBuilder.DropTable(
                name: "Klijent");
        }
    }
}
