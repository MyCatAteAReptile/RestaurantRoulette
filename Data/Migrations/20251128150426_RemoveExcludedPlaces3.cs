using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantRoulette.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveExcludedPlaces3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.DropIndex(
                name: "IX_Places_ExcludedPlacesId",
                table: "Places");

            migrationBuilder.DropColumn(
                name: "ExcludedPlacesId",
                table: "Places");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
