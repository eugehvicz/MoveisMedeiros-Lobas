using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MoveisMedeiros.Api.Migrations
{
    /// <inheritdoc />
    public partial class CorrecaoInspeao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FurnitureId",
                table: "Inspecoes");

            migrationBuilder.DropColumn(
                name: "InspecaoKey",
                table: "Inspecoes");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Inspecoes");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FurnitureId",
                table: "Inspecoes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InspecaoKey",
                table: "Inspecoes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Inspecoes",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
