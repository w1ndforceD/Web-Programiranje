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
                name: "KnjigaTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    naslov = table.Column<string>(type: "TEXT", nullable: false),
                    datumIzdavanja = table.Column<DateTime>(type: "TEXT", nullable: false),
                    autor = table.Column<string>(type: "TEXT", nullable: false),
                    zanr = table.Column<string>(type: "TEXT", nullable: false),
                    brojDostupnih = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KnjigaTB", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "KorisnikTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    indetifikatorBib = table.Column<string>(type: "TEXT", nullable: false),
                    ime = table.Column<string>(type: "TEXT", nullable: false),
                    prezime = table.Column<string>(type: "TEXT", nullable: false),
                    datumRodjenja = table.Column<DateTime>(type: "TEXT", nullable: false),
                    pol = table.Column<char>(type: "TEXT", nullable: false),
                    brojIznajmljenihKnjiga = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KorisnikTB", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "IznajmljivanjeTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    datumIznajmljivanja = table.Column<DateTime>(type: "TEXT", nullable: false),
                    rokVracanja = table.Column<int>(type: "INTEGER", nullable: false),
                    korisnikID = table.Column<int>(type: "INTEGER", nullable: true),
                    knjigaID = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IznajmljivanjeTB", x => x.ID);
                    table.ForeignKey(
                        name: "FK_IznajmljivanjeTB_KnjigaTB_knjigaID",
                        column: x => x.knjigaID,
                        principalTable: "KnjigaTB",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_IznajmljivanjeTB_KorisnikTB_korisnikID",
                        column: x => x.korisnikID,
                        principalTable: "KorisnikTB",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_IznajmljivanjeTB_knjigaID",
                table: "IznajmljivanjeTB",
                column: "knjigaID");

            migrationBuilder.CreateIndex(
                name: "IX_IznajmljivanjeTB_korisnikID",
                table: "IznajmljivanjeTB",
                column: "korisnikID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IznajmljivanjeTB");

            migrationBuilder.DropTable(
                name: "KnjigaTB");

            migrationBuilder.DropTable(
                name: "KorisnikTB");
        }
    }
}
