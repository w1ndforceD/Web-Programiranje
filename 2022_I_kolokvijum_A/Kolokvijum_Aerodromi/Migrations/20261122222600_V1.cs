using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kolokvijum_Aerodromi.Migrations
{
    /// <inheritdoc />
    public partial class V1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Aerodromi",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", nullable: false),
                    Kod = table.Column<string>(type: "TEXT", maxLength: 3, nullable: false),
                    Lokacija = table.Column<string>(type: "TEXT", nullable: false),
                    KapacitetMogucihLetelica = table.Column<int>(type: "INTEGER", nullable: false),
                    KapacitetPutnika = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Aerodromi", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Letelice",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", nullable: false),
                    BrojPutnika = table.Column<int>(type: "INTEGER", nullable: false),
                    BrojClanaPosade = table.Column<int>(type: "INTEGER", nullable: false),
                    BrojMotora = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Letelice", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Letovi",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", nullable: false),
                    BrojPutnika = table.Column<int>(type: "INTEGER", nullable: false),
                    DatumPoletanja = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DatumSletanja = table.Column<DateTime>(type: "TEXT", nullable: false),
                    PolazniAerodromID = table.Column<int>(type: "INTEGER", nullable: true),
                    OdredisniAerodromID = table.Column<int>(type: "INTEGER", nullable: true),
                    LetelicaID = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Letovi", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Letovi_Aerodromi_OdredisniAerodromID",
                        column: x => x.OdredisniAerodromID,
                        principalTable: "Aerodromi",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Letovi_Aerodromi_PolazniAerodromID",
                        column: x => x.PolazniAerodromID,
                        principalTable: "Aerodromi",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Letovi_Letelice_LetelicaID",
                        column: x => x.LetelicaID,
                        principalTable: "Letelice",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Letovi_LetelicaID",
                table: "Letovi",
                column: "LetelicaID");

            migrationBuilder.CreateIndex(
                name: "IX_Letovi_OdredisniAerodromID",
                table: "Letovi",
                column: "OdredisniAerodromID");

            migrationBuilder.CreateIndex(
                name: "IX_Letovi_PolazniAerodromID",
                table: "Letovi",
                column: "PolazniAerodromID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Letovi");

            migrationBuilder.DropTable(
                name: "Aerodromi");

            migrationBuilder.DropTable(
                name: "Letelice");
        }
    }
}
