using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DALTW.Data.Data;
<<<<<<< HEAD
using System.Collections.Generic;
=======
>>>>>>> tai
using System.Linq;
using System.Threading.Tasks;

namespace DALTW.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ReviewController : Controller
    {
        private readonly DALTWDbContext _context;

        public ReviewController(DALTWDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var reviews = await _context.ProductReviews
                .Include(r => r.Product)
                .Include(r => r.Customer)
                .OrderByDescending(r => r.CreatedDate)
                .ToListAsync();
            return View(reviews);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var review = await _context.ProductReviews.FindAsync(id);
            if (review == null) return Json(new { success = false });

            review.IsApproved = !review.IsApproved;
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var review = await _context.ProductReviews.FindAsync(id);
            if (review == null) return Json(new { success = false });

            _context.ProductReviews.Remove(review);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> BulkDelete(List<int> ids)
        {
            if (ids == null || !ids.Any()) return Json(new { success = false });
            var reviews = await _context.ProductReviews.Where(r => ids.Contains(r.ReviewId)).ToListAsync();
            _context.ProductReviews.RemoveRange(reviews);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
    }
}