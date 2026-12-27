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
                name: "UstanovaTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    naziv = table.Column<string>(type: "TEXT", nullable: false),
                    adresa = table.Column<string>(type: "TEXT", nullable: false),
                    brojTelefona = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UstanovaTB", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "ZaposleniTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    maticniBR = table.Column<string>(type: "TEXT", maxLength: 13, nullable: false),
                    ime = table.Column<string>(type: "TEXT", nullable: false),
                    prezime = table.Column<string>(type: "TEXT", nullable: false),
                    datumRodjenja = table.Column<DateTime>(type: "TEXT", nullable: false),
                    brojTelefona = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ZaposleniTB", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "AngazovaniTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    brojUgovora = table.Column<int>(type: "INTEGER", nullable: false),
                    datumPotpisivanjeUgovora = table.Column<DateTime>(type: "TEXT", nullable: false),
                    zaposleniID = table.Column<int>(type: "INTEGER", nullable: true),
                    ustanovaID = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AngazovaniTB", x => x.ID);
                    table.ForeignKey(
                        name: "FK_AngazovaniTB_UstanovaTB_ustanovaID",
                        column: x => x.ustanovaID,
                        principalTable: "UstanovaTB",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_AngazovaniTB_ZaposleniTB_zaposleniID",
                        column: x => x.zaposleniID,
                        principalTable: "ZaposleniTB",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AngazovaniTB_ustanovaID",
                table: "AngazovaniTB",
                column: "ustanovaID");

            migrationBuilder.CreateIndex(
                name: "IX_AngazovaniTB_zaposleniID",
                table: "AngazovaniTB",
                column: "zaposleniID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AngazovaniTB");

            migrationBuilder.DropTable(
                name: "UstanovaTB");

            migrationBuilder.DropTable(
                name: "ZaposleniTB");
        }
    }
}
