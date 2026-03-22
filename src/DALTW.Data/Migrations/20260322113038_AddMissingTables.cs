using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DALTW.Data.Migrations
{
    public partial class AddMissingTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. BlogCategories
            migrationBuilder.Sql(@"IF OBJECT_ID('BlogCategories', 'U') IS NULL 
                CREATE TABLE BlogCategories (
                    BlogCategoryId int IDENTITY(1,1) PRIMARY KEY,
                    CategoryName nvarchar(200) NOT NULL,
                    Slug nvarchar(255) NULL
                );");

            // 2. BlogPosts
            migrationBuilder.Sql(@"IF OBJECT_ID('BlogPosts', 'U') IS NULL 
                CREATE TABLE BlogPosts (
                    BlogPostId int IDENTITY(1,1) PRIMARY KEY,
                    BlogCategoryId int NULL,
                    Title nvarchar(300) NOT NULL,
                    Slug nvarchar(350) NULL,
                    Summary nvarchar(1000) NULL,
                    Content nvarchar(max) NULL,
                    ImageUrl nvarchar(500) NULL,
                    CreatedDate datetime2 NOT NULL DEFAULT GETDATE(),
                    IsActive bit NOT NULL DEFAULT 1,
                    ViewCount int NOT NULL DEFAULT 0,
                    CONSTRAINT FK_BlogPosts_BlogCategories FOREIGN KEY (BlogCategoryId) REFERENCES BlogCategories(BlogCategoryId)
                );");

            // 3. SystemSettings
            migrationBuilder.Sql(@"IF OBJECT_ID('SystemSettings', 'U') IS NULL 
                CREATE TABLE SystemSettings (
                    SettingId int IDENTITY(1,1) PRIMARY KEY,
                    SettingKey nvarchar(100) NOT NULL,
                    SettingValue nvarchar(max) NULL,
                    Description nvarchar(200) NULL,
                    [Group] nvarchar(max) NULL
                );");

            // 4. ProductAttributes
            migrationBuilder.Sql(@"IF OBJECT_ID('ProductAttributes', 'U') IS NULL 
                CREATE TABLE ProductAttributes (
                    AttributeId int IDENTITY(1,1) PRIMARY KEY,
                    AttributeName nvarchar(100) NOT NULL
                );");

            // 5. AttributeValues
            migrationBuilder.Sql(@"IF OBJECT_ID('AttributeValues', 'U') IS NULL 
                CREATE TABLE AttributeValues (
                    ValueId int IDENTITY(1,1) PRIMARY KEY,
                    AttributeId int NOT NULL,
                    Value nvarchar(100) NOT NULL,
                    CONSTRAINT FK_AttributeValues_ProductAttributes FOREIGN KEY (AttributeId) REFERENCES ProductAttributes(AttributeId)
                );");

            // 6. VariantUnits
            migrationBuilder.Sql(@"IF OBJECT_ID('VariantUnits', 'U') IS NULL 
                CREATE TABLE VariantUnits (
                    ConversionId int IDENTITY(1,1) PRIMARY KEY,
                    ProductVariantId int NOT NULL,
                    UnitId int NOT NULL,
                    QuantityInBase decimal(18,4) NOT NULL,
                    CONSTRAINT FK_VariantUnits_ProductVariants FOREIGN KEY (ProductVariantId) REFERENCES ProductVariants(ProductVariantId),
                    CONSTRAINT FK_VariantUnits_Units FOREIGN KEY (UnitId) REFERENCES Units(UnitId)
                );");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
