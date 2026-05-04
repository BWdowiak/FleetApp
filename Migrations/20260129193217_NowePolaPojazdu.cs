using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FleetApp1.Migrations
{
    /// <inheritdoc />
    public partial class NowePolaPojazdu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Cena",
                table: "Pojazdy",
                type: "decimal(18, 2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "TEXT");

            migrationBuilder.AddColumn<string>(
                name: "Kolor",
                table: "Pojazdy",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Marka",
                table: "Pojazdy",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Przebieg",
                table: "Pojazdy",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "Spalanie",
                table: "Pojazdy",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "Typ",
                table: "Pojazdy",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Kolor",
                table: "Pojazdy");

            migrationBuilder.DropColumn(
                name: "Marka",
                table: "Pojazdy");

            migrationBuilder.DropColumn(
                name: "Przebieg",
                table: "Pojazdy");

            migrationBuilder.DropColumn(
                name: "Spalanie",
                table: "Pojazdy");

            migrationBuilder.DropColumn(
                name: "Typ",
                table: "Pojazdy");

            migrationBuilder.AlterColumn<decimal>(
                name: "Cena",
                table: "Pojazdy",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18, 2)");
        }
    }
}
