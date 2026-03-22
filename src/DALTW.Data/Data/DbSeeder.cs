using DALTW.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DALTW.Data.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(DALTWDbContext context, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // 0. Seed Roles
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
                await roleManager.CreateAsync(new IdentityRole("Customer"));
            }

            // Seed Admin User
            var adminEmail = "admin@daltw.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                var admin = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(admin, "Admin123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }

            // 1. Seed Categories
            if (!context.Categories.Any())
            {
                var categories = new List<Category>
                {
                    new Category { CategoryName = "Phụ tùng máy", Slug = "phu-tung-may" },
                    new Category { CategoryName = "Dàn chân - Lốp", Slug = "dan-chan-lop" },
                    new Category { CategoryName = "Dầu nhớt - Phụ gia", Slug = "dau-nhot-phu-gia" },
                    new Category { CategoryName = "Đồ chơi xe", Slug = "do-choi-xe" }
                };
                context.Categories.AddRange(categories);
                await context.SaveChangesAsync();
            }

            // 2. Seed Brands
            if (!context.Brands.Any())
            {
                var brands = new List<Brand>
                {
                    new Brand { BrandName = "Michelin", Description = "Thương hiệu lốp hàng đầu thế giới" },
                    new Brand { BrandName = "Castrol", Description = "Dầu nhớt chất lượng từ Anh Quốc" },
                    new Brand { BrandName = "NGK", Description = "Bugi đánh lửa Nhật Bản" },
                    new Brand { BrandName = "RCB", Description = "Phụ tùng đồ chơi xe Racing Boy" }
                };
                context.Brands.AddRange(brands);
                await context.SaveChangesAsync();
            }

            // 3. Seed Units
            if (!context.Units.Any())
            {
                var units = new List<Unit>
                {
                    new Unit { UnitName = "Cái", Symbol = "Cái" },
                    new Unit { UnitName = "Chai", Symbol = "Chai" },
                    new Unit { UnitName = "Cặp", Symbol = "Cặp" }
                };
                context.Units.AddRange(units);
                await context.SaveChangesAsync();
            }

            // 4. Seed Products & Variants
            if (!context.Products.Any())
            {
                var catId = context.Categories.First().CategoryId;
                var brandId = context.Brands.First().BrandId;
                var unitId = context.Units.First().UnitId;

                var p1 = new Product
                {
                    ProductName = "Lốp Michelin City Grip 2",
                    Slug = "lop-michelin-city-grip-2",
                    CategoryId = catId,
                    BrandId = brandId,
                    IsFeatured = true,
                    Description = "Lốp xe tay ga cao cấp bám đường tốt trên đường ướt."
                };
                context.Products.Add(p1);
                await context.SaveChangesAsync();

                context.ProductVariants.Add(new ProductVariant
                {
                    ProductId = p1.ProductId,
                    BaseUnitId = unitId,
                    VariantName = "Size 110/70-14",
                    Price = 1250000,
                    CostPrice = 900000,
                    StockQuantity = 50,
                    SKU = "MIC-CG2-110"
                });

                var p2 = new Product
                {
                    ProductName = "Nhớt Castrol Power1 Ultimate",
                    Slug = "nhot-castrol-power1-ultimate",
                    CategoryId = context.Categories.Skip(2).First().CategoryId,
                    BrandId = context.Brands.Skip(1).First().BrandId,
                    IsFeatured = true,
                    Description = "Dầu nhớt tổng hợp toàn phần cho xe số 4 thì."
                };
                context.Products.Add(p2);
                await context.SaveChangesAsync();

                context.ProductVariants.Add(new ProductVariant
                {
                    ProductId = p2.ProductId,
                    BaseUnitId = context.Units.Skip(1).First().UnitId,
                    VariantName = "1 Lit",
                    Price = 185000,
                    CostPrice = 140000,
                    StockQuantity = 100,
                    SKU = "CAS-P1U-1L"
                });
                await context.SaveChangesAsync();
            }

            // 5. Seed Customers & Their Identity Users
            if (!context.Customers.Any())
            {
                var customerData = new[]
                {
                    new { Name = "Nguyễn Văn A", Email = "customerA@daltw.com", Phone = "0901234567" },
                    new { Name = "Trần Thị B", Email = "customerB@daltw.com", Phone = "0987654321" }
                };

                foreach (var data in customerData)
                {
                    var user = new IdentityUser { UserName = data.Email, Email = data.Email, EmailConfirmed = true };
                    if (await userManager.FindByEmailAsync(data.Email) == null)
                    {
                        var createResult = await userManager.CreateAsync(user, "User123!");
                        if (createResult.Succeeded)
                        {
                            await userManager.AddToRoleAsync(user, "Customer");
                            
                            context.Customers.Add(new Customer
                            {
                                FullName = data.Name,
                                Phone = data.Phone,
                                Address = "TP. Hồ Chí Minh",
                                UserId = user.Id,
                                CreatedDate = DateTime.Now
                            });
                        }
                    }
                }
                await context.SaveChangesAsync();
            }

            // 6. Seed Orders (Dữ liệu cho biểu đồ doanh thu)
            if (!context.Orders.Any())
            {
                var customer = context.Customers.FirstOrDefault();
                var variant = context.ProductVariants.FirstOrDefault();
                
                if (customer != null && variant != null)
                {
                    var random = new Random();
                    var currentYear = DateTime.Now.Year;

                    for (int month = 1; month <= 12; month++)
                    {
                        int orderCount = random.Next(2, 6);
                        for (int i = 0; i < orderCount; i++)
                        {
                            var order = new Order
                            {
                                CustomerId = customer.CustomerId,
                                OrderDate = new DateTime(currentYear, month, random.Next(1, 28)),
                                Status = "Completed",
                                TotalAmount = 0 
                            };
                            context.Orders.Add(order);
                            await context.SaveChangesAsync();

                            var qty = random.Next(1, 4);
                            var price = variant.Price;
                            var item = new OrderItem
                            {
                                OrderId = order.OrderId,
                                ProductVariantId = variant.ProductVariantId,
                                Quantity = qty,
                                Price = price
                            };
                            context.OrderItems.Add(item);
                            
                            order.TotalAmount = qty * price;
                            context.Orders.Update(order);
                        }
                    }
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}
