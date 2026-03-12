using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KarnelTravel.Data.Migrations
{
    /// <inheritdoc />
    public partial class NewUpdateBooking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_TravelInfos_TravelInfoId",
                table: "Bookings");

            migrationBuilder.RenameColumn(
                name: "TravelInfoId",
                table: "Bookings",
                newName: "TravelPackageId");

            migrationBuilder.RenameIndex(
                name: "IX_Bookings_TravelInfoId",
                table: "Bookings",
                newName: "IX_Bookings_TravelPackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_TravelPackages_TravelPackageId",
                table: "Bookings",
                column: "TravelPackageId",
                principalTable: "TravelPackages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_TravelPackages_TravelPackageId",
                table: "Bookings");

            migrationBuilder.RenameColumn(
                name: "TravelPackageId",
                table: "Bookings",
                newName: "TravelInfoId");

            migrationBuilder.RenameIndex(
                name: "IX_Bookings_TravelPackageId",
                table: "Bookings",
                newName: "IX_Bookings_TravelInfoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_TravelInfos_TravelInfoId",
                table: "Bookings",
                column: "TravelInfoId",
                principalTable: "TravelInfos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
