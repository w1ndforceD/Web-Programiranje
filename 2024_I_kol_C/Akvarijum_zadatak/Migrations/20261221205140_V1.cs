using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Akvarijum_zadatak.Migrations
{
    /// <inheritdoc />
    public partial class V1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Rezervoari",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    JedinstvenaSifra = table.Column<string>(type: "TEXT", maxLength: 6, nullable: false),
                    Zapremina = table.Column<double>(type: "REAL", nullable: false),
                    Temperatura = table.Column<double>(type: "REAL", nullable: false),
                    DatumPoslednjegCiscenja = table.Column<DateTime>(type: "TEXT", nullable: false),
                    FrekvencijaCiscenja = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rezervoari", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Ribe",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", nullable: false),
                    masa = table.Column<double>(type: "REAL", nullable: false),
                    godine = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ribe", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Akvarijumi",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Datumdod = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Brojvrste = table.Column<int>(type: "INTEGER", nullable: false),
                    rezervoarID = table.Column<int>(type: "INTEGER", nullable: false),
                    ribaID = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Akvarijumi", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Akvarijumi_Rezervoari_rezervoarID",
                        column: x => x.rezervoarID,
                        principalTable: "Rezervoari",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Akvarijumi_Ribe_ribaID",
                        column: x => x.ribaID,
                        principalTable: "Ribe",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Akvarijumi_rezervoarID",
                table: "Akvarijumi",
                column: "rezervoarID");

            migrationBuilder.CreateIndex(
                name: "IX_Akvarijumi_ribaID",
                table: "Akvarijumi",
                column: "ribaID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Akvarijumi");

            migrationBuilder.DropTable(
                name: "Rezervoari");

            migrationBuilder.DropTable(
                name: "Ribe");
        }
    }
}
