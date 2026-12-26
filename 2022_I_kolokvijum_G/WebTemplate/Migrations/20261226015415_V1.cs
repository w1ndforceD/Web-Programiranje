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
                name: "NekretnineTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    tip = table.Column<string>(type: "TEXT", nullable: false),
                    lokacija = table.Column<string>(type: "TEXT", nullable: false),
                    brojPredhodnihVlasnika = table.Column<int>(type: "INTEGER", nullable: false),
                    vrednost = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NekretnineTB", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "VlasnikTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ime = table.Column<string>(type: "TEXT", nullable: false),
                    prezime = table.Column<string>(type: "TEXT", nullable: false),
                    datumRodjenja = table.Column<DateTime>(type: "TEXT", nullable: false),
                    mestoRodjenja = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VlasnikTB", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "PosedujeTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    datumKupovine = table.Column<DateTime>(type: "TEXT", nullable: false),
                    brojUgovora = table.Column<int>(type: "INTEGER", nullable: false),
                    isplacenaVrednost = table.Column<double>(type: "REAL", nullable: false),
                    vlasnikID = table.Column<int>(type: "INTEGER", nullable: true),
                    nekretninaID = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PosedujeTB", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PosedujeTB_NekretnineTB_nekretninaID",
                        column: x => x.nekretninaID,
                        principalTable: "NekretnineTB",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_PosedujeTB_VlasnikTB_vlasnikID",
                        column: x => x.vlasnikID,
                        principalTable: "VlasnikTB",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PosedujeTB_nekretninaID",
                table: "PosedujeTB",
                column: "nekretninaID");

            migrationBuilder.CreateIndex(
                name: "IX_PosedujeTB_vlasnikID",
                table: "PosedujeTB",
                column: "vlasnikID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PosedujeTB");

            migrationBuilder.DropTable(
                name: "NekretnineTB");

            migrationBuilder.DropTable(
                name: "VlasnikTB");
        }
    }
}
