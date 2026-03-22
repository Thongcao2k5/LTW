using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using DALTW.Data.Models;

namespace DALTW.Data.Data
{
    public class DALTWDbContext : IdentityDbContext
    {
        public DALTWDbContext(DbContextOptions<DALTWDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<BikeModel> BikeModels { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<ProductVariant> ProductVariants { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<ServiceBooking> ServiceBookings { get; set; }
        public DbSet<InventoryTransaction> InventoryTransactions { get; set; }
        public DbSet<ProductReview> ProductReviews { get; set; }
        public DbSet<Promotion> Promotions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Category cha - con
            modelBuilder.Entity<Category>()
                .HasMany(c => c.SubCategories)
                .WithOne(c => c.ParentCategory)
                .HasForeignKey(c => c.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            // OrderCode tự sinh
            modelBuilder.Entity<Order>()
                .Property(o => o.OrderCode)
                .HasComputedColumnSql("('DH'+right('000000'+CONVERT([nvarchar],[OrderId]),(6)))");

            // ✅ SEED DATA CHO CATEGORIES (MEGA MENU)
            modelBuilder.Entity<Category>().HasData(
                // --- NHÓM 1: HỆ THỐNG TRUYỀN ĐỘNG ---
                new Category { CategoryId = 1, CategoryName = "Hệ thống truyền động", Slug = "he-thong-truyen-dong", DisplayOrder = 1, IsActive = true, ParentId = null },
                new Category { CategoryId = 11, CategoryName = "Bộ nồi xe tay ga", Slug = "bo-noi", DisplayOrder = 1, IsActive = true, ParentId = 1 },
                new Category { CategoryId = 12, CategoryName = "Nhông - Sên - Dĩa", Slug = "nhong-sen-dia", DisplayOrder = 2, IsActive = true, ParentId = 1 },
                new Category { CategoryId = 13, CategoryName = "Dây curoa truyền động", Slug = "day-dai", DisplayOrder = 3, IsActive = true, ParentId = 1 },

                // --- NHÓM 2: PHỤ TÙNG THAY THẾ ---
                new Category { CategoryId = 2, CategoryName = "Phụ tùng thay thế", Slug = "phu-tung-thay-the", DisplayOrder = 2, IsActive = true, ParentId = null },
                new Category { CategoryId = 21, CategoryName = "Căm xe máy", Slug = "cam-xe", DisplayOrder = 1, IsActive = true, ParentId = 2 },
                new Category { CategoryId = 22, CategoryName = "Bình điện (Acquy)", Slug = "binh-dien", DisplayOrder = 2, IsActive = true, ParentId = 2 },
                new Category { CategoryId = 23, CategoryName = "Lọc gió chuyên dụng", Slug = "loc-gio", DisplayOrder = 3, IsActive = true, ParentId = 2 },
                new Category { CategoryId = 24, CategoryName = "Bố thắng - Má phanh", Slug = "bo-thang", DisplayOrder = 4, IsActive = true, ParentId = 2 },

                // --- NHÓM 3: DẦU NHỚT & PHỤ GIA ---
                new Category { CategoryId = 3, CategoryName = "Dầu nhớt & Phụ gia", Slug = "dau-nhot-phu-gia", DisplayOrder = 3, IsActive = true, ParentId = null },
                new Category { CategoryId = 31, CategoryName = "Nhớt xe tay ga", Slug = "nhot-xe-ga", DisplayOrder = 1, IsActive = true, ParentId = 3 },
                new Category { CategoryId = 32, CategoryName = "Nhớt xe số / Côn tay", Slug = "nhot-xe-so", DisplayOrder = 2, IsActive = true, ParentId = 3 },
                new Category { CategoryId = 33, CategoryName = "Phụ gia chăm sóc máy", Slug = "phu-gia", DisplayOrder = 3, IsActive = true, ParentId = 3 },

                // --- NHÓM 4: BÁNH & NIỀNG XE ---
                new Category { CategoryId = 4, CategoryName = "Bánh & Niềng xe", Slug = "banh-nieng-xe", DisplayOrder = 4, IsActive = true, ParentId = null },
                new Category { CategoryId = 41, CategoryName = "Vỏ xe (Lốp xe)", Slug = "vo-xe", DisplayOrder = 1, IsActive = true, ParentId = 4 },
                new Category { CategoryId = 42, CategoryName = "Niềng xe các loại", Slug = "nieng-xe", DisplayOrder = 2, IsActive = true, ParentId = 4 },
                new Category { CategoryId = 43, CategoryName = "Dây cáp thắng/ga", Slug = "day-cap", DisplayOrder = 3, IsActive = true, ParentId = 4 },

                // --- NHÓM 5: DÒNG XE ĐẶC BIỆT ---
                new Category { CategoryId = 5, CategoryName = "Dòng xe đặc biệt", Slug = "dong-xe-dac-biet", DisplayOrder = 5, IsActive = true, ParentId = null },
                new Category { CategoryId = 51, CategoryName = "Xe phân khối nhỏ", Slug = "pkn", DisplayOrder = 1, IsActive = true, ParentId = 5 },
                new Category { CategoryId = 52, CategoryName = "PHÂN KHỐI LỚN (PKL)", Slug = "pkl", DisplayOrder = 2, IsActive = true, ParentId = 5 },
                new Category { CategoryId = 53, CategoryName = "Phụ tùng xe cổ", Slug = "xe-co", DisplayOrder = 3, IsActive = true, ParentId = 5 }
            );
        }
    }
}
