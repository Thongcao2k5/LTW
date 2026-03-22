using Microsoft.AspNetCore.Identity;
using DALTW.Data.Data;
using DALTW.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DALTW.Data.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(DALTWDbContext context, UserManager<IdentityUser> userManager = null, RoleManager<IdentityRole> roleManager = null)
        {
            // 0. Seed Roles and Admin User (New)
            if (roleManager != null && userManager != null)
            {
                if (!await roleManager.RoleExistsAsync("Admin"))
                {
                    await roleManager.CreateAsync(new IdentityRole("Admin"));
                    await roleManager.CreateAsync(new IdentityRole("Customer"));
                }

                var adminUser = await userManager.FindByEmailAsync("admin@DALTW.com");
                if (adminUser == null)
                {
                    var admin = new IdentityUser
                    {
                        UserName = "admin@DALTW.com",
                        Email = "admin@DALTW.com",
                        EmailConfirmed = true
                    };
                    var result = await userManager.CreateAsync(admin, "Admin123!");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(admin, "Admin");
                    }
                }
            }

            // 1. Seed Categories
            if (!context.Categories.Any())
            {
                var categories = new List<Category>
                {
                    // 1. Hệ thống truyền động
                    new Category { 
                        CategoryName = "Hệ thống truyền động", Slug = "he-thong-truyen-dong", DisplayOrder = 1, IsActive = true,
                        SubCategories = new List<Category> {
                            new Category { CategoryName = "Bộ nồi xe tay ga", Slug = "bo-noi", DisplayOrder = 1, IsActive = true },
                            new Category { CategoryName = "Nhông - Sên - Dĩa", Slug = "nhong-sen-dia", DisplayOrder = 2, IsActive = true },
                            new Category { CategoryName = "Dây curoa truyền động", Slug = "day-dai", DisplayOrder = 3, IsActive = true }
                        }
                    },
                    // 2. Phụ tùng thay thế
                    new Category { 
                        CategoryName = "Phụ tùng thay thế", Slug = "phu-tung-thay-the", DisplayOrder = 2, IsActive = true,
                        SubCategories = new List<Category> {
                            new Category { CategoryName = "Căm xe máy", Slug = "cam-xe", DisplayOrder = 1, IsActive = true },
                            new Category { CategoryName = "Bình điện (Acquy)", Slug = "binh-dien", DisplayOrder = 2, IsActive = true },
                            new Category { CategoryName = "Lọc gió chuyên dụng", Slug = "loc-gio", DisplayOrder = 3, IsActive = true },
                            new Category { CategoryName = "Bố thắng - Má phanh", Slug = "bo-thang", DisplayOrder = 4, IsActive = true }
                        }
                    },
                    // 3. Dầu nhớt & Phụ gia
                    new Category { 
                        CategoryName = "Dầu nhớt & Phụ gia", Slug = "dau-nhot-phu-gia", DisplayOrder = 3, IsActive = true,
                        SubCategories = new List<Category> {
                            new Category { CategoryName = "Nhớt xe tay ga", Slug = "nhot-xe-ga", DisplayOrder = 1, IsActive = true },
                            new Category { CategoryName = "Nhớt xe số / Côn tay", Slug = "nhot-xe-so", DisplayOrder = 2, IsActive = true },
                            new Category { CategoryName = "Phu gia chăm sóc máy", Slug = "phu-gia", DisplayOrder = 3, IsActive = true }
                        }
                    },
                    // 4. Bánh & Niềng xe
                    new Category { 
                        CategoryName = "Bánh & Niềng xe", Slug = "banh-nieng-xe", DisplayOrder = 4, IsActive = true,
                        SubCategories = new List<Category> {
                            new Category { CategoryName = "Vỏ xe (Lốp xe)", Slug = "vo-xe", DisplayOrder = 1, IsActive = true },
                            new Category { CategoryName = "Niềng xe các loại", Slug = "nieng-xe", DisplayOrder = 2, IsActive = true },
                            new Category { CategoryName = "Dây cáp thắng/ga", Slug = "day-cap", DisplayOrder = 3, IsActive = true }
                        }
                    },
                    // 5. Dòng xe đặc biệt
                    new Category { 
                        CategoryName = "Dòng xe đặc biệt", Slug = "dong-xe-dac-biet", DisplayOrder = 5, IsActive = true,
                        SubCategories = new List<Category> {
                            new Category { CategoryName = "Xe phân khối nhỏ", Slug = "pkn", DisplayOrder = 1, IsActive = true },
                            new Category { CategoryName = "PHÂN KHỐI LỚN (PKL)", Slug = "pkl", DisplayOrder = 2, IsActive = true },
                            new Category { CategoryName = "Phụ tùng xe cổ", Slug = "xe-co", DisplayOrder = 3, IsActive = true }
                        }
                    }
                };
                context.Categories.AddRange(categories);
                await context.SaveChangesAsync();
            }

            // 2. Seed Brands
            if (!context.Brands.Any())
            {
                var brands = new List<Brand>
                {
                    new Brand { BrandName = "Honda", LogoUrl = "honda.svg", Description = "Phụ tùng chính hãng Honda" },
                    new Brand { BrandName = "Yamaha", LogoUrl = "yamaha.svg", Description = "Phụ tùng chính hãng Yamaha" },
                    new Brand { BrandName = "Motul", LogoUrl = "motul.svg", Description = "Dầu nhớt cao cấp từ Pháp" },
                    new Brand { BrandName = "Michelin", LogoUrl = "michelin.svg", Description = "Lốp xe hàng đầu thế giới" },
                    new Brand { BrandName = "Bando", LogoUrl = "bando.svg", Description = "Dây curoa số 1 Nhật Bản" }
                };
                context.Brands.AddRange(brands);
                await context.SaveChangesAsync();
            }

            // 3. Seed BikeModels (MỚI)
            if (!context.BikeModels.Any())
            {
                var bikeModels = new List<BikeModel>
                {
                    new BikeModel { BrandName = "Honda", ModelName = "SH 150i", Description = "Dòng xe ga cao cấp" },
                    new BikeModel { BrandName = "Honda", ModelName = "Winner X", Description = "Dòng xe côn tay thể thao" },
                    new BikeModel { BrandName = "Yamaha", ModelName = "Exciter 155", Description = "Ông vua đường phố" }
                };
                context.BikeModels.AddRange(bikeModels);
                await context.SaveChangesAsync();
            }

            // 4. Seed Units
            if (!context.Units.Any())
            {
                var units = new List<Unit>
                {
                    new Unit { UnitName = "Lon", Symbol = "L" },
                    new Unit { UnitName = "Cái", Symbol = "C" },
                    new Unit { UnitName = "Bộ", Symbol = "B" }
                };
                context.Units.AddRange(units);
                await context.SaveChangesAsync();
            }

            // 5. Seed Products
            if (!context.Products.Any())
            {
                var catBoNoi = context.Categories.First(c => c.Slug == "bo-noi");
                var catNhotGa = context.Categories.First(c => c.Slug == "nhot-xe-ga");
                var catLopXe = context.Categories.First(c => c.Slug == "vo-xe");
                var catNSD = context.Categories.First(c => c.Slug == "nhong-sen-dia");
                
                var brandHonda = context.Brands.First(b => b.BrandName == "Honda");
                var brandMotul = context.Brands.First(b => b.BrandName == "Motul");
                var brandMichelin = context.Brands.First(b => b.BrandName == "Michelin");

                var bikeSH = context.BikeModels.First(b => b.ModelName == "SH 150i");
                var bikeWinner = context.BikeModels.First(b => b.ModelName == "Winner X");

                var unitL = context.Units.First(u => u.Symbol == "L");
                var unitC = context.Units.First(u => u.Symbol == "C");
                var unitB = context.Units.First(u => u.Symbol == "B");

                var products = new List<Product>
                {
                    new Product 
                    { 
                        ProductName = "Bộ Nồi Trước Honda SH Chính Hãng", 
                        Slug = "bo-noi-truoc-honda-sh", 
                        CategoryId = catBoNoi.CategoryId,
                        BrandId = brandHonda.BrandId,
                        BikeModelId = bikeSH.BikeModelId,
                        IsFeatured = true,
                        IsActive = true,
                        Variants = new List<ProductVariant> { new ProductVariant { VariantName = "Bộ nồi SH", Price = 1250000, SKU = "SH-NOI-01", BaseUnitId = unitB.UnitId } },
                        Images = new List<ProductImage> { new ProductImage { ImageUrl = "https://images.unsplash.com/photo-1558981403-c5f9899a28bc?w=800", IsPrimary = true } }
                    },
                    new Product 
                    { 
                        ProductName = "Nhớt Motul Scooter Power LE 5W40", 
                        Slug = "motul-scooter-power", 
                        CategoryId = catNhotGa.CategoryId,
                        BrandId = brandMotul.BrandId,
                        BikeModelId = bikeSH.BikeModelId,
                        IsFeatured = true,
                        IsActive = true,
                        Variants = new List<ProductVariant> { new ProductVariant { VariantName = "Chai 0.8L", Price = 285000, SKU = "MO-SC-08", BaseUnitId = unitL.UnitId } },
                        Images = new List<ProductImage> { new ProductImage { ImageUrl = "https://images.unsplash.com/photo-1449426468159-d96dbf08f19f?w=800", IsPrimary = true } }
                    },
                    new Product 
                    { 
                        ProductName = "Nhông Sên Dĩa DID Vàng cho Winner X", 
                        Slug = "nsd-did-winner", 
                        CategoryId = catNSD.CategoryId,
                        BrandId = brandHonda.BrandId,
                        BikeModelId = bikeWinner.BikeModelId,
                        IsActive = true,
                        Variants = new List<ProductVariant> { new ProductVariant { VariantName = "Full Set", Price = 450000, SKU = "DID-W-01", BaseUnitId = unitB.UnitId } },
                        Images = new List<ProductImage> { new ProductImage { ImageUrl = "https://images.unsplash.com/photo-1558981403-c5f9899a28bc?w=800", IsPrimary = true } }
                    },
                    new Product 
                    { 
                        ProductName = "Vỏ Michelin City Grip 2 Cho SH", 
                        Slug = "vo-michelin-sh", 
                        CategoryId = catLopXe.CategoryId,
                        BrandId = brandMichelin.BrandId,
                        BikeModelId = bikeSH.BikeModelId,
                        IsActive = true,
                        Variants = new List<ProductVariant> { new ProductVariant { VariantName = "Bánh sau", Price = 1150000, SKU = "MI-SH-R", BaseUnitId = unitC.UnitId } },
                        Images = new List<ProductImage> { new ProductImage { ImageUrl = "https://images.unsplash.com/photo-1449426468159-d96dbf08f19f?w=800", IsPrimary = true } }
                    }
                };

                context.Products.AddRange(products);
                await context.SaveChangesAsync();
            }
        }
    }
}
