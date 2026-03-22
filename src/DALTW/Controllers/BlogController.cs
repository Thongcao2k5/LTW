using Microsoft.AspNetCore.Mvc;
<<<<<<< HEAD
=======
using DALTW.Data.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
>>>>>>> tai

namespace DALTW.Controllers
{
    public class BlogController : Controller
    {
<<<<<<< HEAD
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Detail(string slug)
        {
            return View();
=======
        private readonly DALTWDbContext _context;

        public BlogController(DALTWDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string search, int? category, int page = 1)
        {
            int pageSize = 4; // Số bài viết mỗi trang
            var query = _context.BlogPosts
                .Include(b => b.Category)
                .Where(b => b.IsActive)
                .AsQueryable();

            // 1. Lọc theo từ khóa tìm kiếm
            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();
                query = query.Where(b => b.Title.ToLower().Contains(search) || b.Summary.ToLower().Contains(search));
            }

            // 2. Lọc theo chuyên mục
            if (category.HasValue)
            {
                query = query.Where(b => b.BlogCategoryId == category.Value);
            }

            // Tính toán phân trang
            int totalItems = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            page = page < 1 ? 1 : (page > totalPages && totalPages > 0 ? totalPages : page);

            var blogs = await query
                .OrderByDescending(b => b.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Truyền dữ liệu bổ sung qua ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SearchTerm = search;
            ViewBag.CurrentCategory = category;
            ViewBag.BlogCategories = await _context.BlogCategories.ToListAsync();

            return View(blogs);
        }

        public async Task<IActionResult> Detail(string slug)
        {
            var blog = await _context.BlogPosts
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.Slug == slug);
            
            if (blog == null) return NotFound();

            // Tăng lượt xem
            blog.ViewCount++;
            await _context.SaveChangesAsync();

            return View(blog);
>>>>>>> tai
        }
    }
}
