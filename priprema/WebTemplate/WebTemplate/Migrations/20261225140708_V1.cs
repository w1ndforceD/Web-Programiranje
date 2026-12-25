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
                name: "materijaliTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    sifra = table.Column<string>(type: "TEXT", maxLength: 6, nullable: false),
                    naziv = table.Column<string>(type: "TEXT", nullable: false),
                    cena = table.Column<double>(type: "REAL", nullable: false),
                    Proizvodjac = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_materijaliTB", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "stovaristaTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ime = table.Column<string>(type: "TEXT", nullable: false),
                    AdresaS = table.Column<string>(type: "TEXT", nullable: false),
                    brojTelefona = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_stovaristaTB", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "materijaliNaStovaristuTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    datum = table.Column<DateTime>(type: "TEXT", nullable: false),
                    kolicina = table.Column<int>(type: "INTEGER", nullable: false),
                    materijalID = table.Column<int>(type: "INTEGER", nullable: true),
                    stovaristeID = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_materijaliNaStovaristuTB", x => x.ID);
                    table.ForeignKey(
                        name: "FK_materijaliNaStovaristuTB_materijaliTB_materijalID",
                        column: x => x.materijalID,
                        principalTable: "materijaliTB",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_materijaliNaStovaristuTB_stovaristaTB_stovaristeID",
                        column: x => x.stovaristeID,
                        principalTable: "stovaristaTB",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_materijaliNaStovaristuTB_materijalID",
                table: "materijaliNaStovaristuTB",
                column: "materijalID");

            migrationBuilder.CreateIndex(
                name: "IX_materijaliNaStovaristuTB_stovaristeID",
                table: "materijaliNaStovaristuTB",
                column: "stovaristeID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "materijaliNaStovaristuTB");

            migrationBuilder.DropTable(
                name: "materijaliTB");

            migrationBuilder.DropTable(
                name: "stovaristaTB");
        }
    }
}
