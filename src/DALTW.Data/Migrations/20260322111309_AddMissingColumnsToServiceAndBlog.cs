using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DALTW.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMissingColumnsToServiceAndBlog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Bổ sung các cột thiếu cho bảng Services
            migrationBuilder.Sql("IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Services') AND name = 'IsActive') ALTER TABLE Services ADD IsActive bit NOT NULL DEFAULT 1;");
            migrationBuilder.Sql("IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Services') AND name = 'ImageUrl') ALTER TABLE Services ADD ImageUrl nvarchar(500) NULL;");
            migrationBuilder.Sql("IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Services') AND name = 'CategoryName') ALTER TABLE Services ADD CategoryName nvarchar(100) NULL;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Không cần xóa cột khi down để đảm bảo an toàn dữ liệu
        }
    }
}
