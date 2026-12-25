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
                name: "GradoviTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    naziv = table.Column<string>(type: "TEXT", nullable: false),
                    lokacija = table.Column<string>(type: "TEXT", nullable: false),
                    brojKoloseka = table.Column<int>(type: "INTEGER", nullable: false),
                    brojStanovnika = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GradoviTB", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "VozoviTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    maxKapacitetPutnika = table.Column<int>(type: "INTEGER", nullable: false),
                    datumProizvodnje = table.Column<DateTime>(type: "TEXT", nullable: false),
                    maxBrzinaU_kmh = table.Column<int>(type: "INTEGER", nullable: false),
                    tezinaUTonama = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VozoviTB", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "SaobracaTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    brojPutnika = table.Column<int>(type: "INTEGER", nullable: false),
                    cenaKarte = table.Column<decimal>(type: "TEXT", nullable: false),
                    datumKadaJeSaobracao = table.Column<DateTime>(type: "TEXT", nullable: false),
                    PolazniGradID = table.Column<int>(type: "INTEGER", nullable: true),
                    OdredisniGradID = table.Column<int>(type: "INTEGER", nullable: true),
                    vozID = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaobracaTB", x => x.ID);
                    table.ForeignKey(
                        name: "FK_SaobracaTB_GradoviTB_OdredisniGradID",
                        column: x => x.OdredisniGradID,
                        principalTable: "GradoviTB",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_SaobracaTB_GradoviTB_PolazniGradID",
                        column: x => x.PolazniGradID,
                        principalTable: "GradoviTB",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_SaobracaTB_VozoviTB_vozID",
                        column: x => x.vozID,
                        principalTable: "VozoviTB",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_SaobracaTB_OdredisniGradID",
                table: "SaobracaTB",
                column: "OdredisniGradID");

            migrationBuilder.CreateIndex(
                name: "IX_SaobracaTB_PolazniGradID",
                table: "SaobracaTB",
                column: "PolazniGradID");

            migrationBuilder.CreateIndex(
                name: "IX_SaobracaTB_vozID",
                table: "SaobracaTB",
                column: "vozID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SaobracaTB");

            migrationBuilder.DropTable(
                name: "GradoviTB");

            migrationBuilder.DropTable(
                name: "VozoviTB");
        }
    }
}
