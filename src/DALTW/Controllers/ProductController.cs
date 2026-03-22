using Microsoft.AspNetCore.Mvc;
using DALTW.Business.Interfaces;
using System.Threading.Tasks;

namespace DALTW.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly DALTW.Data.Data.DALTWDbContext _context;

        public ProductController(IProductService productService, DALTW.Data.Data.DALTWDbContext context)
        {
            _productService = productService;
            _context = context;
        }

        // Danh sách sản phẩm
        public async Task<IActionResult> Index(List<int> categoryIds, List<int> brandIds, List<int> bikeModelIds, decimal? minPrice, decimal? maxPrice, string sortBy, string keyword, int page = 1, int pageSize = 12)
        {
            // Lấy dữ liệu cho bộ lọc
            ViewBag.Categories = _context.Categories.Where(c => c.ParentId == null).ToList();
            ViewBag.Brands = _context.Brands.ToList();
            ViewBag.BikeModels = _context.BikeModels.ToList();
            
            // Lưu trạng thái đã chọn để hiển thị lại trên View
            ViewBag.SelectedCategoryIds = categoryIds;
            ViewBag.SelectedBrandIds = brandIds;
            ViewBag.SelectedBikeModelIds = bikeModelIds;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.SortBy = sortBy;
            ViewBag.Keyword = keyword;

            var pagedProducts = await _productService.GetPagedProductsAsync(page, pageSize, categoryIds, brandIds, bikeModelIds, minPrice, maxPrice, sortBy, keyword);
            return View(pagedProducts);
        }

        // Chi tiết sản phẩm
        public async Task<IActionResult> Details(string slug)
        {
            var product = await _productService.GetProductBySlugAsync(slug);
            if (product == null) return NotFound();
            return View(product);
        }

        // Sản phẩm theo thương hiệu
        public IActionResult Brand()
        {
            return View();
        }

        // Sản phẩm theo danh mục
        public async Task<IActionResult> Category(string slug, List<int> brandIds, List<int> bikeModelIds, decimal? minPrice, decimal? maxPrice, string sortBy, string keyword, int page = 1, int pageSize = 12)
        {
            var category = _context.Categories.FirstOrDefault(c => c.Slug == slug);
            if (category == null) return NotFound();

            // Lấy dữ liệu cho bộ lọc sidebar
            ViewBag.Categories = _context.Categories.Where(c => c.ParentId == null).ToList();
            ViewBag.Brands = _context.Brands.ToList();
            ViewBag.BikeModels = _context.BikeModels.ToList();
            
            ViewBag.CurrentCategory = category;
            ViewBag.CurrentSort = sortBy;
            ViewBag.SelectedBrandIds = brandIds;
            ViewBag.SelectedBikeModelIds = bikeModelIds;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.Keyword = keyword;

            // Chuyển đổi CategoryId đơn lẻ thành List<int> để khớp với Service
            var categoryIds = new List<int> { category.CategoryId };

            // Lọc sản phẩm thuộc danh mục này + các tiêu chí lọc thêm
            var pagedProducts = await _productService.GetPagedProductsAsync(page, pageSize, categoryIds, brandIds, bikeModelIds, minPrice, maxPrice, sortBy, keyword);
            
            return View(pagedProducts);
        }

        // Kết quả tìm kiếm
        public IActionResult Search()
        {
            return View();
        }

        // Sản phẩm yêu thích
        public IActionResult Wishlist()
        {
            return View();
        }

        // Chương trình khuyến mãi
        public IActionResult Promotion()
        {
            return View();
        }
    }
}
