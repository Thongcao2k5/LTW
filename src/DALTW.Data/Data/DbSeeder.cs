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
                    new Category { CategoryName = "Phụ tùng máy", Slug = "phu-tung-may" },
                    new Category { CategoryName = "Dàn chân", Slug = "dan-chan" },
                    new Category { CategoryName = "Nhớt máy", Slug = "nhot-may" },
                    new Category { CategoryName = "Đồ chơi xe", Slug = "do-choi-xe" },
                    new Category { CategoryName = "Vỏ lốp xe", Slug = "vo-lop-xe" }
                };
                context.Categories.AddRange(categories);
                await context.SaveChangesAsync();
            }

            // 2. Seed Brands
            if (!context.Brands.Any())
            {
                var brands = new List<Brand>
                {
                    new Brand { BrandName = "Honda", LogoUrl = "honda.svg" },
                    new Brand { BrandName = "Yamaha", LogoUrl = "yamaha.svg" },
                    new Brand { BrandName = "Motul", LogoUrl = "motul.svg" },
                    new Brand { BrandName = "Ohlins", LogoUrl = "ohlins.svg" },
                    new Brand { BrandName = "Michelin", LogoUrl = "michelin.svg" }
                };
                context.Brands.AddRange(brands);
                await context.SaveChangesAsync();
            }

            // 3. Seed Units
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

            // 4. Seed Products
            if (!context.Products.Any())
            {
                var catMachine = context.Categories.First(c => c.Slug == "phu-tung-may");
                var catOil = context.Categories.First(c => c.Slug == "nhot-may");
                var catFoot = context.Categories.First(c => c.Slug == "dan-chan");
                
                var brandHonda = context.Brands.First(b => b.BrandName == "Honda");
                var brandMotul = context.Brands.First(b => b.BrandName == "Motul");
                var brandOhlins = context.Brands.First(b => b.BrandName == "Ohlins");

                var unitL = context.Units.First(u => u.Symbol == "L");
                var unitC = context.Units.First(u => u.Symbol == "C");
                var unitB = context.Units.First(u => u.Symbol == "B");

                var products = new List<Product>
                {
                    new Product 
                    { 
                        ProductName = "Bộ Nồi Trước Honda SH Chính Hãng", 
                        Slug = "bo-noi-truoc-honda-sh", 
                        Description = "Bộ nồi trước chính hãng cho Honda SH, giúp xe vận hành êm ái.",
                        CategoryId = catMachine.CategoryId,
                        BrandId = brandHonda.BrandId,
                        IsFeatured = true,
                        IsActive = true,
                        CreatedDate = DateTime.Now,
                        Variants = new List<ProductVariant> { new ProductVariant { VariantName = "Bộ nồi SH", Price = 1250000, CostPrice = 1000000, SKU = "SH-NOI-01", BaseUnitId = unitB.UnitId } },
                        Images = new List<ProductImage> { new ProductImage { ImageUrl = "https://images.unsplash.com/photo-1558981403-c5f9899a28bc?w=800", IsPrimary = true, DisplayOrder = 1 } }
                    },
                    new Product 
                    { 
                        ProductName = "Nhớt Motul 300V Factory Line 10W40 1L", 
                        Slug = "motul-300v-10w40", 
                        Description = "Nhớt cao cấp nhất của Motul dành cho xe PKL và xe côn tay.",
                        CategoryId = catOil.CategoryId,
                        BrandId = brandMotul.BrandId,
                        IsFeatured = true,
                        IsActive = true,
                        CreatedDate = DateTime.Now,
                        Variants = new List<ProductVariant> { new ProductVariant { VariantName = "Chai 1L", Price = 450000, CostPrice = 380000, SKU = "MOTUL-300V-1L", BaseUnitId = unitL.UnitId } },
                        Images = new List<ProductImage> { new ProductImage { ImageUrl = "https://images.unsplash.com/photo-1449426468159-d96dbf08f19f?w=800", IsPrimary = true, DisplayOrder = 1 } }
                    },
                    new Product 
                    { 
                        ProductName = "Phuộc Ohlins Chính Hãng Cho Vario", 
                        Slug = "phuoc-ohlins-vario", 
                        Description = "Phuộc Ohlins đẳng cấp thế giới, cải thiện độ nhún và thẩm mỹ.",
                        CategoryId = catFoot.CategoryId,
                        BrandId = brandOhlins.BrandId,
                        IsFeatured = true,
                        IsActive = true,
                        CreatedDate = DateTime.Now,
                        Variants = new List<ProductVariant> { new ProductVariant { VariantName = "Phuộc Vario", Price = 8900000, CostPrice = 7500000, SKU = "OHLINS-VARIO", BaseUnitId = unitC.UnitId } },
                        Images = new List<ProductImage> { new ProductImage { ImageUrl = "https://images.unsplash.com/photo-1558981403-c5f9899a28bc?w=800", IsPrimary = true, DisplayOrder = 1 } }
                    }
                };

                context.Products.AddRange(products);
                await context.SaveChangesAsync();
            }

            // 5. Seed Services
            if (!context.Services.Any())
            {
                var services = new List<Service>
                {
                    new Service 
                    { 
                        ServiceName = "Vệ sinh nồi xe tay ga Honda, Yamaha", 
                        Price = 130000, 
                        Description = "Giúp xe vận hành êm ái, bốc hơn, giảm tiếng ồn lạ và rung đầu khi lên ga. Kiểm tra bi nồi, kẹp trượt, dây curoa.",
                        ImageUrl = "https://shop2banh.vn/images/thumbs/2023/12/ve-sinh-noi-xe-tay-ga-honda-yamaha-3595-500x500.jpg",
                        CategoryName = "Vệ sinh nồi"
                    },
                    new Service 
                    { 
                        ServiceName = "Vệ sinh buồng đốt và kim phun xăng Fi", 
                        Price = 240000, 
                        Description = "Loại bỏ muội than trong buồng đốt, giúp tiết kiệm xăng và xe chạy bốc hơn, giảm khí thải độc hại.",
                        ImageUrl = "https://shop2banh.vn/images/thumbs/2023/12/ve-sinh-buong-dot-va-kim-phun-xang-3596-500x500.jpg",
                        CategoryName = "Vệ sinh động cơ"
                    },
                    new Service 
                    { 
                        ServiceName = "Gói bảo dưỡng xe tay ga tiêu chuẩn (10 bước)", 
                        Price = 180000, 
                        Description = "Kiểm tra toàn bộ hệ thống xe, tra mỡ các chi tiết quan trọng, đảm bảo an toàn vận hành hàng ngày.",
                        ImageUrl = "https://shop2banh.vn/images/thumbs/2023/12/goi-bao-duong-xe-tay-ga-tieu-chuan-10-buoc-3597-500x500.jpg",
                        CategoryName = "Bảo dưỡng tổng quát"
                    },
                    new Service 
                    { 
                        ServiceName = "Gói bảo dưỡng xe tay ga nâng cao (14 bước)", 
                        Price = 480000, 
                        Description = "Bao gồm vệ sinh nồi, kim phun, buồng đốt, kiểm tra phanh, phuộc và toàn bộ ốc vít hệ thống.",
                        ImageUrl = "https://shop2banh.vn/images/thumbs/2023/12/goi-bao-duong-xe-tay-ga-nang-cao-14-buoc-3600-500x500.jpg",
                        CategoryName = "Bảo dưỡng tổng quát"
                    },
                    new Service 
                    { 
                        ServiceName = "Thay chén cổ xe máy (Honda/Yamaha) - Chống kêu cụp", 
                        Price = 350000, 
                        Description = "Khắc phục tình trạng tay lái nặng, sượng hoặc kêu cụp cụp khi đi vào ổ gà bằng phụ tùng chính hãng.",
                        ImageUrl = "https://shop2banh.vn/images/thumbs/2023/12/thay-chen-co-xe-may-honda-yamaha-3598-500x500.jpg",
                        CategoryName = "Hệ thống lái"
                    },
                    new Service 
                    { 
                        ServiceName = "Vệ sinh heo dầu và thay dầu phanh (1-2 thắng đĩa)", 
                        Price = 150000, 
                        Description = "Giúp phanh hoạt động trơn tru, không bị kẹt, tăng tuổi thọ cho má phanh và an toàn tuyệt đối.",
                        ImageUrl = "https://shop2banh.vn/images/thumbs/2023/12/ve-sinh-heo-dau-1-2-thang-dia-3599-500x500.jpg",
                        CategoryName = "Hệ thống phanh"
                    },
                    new Service 
                    { 
                        ServiceName = "Làm nồi xe tay ga (Thay thế chi tiết hao mòn)", 
                        Price = 1250000, 
                        Description = "Thay thế bi nồi, dây curoa, chuông nồi và bố ba càng giúp xe lấy lại phong độ như lúc mới mua.",
                        ImageUrl = "https://shop2banh.vn/images/thumbs/2023/12/lam-noi-xe-tay-ga-3601-500x500.jpg",
                        CategoryName = "Vệ sinh nồi"
                    },
                    new Service 
                    { 
                        ServiceName = "Phục hồi phuộc trước (Thay dầu + Phớt)", 
                        Price = 250000, 
                        Description = "Khắc phục tình trạng phuộc yếu, chảy dầu hoặc nhún không đều, giúp xe đi qua gờ giảm tốc êm ái.",
                        ImageUrl = "https://shop2banh.vn/images/thumbs/2023/12/phuc-hoi-phuoc-truoc-3602-500x500.jpg",
                        CategoryName = "Hệ thống giảm xóc"
                    }
                };
                context.Services.AddRange(services);
                await context.SaveChangesAsync();
            }

            // 6. Seed Blog Categories and Posts
            if (!context.BlogCategories.Any())
            {
                var blogCats = new List<BlogCategory>
                {
                    new BlogCategory { CategoryName = "Kinh nghiệm - Thủ thuật", Slug = "kinh-nghiem-thu-thuat" },
                    new BlogCategory { CategoryName = "Tin tức - Sự kiện", Slug = "tin-tuc-su-kien" },
                    new BlogCategory { CategoryName = "Đánh giá sản phẩm", Slug = "danh-gia-san-pham" }
                };
                context.BlogCategories.AddRange(blogCats);
                await context.SaveChangesAsync();

                var catExp = blogCats.First(c => c.Slug == "kinh-nghiem-thu-thuat");
                var catNews = blogCats.First(c => c.Slug == "tin-tuc-su-kien");
                var catReview = blogCats.First(c => c.Slug == "danh-gia-san-pham");

                var blogPosts = new List<BlogPost>
                {
                    new BlogPost
                    {
                        Title = "5 Mẹo bảo dưỡng xe máy bền bỉ như mới",
                        Slug = "5-meo-bao-duong-xe-may-ben-bi",
                        Summary = "Việc bảo dưỡng xe máy định kỳ không chỉ giúp xe vận hành êm ái mà còn tiết kiệm được rất nhiều chi phí sửa chữa sau này.",
                        Content = "Nội dung bài viết về 5 mẹo bảo dưỡng: Thay nhớt định kỳ, vệ sinh nồi, kiểm tra phanh, lọc gió và lốp xe...",
                        ImageUrl = "https://shop2banh.vn/images/2023/12/20231215_120354_1.jpg",
                        BlogCategoryId = catExp.BlogCategoryId,
                        CreatedDate = DateTime.Now.AddDays(-5),
                        ViewCount = 150
                    },
                    new BlogPost
                    {
                        Title = "Cách phân biệt nhớt Motul thật và giả chính xác nhất",
                        Slug = "cach-phan-biet-nhot-motul-that-gia",
                        Summary = "Trên thị trường hiện nay xuất hiện rất nhiều loại nhớt giả tinh vi. Hãy cùng DALTW tìm hiểu cách phân biệt nhớt Motul chính hãng.",
                        Content = "Nội dung bài viết hướng dẫn kiểm tra mã vạch, nắp chai, màu sắc nhớt và tem chống hàng giả của Motul...",
                        ImageUrl = "https://shop2banh.vn/images/2023/12/20231220_101530_2.jpg",
                        BlogCategoryId = catReview.BlogCategoryId,
                        CreatedDate = DateTime.Now.AddDays(-10),
                        ViewCount = 420
                    },
                    new BlogPost
                    {
                        Title = "Top 3 loại vỏ xe chống đinh tốt nhất cho xe tay ga 2026",
                        Slug = "top-3-loai-vo-xe-chong-dinh-tot-nhat",
                        Summary = "Bạn mệt mỏi vì thường xuyên bị thủng lốp? Đây là 3 lựa chọn vỏ xe Michelin, Dunlop và Pirelli tốt nhất hiện nay.",
                        Content = "Phân tích ưu nhược điểm của Michelin City Grip 2, Dunlop ScootSmart và Pirelli Angel Scooter...",
                        ImageUrl = "https://shop2banh.vn/images/2023/12/20231225_093015_3.jpg",
                        BlogCategoryId = catReview.BlogCategoryId,
                        CreatedDate = DateTime.Now.AddDays(-2),
                        ViewCount = 89
                    },
                    new BlogPost
                    {
                        Title = "Sự kiện ra mắt bộ phụ tùng hiệu năng cao của Ohlins",
                        Slug = "su-kien-ra-mat-phu-tung-ohlins",
                        Summary = "Ohlins vừa chính thức giới thiệu dòng phuộc mới nhất dành cho các dòng xe phổ thông tại thị trường Việt Nam.",
                        Content = "Tường thuật sự kiện ra mắt, giới thiệu các tính năng mới của dòng phuộc Ohlins 2026...",
                        ImageUrl = "https://shop2banh.vn/images/2024/01/20240105_152010_4.jpg",
                        BlogCategoryId = catNews.BlogCategoryId,
                        CreatedDate = DateTime.Now.AddDays(-1),
                        ViewCount = 230
                    },
                    new BlogPost
                    {
                        Title = "Tại sao cần vệ sinh nồi xe tay ga sau mỗi 5.000km?",
                        Slug = "tai-sao-can-ve-sinh-noi-xe-tay-ga",
                        Summary = "Vệ sinh nồi giúp khắc phục tình trạng rung đầu, xe bị ì và tiết kiệm nhiên liệu hơn. Tìm hiểu ngay quy trình tại DALTW.",
                        Content = "Giải thích nguyên lý hoạt động của nồi xe tay ga, các bụi bẩn bám vào gây trượt nồi...",
                        ImageUrl = "https://shop2banh.vn/images/2024/01/20240110_084512_5.jpg",
                        BlogCategoryId = catExp.BlogCategoryId,
                        CreatedDate = DateTime.Now,
                        ViewCount = 55
                    },
                    new BlogPost
                    {
                        Title = "Hướng dẫn tự kiểm tra hệ thống phanh xe máy tại nhà",
                        Slug = "huong-dan-tu-kiem-tra-phanh-xe-may",
                        Summary = "Phanh xe là bộ phận cực kỳ quan trọng ảnh hưởng đến tính mạng. Hãy dành 5 phút để kiểm tra phanh theo hướng dẫn này.",
                        Content = "Các bước kiểm tra độ dày má phanh, dầu phanh và độ rơ của tay phanh...",
                        ImageUrl = "https://shop2banh.vn/images/2024/01/20240115_141022_6.jpg",
                        BlogCategoryId = catExp.BlogCategoryId,
                        CreatedDate = DateTime.Now.AddDays(-15),
                        ViewCount = 310
                    }
                };
                context.BlogPosts.AddRange(blogPosts);
                await context.SaveChangesAsync();
            }
        }
    }
}
