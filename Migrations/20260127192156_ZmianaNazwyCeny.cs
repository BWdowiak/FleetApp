using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FleetApp1.Migrations
{
    /// <inheritdoc />
    public partial class ZmianaNazwyCeny : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CenaZakupu",
                table: "Pojazdy",
                newName: "Cena");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Cena",
                table: "Pojazdy",
                newName: "CenaZakupu");
        }
    }
}
