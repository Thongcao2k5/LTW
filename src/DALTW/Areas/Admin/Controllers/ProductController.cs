using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DALTW.Business.Interfaces;
using DALTW.Data.Interfaces;
using DALTW.Data.Models;
<<<<<<< HEAD
using DALTW.Data.Data;
=======
>>>>>>> tai
using DALTW.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DALTW.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly IFileService _fileService;
        private readonly IGenericRepository<Category> _categoryRepository;
        private readonly IGenericRepository<Brand> _brandRepository;
<<<<<<< HEAD
        private readonly DALTWDbContext _context;
=======
>>>>>>> tai

        public ProductController(
            IProductRepository productRepository, 
            IFileService fileService,
            IGenericRepository<Category> categoryRepository,
<<<<<<< HEAD
            IGenericRepository<Brand> brandRepository,
            DALTWDbContext context)
=======
            IGenericRepository<Brand> brandRepository)
>>>>>>> tai
        {
            _productRepository = productRepository;
            _fileService = fileService;
            _categoryRepository = categoryRepository;
            _brandRepository = brandRepository;
<<<<<<< HEAD
            _context = context;
        }

        public async Task<IActionResult> Index(string searchTerm, int? categoryId, int? brandId, bool? isActive)
        {
            var query = _productRepository.Find(p => true)
=======
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productRepository.Find(p => true)
>>>>>>> tai
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Images)
                .Include(p => p.Variants)
<<<<<<< HEAD
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                var term = searchTerm.ToLower();
                query = query.Where(p => p.ProductName.ToLower().Contains(term) 
                                     || p.Variants.Any(v => v.SKU.ToLower().Contains(term)));
            }

            if (categoryId.HasValue) query = query.Where(p => p.CategoryId == categoryId.Value);
            if (brandId.HasValue) query = query.Where(p => p.BrandId == brandId.Value);
            if (isActive.HasValue) query = query.Where(p => p.IsActive == isActive.Value);

            var products = await query.OrderByDescending(p => p.CreatedDate).ToListAsync();

            ViewBag.Categories = await _categoryRepository.GetAllAsync();
            ViewBag.Brands = await _brandRepository.GetAllAsync();
            ViewBag.SearchTerm = searchTerm;
            ViewBag.SelectedCategory = categoryId;
            ViewBag.SelectedBrand = brandId;
            ViewBag.SelectedStatus = isActive;
=======
                .ToListAsync();

            ViewBag.Categories = await _categoryRepository.GetAllAsync();
            ViewBag.Brands = await _brandRepository.GetAllAsync();
>>>>>>> tai

            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _categoryRepository.GetAllAsync();
            ViewBag.Brands = await _brandRepository.GetAllAsync();
<<<<<<< HEAD
            ViewBag.Attributes = await _context.ProductAttributes.Include(a => a.AttributeValues).ToListAsync();
=======
>>>>>>> tai
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var product = new Product
                {
                    ProductName = model.ProductName,
<<<<<<< HEAD
                    Slug = model.ProductName.ToLower().Replace(" ", "-"),
=======
                    Slug = model.ProductName.ToLower().Replace(" ", "-"), // Demo logic slug
>>>>>>> tai
                    Description = model.Description,
                    CategoryId = model.CategoryId,
                    BrandId = model.BrandId,
                    IsFeatured = model.IsFeatured,
                    IsActive = model.IsActive,
                    CreatedDate = DateTime.Now
                };

<<<<<<< HEAD
                if (model.Variants != null)
                {
                    foreach (var v in model.Variants)
                    {
                        product.Variants.Add(new ProductVariant {
                            VariantName = v.VariantName,
                            SKU = v.SKU,
                            Price = v.Price,
                            StockQuantity = v.StockQuantity,
                            CreatedDate = DateTime.Now
                        });
                    }
                }

                if (model.Images != null)
=======
                // Xử lý upload nhiều ảnh
                if (model.Images != null && model.Images.Count > 0)
