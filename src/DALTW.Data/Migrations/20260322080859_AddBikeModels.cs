using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DALTW.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddBikeModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BikeModelId",
                table: "Products",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BikeModels",
                columns: table => new
                {
                    BikeModelId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BrandName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ModelName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BikeModels", x => x.BikeModelId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_BikeModelId",
                table: "Products",
                column: "BikeModelId");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_BikeModels_BikeModelId",
                table: "Products",
                column: "BikeModelId",
                principalTable: "BikeModels",
                principalColumn: "BikeModelId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_BikeModels_BikeModelId",
                table: "Products");

            migrationBuilder.DropTable(
                name: "BikeModels");

            migrationBuilder.DropIndex(
                name: "IX_Products_BikeModelId",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "BikeModelId",
                table: "Products");
        }
    }
}
