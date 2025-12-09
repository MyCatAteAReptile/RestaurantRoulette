using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantRoulette.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPlaceIdInPlannedVisitPK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_PlannedVisits",
                table: "PlannedVisits");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PlannedVisits",
                table: "PlannedVisits",
                columns: new[] { "UserId", "PlaceId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_PlannedVisits",
                table: "PlannedVisits");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PlannedVisits",
                table: "PlannedVisits",
                column: "UserId");
        }
    }
}
