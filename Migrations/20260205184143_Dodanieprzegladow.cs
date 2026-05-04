using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FleetApp1.Migrations
{
    /// <inheritdoc />
    public partial class Dodanieprzegladow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Przeglady",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DataPrzegladu = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Opis = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Koszt = table.Column<decimal>(type: "decimal(18, 2)", nullable: false),
                    PojazdId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Przeglady", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Przeglady_Pojazdy_PojazdId",
                        column: x => x.PojazdId,
                        principalTable: "Pojazdy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Przeglady_PojazdId",
                table: "Przeglady",
                column: "PojazdId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Przeglady");
        }
    }
}
