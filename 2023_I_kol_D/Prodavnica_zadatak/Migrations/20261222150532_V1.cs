using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Prodavnica_zadatak.Migrations
{
    /// <inheritdoc />
    public partial class V1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Prodavnica",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Adresa = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    BrojTelefona = table.Column<string>(type: "TEXT", maxLength: 11, nullable: true),
                    ImeZaduzenogLica = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prodavnica", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Proizvodi",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", nullable: false),
                    Indetifikator = table.Column<string>(type: "TEXT", maxLength: 13, nullable: false),
                    DatumProizvodnje = table.Column<DateTime>(type: "TEXT", nullable: false),
                    RokTrajanja = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proizvodi", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Magacin",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Cena = table.Column<double>(type: "REAL", nullable: false),
                    BrojDostupnih = table.Column<int>(type: "INTEGER", nullable: false),
                    ProdavnicaID = table.Column<int>(type: "INTEGER", nullable: true),
                    ProizvodID = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Magacin", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Magacin_Prodavnica_ProdavnicaID",
                        column: x => x.ProdavnicaID,
                        principalTable: "Prodavnica",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Magacin_Proizvodi_ProizvodID",
                        column: x => x.ProizvodID,
                        principalTable: "Proizvodi",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Magacin_ProdavnicaID",
                table: "Magacin",
                column: "ProdavnicaID");

            migrationBuilder.CreateIndex(
                name: "IX_Magacin_ProizvodID",
                table: "Magacin",
                column: "ProizvodID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Magacin");

            migrationBuilder.DropTable(
                name: "Prodavnica");

            migrationBuilder.DropTable(
                name: "Proizvodi");
        }
    }
}
