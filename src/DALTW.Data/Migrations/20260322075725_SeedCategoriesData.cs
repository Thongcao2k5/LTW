using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DALTW.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedCategoriesData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "DiscountPercentage",
                table: "Promotions",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)",
                oldPrecision: 5,
                oldScale: 2);

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "DisplayOrder", "IsActive", "ParentId", "Slug" },
                values: new object[,]
                {
                    { 1, "Hệ thống truyền động", 1, true, null, "he-thong-truyen-dong" },
                    { 2, "Phụ tùng thay thế", 2, true, null, "phu-tung-thay-the" },
                    { 3, "Dầu nhớt & Phụ gia", 3, true, null, "dau-nhot-phu-gia" },
                    { 4, "Bánh & Niềng xe", 4, true, null, "banh-nieng-xe" },
                    { 5, "Dòng xe đặc biệt", 5, true, null, "dong-xe-dac-biet" },
                    { 11, "Bộ nồi xe tay ga", 1, true, 1, "bo-noi" },
                    { 12, "Nhông - Sên - Dĩa", 2, true, 1, "nhong-sen-dia" },
                    { 13, "Dây curoa truyền động", 3, true, 1, "day-dai" },
                    { 21, "Căm xe máy", 1, true, 2, "cam-xe" },
                    { 22, "Bình điện (Acquy)", 2, true, 2, "binh-dien" },
                    { 23, "Lọc gió chuyên dụng", 3, true, 2, "loc-gio" },
                    { 24, "Bố thắng - Má phanh", 4, true, 2, "bo-thang" },
                    { 31, "Nhớt xe tay ga", 1, true, 3, "nhot-xe-ga" },
                    { 32, "Nhớt xe số / Côn tay", 2, true, 3, "nhot-xe-so" },
                    { 33, "Phụ gia chăm sóc máy", 3, true, 3, "phu-gia" },
                    { 41, "Vỏ xe (Lốp xe)", 1, true, 4, "vo-xe" },
                    { 42, "Niềng xe các loại", 2, true, 4, "nieng-xe" },
                    { 43, "Dây cáp thắng/ga", 3, true, 4, "day-cap" },
                    { 51, "Xe phân khối nhỏ", 1, true, 5, "pkn" },
                    { 52, "PHÂN KHỐI LỚN (PKL)", 2, true, 5, "pkl" },
                    { 53, "Phụ tùng xe cổ", 3, true, 5, "xe-co" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5);

            migrationBuilder.AlterColumn<decimal>(
                name: "DiscountPercentage",
                table: "Promotions",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");
        }
    }
}
