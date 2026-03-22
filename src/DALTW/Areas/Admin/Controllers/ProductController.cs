using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DALTW.Business.Interfaces;
using DALTW.Data.Interfaces;
using DALTW.Data.Models;
using DALTW.Data.Data;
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
        private readonly DALTWDbContext _context;

        public ProductController(
            IProductRepository productRepository, 
            IFileService fileService,
            IGenericRepository<Category> categoryRepository,
            IGenericRepository<Brand> brandRepository,
            DALTWDbContext context)
        {
            _productRepository = productRepository;
            _fileService = fileService;
            _categoryRepository = categoryRepository;
            _brandRepository = brandRepository;
            _context = context;
        }

        public async Task<IActionResult> Index(string searchTerm, int? categoryId, int? brandId, bool? isActive)
        {
            var query = _productRepository.Find(p => true)
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Images)
                .Include(p => p.Variants)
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

            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _categoryRepository.GetAllAsync();
            ViewBag.Brands = await _brandRepository.GetAllAsync();
            ViewBag.Attributes = await _context.ProductAttributes.Include(a => a.AttributeValues).ToListAsync();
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
                    Slug = model.ProductName.ToLower().Replace(" ", "-"),
                    Description = model.Description,
                    CategoryId = model.CategoryId,
                    BrandId = model.BrandId,
                    IsFeatured = model.IsFeatured,
                    IsActive = model.IsActive,
                    CreatedDate = DateTime.Now
                };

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
                {
                    int order = 1;
                    foreach (var file in model.Images)
                    {
                        var imagePaths = await _fileService.SaveProductImageAsync(file, "products");
                        product.Images.Add(new ProductImage {
                            ImageUrl = imagePaths["Full"],
                            IsPrimary = (order == 1),
                            DisplayOrder = order++
                        });
                    }
                }

                await _productRepository.AddAsync(product);
                await _productRepository.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = await _categoryRepository.GetAllAsync();
            ViewBag.Brands = await _brandRepository.GetAllAsync();
            ViewBag.Attributes = await _context.ProductAttributes.Include(a => a.AttributeValues).ToListAsync();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products
                .Include(p => p.Images)
                .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null) return NotFound();

            ViewBag.Categories = await _categoryRepository.GetAllAsync();
            ViewBag.Brands = await _brandRepository.GetAllAsync();
            ViewBag.Attributes = await _context.ProductAttributes.Include(a => a.AttributeValues).ToListAsync();

            return View(product);
        }

        [HttpPost]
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
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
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
        }
    }
}
