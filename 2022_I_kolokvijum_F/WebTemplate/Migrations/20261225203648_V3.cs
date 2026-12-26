using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebTemplate.Migrations
{
    /// <inheritdoc />
    public partial class V3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KuvarTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ime = table.Column<string>(type: "TEXT", nullable: false),
                    prezime = table.Column<string>(type: "TEXT", nullable: false),
                    datumRodjenja = table.Column<DateTime>(type: "TEXT", nullable: false),
                    strucnaSprema = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KuvarTB", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "RestoranTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    nazivRestorana = table.Column<string>(type: "TEXT", nullable: false),
                    maksimalanBrojGostiju = table.Column<int>(type: "INTEGER", nullable: false),
                    maksimalanBrKuvara = table.Column<int>(type: "INTEGER", nullable: false),
                    brojTelefona = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RestoranTB", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "ZaposlenjeTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    datumZaposlenja = table.Column<DateTime>(type: "TEXT", nullable: false),
                    plata = table.Column<decimal>(type: "TEXT", nullable: false),
                    pozicija = table.Column<string>(type: "TEXT", nullable: false),
                    kuvarID = table.Column<int>(type: "INTEGER", nullable: true),
                    restoranID = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ZaposlenjeTB", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ZaposlenjeTB_KuvarTB_kuvarID",
                        column: x => x.kuvarID,
                        principalTable: "KuvarTB",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_ZaposlenjeTB_RestoranTB_restoranID",
                        column: x => x.restoranID,
                        principalTable: "RestoranTB",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ZaposlenjeTB_kuvarID",
                table: "ZaposlenjeTB",
                column: "kuvarID");

            migrationBuilder.CreateIndex(
                name: "IX_ZaposlenjeTB_restoranID",
                table: "ZaposlenjeTB",
                column: "restoranID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ZaposlenjeTB");

            migrationBuilder.DropTable(
                name: "KuvarTB");

            migrationBuilder.DropTable(
                name: "RestoranTB");
        }
    }
}
