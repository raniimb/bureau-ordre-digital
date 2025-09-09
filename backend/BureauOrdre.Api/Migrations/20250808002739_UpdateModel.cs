using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BureauOrdre.Api.Migrations
{
    /// <inheritdoc />
    public partial class UpdateModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Contenu",
                table: "Courriers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DestinataireAdresse",
                table: "Courriers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DestinataireService",
                table: "Courriers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DestinataireVille",
                table: "Courriers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "EstUrgent",
                table: "Courriers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "NumeroSuivi",
                table: "Courriers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "Courriers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Contenu",
                table: "Courriers");

            migrationBuilder.DropColumn(
                name: "DestinataireAdresse",
                table: "Courriers");

            migrationBuilder.DropColumn(
                name: "DestinataireService",
                table: "Courriers");

            migrationBuilder.DropColumn(
                name: "DestinataireVille",
                table: "Courriers");

            migrationBuilder.DropColumn(
                name: "EstUrgent",
                table: "Courriers");

            migrationBuilder.DropColumn(
                name: "NumeroSuivi",
                table: "Courriers");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Courriers");
        }
    }
}
