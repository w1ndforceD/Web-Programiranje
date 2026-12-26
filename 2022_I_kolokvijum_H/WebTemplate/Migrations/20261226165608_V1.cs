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
                name: "AutoriTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ime = table.Column<string>(type: "TEXT", nullable: false),
                    prezime = table.Column<string>(type: "TEXT", nullable: false),
                    datumRodjenja = table.Column<DateTime>(type: "TEXT", nullable: false),
                    godinaIzavanjaPrvogAlbuma = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AutoriTB", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "AlbumiTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    naziv = table.Column<string>(type: "TEXT", nullable: false),
                    godinaIzavanja = table.Column<int>(type: "INTEGER", nullable: false),
                    nazivKuceIzdavanja = table.Column<string>(type: "TEXT", nullable: false),
                    autorID = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlbumiTB", x => x.ID);
                    table.ForeignKey(
                        name: "FK_AlbumiTB_AutoriTB_autorID",
                        column: x => x.autorID,
                        principalTable: "AutoriTB",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "NumereTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    naziv = table.Column<string>(type: "TEXT", nullable: false),
                    trajanjeUMinutima = table.Column<decimal>(type: "TEXT", nullable: false),
                    zanr = table.Column<string>(type: "TEXT", nullable: false),
                    brojUcesnikaUIzvodjenju = table.Column<int>(type: "INTEGER", nullable: false),
                    albumID = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NumereTB", x => x.ID);
                    table.ForeignKey(
                        name: "FK_NumereTB_AlbumiTB_albumID",
                        column: x => x.albumID,
                        principalTable: "AlbumiTB",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AlbumiTB_autorID",
                table: "AlbumiTB",
                column: "autorID");

            migrationBuilder.CreateIndex(
                name: "IX_NumereTB_albumID",
                table: "NumereTB",
                column: "albumID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NumereTB");

            migrationBuilder.DropTable(
                name: "AlbumiTB");

            migrationBuilder.DropTable(
                name: "AutoriTB");
        }
    }
}
