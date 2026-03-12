using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KarnelTravel.Data.Migrations
{
    /// <inheritdoc />
    public partial class TravelInfoUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Destination",
                table: "TravelInfos");

            migrationBuilder.DropColumn(
                name: "Source",
                table: "TravelInfos");

            migrationBuilder.DropColumn(
                name: "TransportType",
                table: "TravelInfos");

            migrationBuilder.RenameColumn(
                name: "TravelTime",
                table: "TravelInfos",
                newName: "Title");

            migrationBuilder.AlterColumn<decimal>(
                name: "Cost",
                table: "TravelInfos",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "TravelInfos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "TravelInfos",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "TravelInfos");

            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "TravelInfos");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "TravelInfos",
                newName: "TravelTime");

            migrationBuilder.AlterColumn<decimal>(
                name: "Cost",
                table: "TravelInfos",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Destination",
                table: "TravelInfos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Source",
                table: "TravelInfos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TransportType",
                table: "TravelInfos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
