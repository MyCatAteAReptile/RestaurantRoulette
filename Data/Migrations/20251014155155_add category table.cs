using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantRoulette.Data.Migrations
{
    /// <inheritdoc />
    public partial class addcategorytable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "Place");

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "Place",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Category",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Place_CategoryId",
                table: "Place",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Place_Category_CategoryId",
                table: "Place",
                column: "CategoryId",
                principalTable: "Category",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Place_Category_CategoryId",
                table: "Place");

            migrationBuilder.DropTable(
                name: "Category");

            migrationBuilder.DropIndex(
                name: "IX_Place_CategoryId",
                table: "Place");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Place");

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Place",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
