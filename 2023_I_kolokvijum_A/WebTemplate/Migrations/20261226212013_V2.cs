using System;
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
            migrationBuilder.CreateTable(
                name: "AutoriTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ime = table.Column<string>(type: "TEXT", nullable: false),
                    prezime = table.Column<string>(type: "TEXT", nullable: false),
                    datumRodjenja = table.Column<DateTime>(type: "TEXT", nullable: false),
                    pol = table.Column<char>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AutoriTB", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "IzdavackeKuceTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    nazivKuce = table.Column<string>(type: "TEXT", nullable: false),
                    drzava = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IzdavackeKuceTB", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "KnjigeTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    naslov = table.Column<string>(type: "TEXT", nullable: false),
                    datumObjavljivanja = table.Column<DateTime>(type: "TEXT", nullable: false),
                    brojStranica = table.Column<int>(type: "INTEGER", nullable: false),
                    zanr = table.Column<string>(type: "TEXT", nullable: false),
                    ISBN = table.Column<string>(type: "TEXT", maxLength: 13, nullable: false),
                    autorID = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KnjigeTB", x => x.ID);
                    table.ForeignKey(
                        name: "FK_KnjigeTB_AutoriTB_autorID",
                        column: x => x.autorID,
                        principalTable: "AutoriTB",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "UgovoriTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    datumPotpisivanje = table.Column<DateTime>(type: "TEXT", nullable: false),
                    brojUgovora = table.Column<int>(type: "INTEGER", nullable: false),
                    autorID = table.Column<int>(type: "INTEGER", nullable: true),
                    izdavackaKucaID = table.Column<int>(type: "INTEGER", nullable: true),
                    knjigaID = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UgovoriTB", x => x.ID);
                    table.ForeignKey(
                        name: "FK_UgovoriTB_AutoriTB_autorID",
                        column: x => x.autorID,
                        principalTable: "AutoriTB",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_UgovoriTB_IzdavackeKuceTB_izdavackaKucaID",
                        column: x => x.izdavackaKucaID,
                        principalTable: "IzdavackeKuceTB",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_UgovoriTB_KnjigeTB_knjigaID",
                        column: x => x.knjigaID,
                        principalTable: "KnjigeTB",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_KnjigeTB_autorID",
                table: "KnjigeTB",
                column: "autorID");

            migrationBuilder.CreateIndex(
                name: "IX_UgovoriTB_autorID",
                table: "UgovoriTB",
                column: "autorID");

            migrationBuilder.CreateIndex(
                name: "IX_UgovoriTB_izdavackaKucaID",
                table: "UgovoriTB",
                column: "izdavackaKucaID");

            migrationBuilder.CreateIndex(
                name: "IX_UgovoriTB_knjigaID",
                table: "UgovoriTB",
                column: "knjigaID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UgovoriTB");

            migrationBuilder.DropTable(
                name: "IzdavackeKuceTB");

            migrationBuilder.DropTable(
                name: "KnjigeTB");

            migrationBuilder.DropTable(
                name: "AutoriTB");
        }
    }
}
