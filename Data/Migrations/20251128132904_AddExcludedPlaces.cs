using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantRoulette.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddExcludedPlaces : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ExcludedPlacesId",
                table: "Places",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ExcludedPlaces",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExcludedPlaces", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExcludedPlaces_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Places_ExcludedPlacesId",
                table: "Places",
                column: "ExcludedPlacesId");

            migrationBuilder.CreateIndex(
                name: "IX_ExcludedPlaces_UserId",
                table: "ExcludedPlaces",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Places_ExcludedPlaces_ExcludedPlacesId",
                table: "Places",
                column: "ExcludedPlacesId",
                principalTable: "ExcludedPlaces",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Places_ExcludedPlaces_ExcludedPlacesId",
                table: "Places");

            migrationBuilder.DropTable(
                name: "ExcludedPlaces");

            migrationBuilder.DropIndex(
                name: "IX_Places_ExcludedPlacesId",
                table: "Places");

            migrationBuilder.DropColumn(
                name: "ExcludedPlacesId",
                table: "Places");
        }
    }
}