>>>>>>> tai
                {
                    int order = 1;
                    foreach (var file in model.Images)
                    {
                        var imagePaths = await _fileService.SaveProductImageAsync(file, "products");
<<<<<<< HEAD
                        product.Images.Add(new ProductImage {
                            ImageUrl = imagePaths["Full"],
                            IsPrimary = (order == 1),
                            DisplayOrder = order++
                        });
=======
                        
                        var productImage = new ProductImage
                        {
                            ImageUrl = imagePaths["Full"], // Lưu ảnh full vào DB
                            IsPrimary = (order == 1), // Ảnh đầu tiên là ảnh chính
                            DisplayOrder = order++
                        };
                        
                        product.Images.Add(productImage);
>>>>>>> tai
                    }
                }

                await _productRepository.AddAsync(product);
                await _productRepository.SaveChangesAsync();
<<<<<<< HEAD
=======

>>>>>>> tai
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = await _categoryRepository.GetAllAsync();
            ViewBag.Brands = await _brandRepository.GetAllAsync();
<<<<<<< HEAD
            ViewBag.Attributes = await _context.ProductAttributes.Include(a => a.AttributeValues).ToListAsync();
=======
>>>>>>> tai
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
<<<<<<< HEAD
            var product = await _context.Products
                .Include(p => p.Images)
                .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.ProductId == id);
=======
            var product = await _productRepository.Find(p => p.ProductId == id)
                .Include(p => p.Images)
                .FirstOrDefaultAsync();
>>>>>>> tai

            if (product == null) return NotFound();

            ViewBag.Categories = await _categoryRepository.GetAllAsync();
            ViewBag.Brands = await _brandRepository.GetAllAsync();
<<<<<<< HEAD
            ViewBag.Attributes = await _context.ProductAttributes.Include(a => a.AttributeValues).ToListAsync();
=======
>>>>>>> tai

            return View(product);
        }

        [HttpPost]
<<<<<<< HEAD
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product, List<ProductVariant> updatedVariants)
        {
            if (id != product.ProductId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // 1. Cập nhật thông tin cơ bản
                    _context.Update(product);

                    // 2. Cập nhật các biến thể (Nếu có)
                    if (updatedVariants != null)
                    {
                        foreach (var v in updatedVariants)
                        {
                            if (v.ProductVariantId > 0) _context.Update(v);
                            else {
                                v.ProductId = product.ProductId;
                                v.CreatedDate = DateTime.Now;
                                _context.ProductVariants.Add(v);
                            }
                        }
                    }

                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.ProductId)) return NotFound();
                    else throw;
                }
            }
            ViewBag.Categories = await _categoryRepository.GetAllAsync();
            ViewBag.Brands = await _brandRepository.GetAllAsync();
            return View(product);
        }

        private bool ProductExists(int id) => _context.Products.Any(e => e.ProductId == id);

        [HttpPost]
        public async Task<IActionResult> BulkDelete(List<int> ids)
        {
            try
            {
                if (ids == null || !ids.Any()) return Json(new { success = false, message = "Không có sản phẩm nào được chọn" });
                
                var products = await _context.Products.Where(p => ids.Contains(p.ProductId)).ToListAsync();
                _context.Products.RemoveRange(products);
                await _context.SaveChangesAsync();
=======
        public async Task<IActionResult> UpdateImageOrder([FromBody] List<ImageOrderModel> model)
        {
            if (model == null || !model.Any()) return BadRequest();

            try
            {
                foreach (var item in model)
                {
                    var image = await _productRepository.FindImageByIdAsync(item.ImageId);
                    if (image != null)
                    {
                        image.DisplayOrder = item.Order;
                        if (item.Order == 1) image.IsPrimary = true;
                        else image.IsPrimary = false;
                        
                        _productRepository.UpdateImage(image);
                    }
                }
                await _productRepository.SaveChangesAsync();
>>>>>>> tai
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
<<<<<<< HEAD
                return Json(new { success = false, message = "Lỗi hệ thống khi xóa hàng loạt" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null) return Json(new { success = false });
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            catch { return Json(new { success = false }); }
=======
                return Json(new { success = false, message = ex.Message });
            }
        }

        public class ImageOrderModel
        {
            public int ImageId { get; set; }
            public int Order { get; set; }
>>>>>>> tai
        }
    }
}
