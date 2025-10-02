using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KrizicKruzicApi.Migrations
{
    /// <inheritdoc />
    public partial class PocetnaMigracija : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Korisnici",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    KorisnickoIme = table.Column<string>(type: "TEXT", nullable: false),
                    LozinkaHash = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Korisnici", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Igre",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PrviIgracId = table.Column<int>(type: "INTEGER", nullable: false),
                    DrugiIgracId = table.Column<int>(type: "INTEGER", nullable: true),
                    Ploca = table.Column<string>(type: "TEXT", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    PobjednikId = table.Column<int>(type: "INTEGER", nullable: true),
                    VrijemePocetka = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Igre", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Igre_Korisnici_DrugiIgracId",
                        column: x => x.DrugiIgracId,
                        principalTable: "Korisnici",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Igre_Korisnici_PobjednikId",
                        column: x => x.PobjednikId,
                        principalTable: "Korisnici",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Igre_Korisnici_PrviIgracId",
                        column: x => x.PrviIgracId,
                        principalTable: "Korisnici",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Potezi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    IgraId = table.Column<int>(type: "INTEGER", nullable: false),
                    IgracId = table.Column<int>(type: "INTEGER", nullable: false),
                    Pozicija = table.Column<int>(type: "INTEGER", nullable: false),
                    Znak = table.Column<string>(type: "TEXT", nullable: false),
                    Vrijeme = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Potezi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Potezi_Igre_IgraId",
                        column: x => x.IgraId,
                        principalTable: "Igre",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Potezi_Korisnici_IgracId",
                        column: x => x.IgracId,
                        principalTable: "Korisnici",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Igre_DrugiIgracId",
                table: "Igre",
                column: "DrugiIgracId");

            migrationBuilder.CreateIndex(
                name: "IX_Igre_PobjednikId",
                table: "Igre",
                column: "PobjednikId");

            migrationBuilder.CreateIndex(
                name: "IX_Igre_PrviIgracId",
                table: "Igre",
                column: "PrviIgracId");

            migrationBuilder.CreateIndex(
                name: "IX_Potezi_IgracId",
                table: "Potezi",
                column: "IgracId");

            migrationBuilder.CreateIndex(
                name: "IX_Potezi_IgraId",
                table: "Potezi",
                column: "IgraId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Potezi");

            migrationBuilder.DropTable(
                name: "Igre");

            migrationBuilder.DropTable(
                name: "Korisnici");
        }
    }
}
