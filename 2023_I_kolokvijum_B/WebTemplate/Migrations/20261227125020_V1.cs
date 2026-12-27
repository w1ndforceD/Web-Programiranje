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
                name: "FakultetiTB",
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
                    table.PrimaryKey("PK_FakultetiTB", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Studenti",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    brojIneksa = table.Column<int>(type: "INTEGER", nullable: false),
                    ime = table.Column<string>(type: "TEXT", nullable: false),
                    prezime = table.Column<string>(type: "TEXT", nullable: false),
                    godinaRodjenja = table.Column<int>(type: "INTEGER", nullable: false),
                    predhodnoZavrsenaSkola = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Studenti", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "UpisiTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    naziv = table.Column<string>(type: "TEXT", nullable: false),
                    datumUpisivanja = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ESPBkadaJeUpsao = table.Column<int>(type: "INTEGER", nullable: false),
                    studentID = table.Column<int>(type: "INTEGER", nullable: true),
                    fakultetID = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UpisiTB", x => x.ID);
                    table.ForeignKey(
                        name: "FK_UpisiTB_FakultetiTB_fakultetID",
                        column: x => x.fakultetID,
                        principalTable: "FakultetiTB",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_UpisiTB_Studenti_studentID",
                        column: x => x.studentID,
                        principalTable: "Studenti",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_UpisiTB_fakultetID",
                table: "UpisiTB",
                column: "fakultetID");

            migrationBuilder.CreateIndex(
                name: "IX_UpisiTB_studentID",
                table: "UpisiTB",
                column: "studentID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UpisiTB");

            migrationBuilder.DropTable(
                name: "FakultetiTB");

            migrationBuilder.DropTable(
                name: "Studenti");
        }
    }
}
