using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DALTW.Data.Data;
using DALTW.Data.Models;
<<<<<<< HEAD
using System;
using System.Collections.Generic;
using System.Linq;
=======
>>>>>>> tai
using System.Threading.Tasks;

namespace DALTW.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PromotionController : Controller
    {
        private readonly DALTWDbContext _context;

        public PromotionController(DALTWDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
<<<<<<< HEAD
            var promotions = await _context.Promotions.OrderByDescending(p => p.StartDate).ToListAsync();
=======
            var promotions = await _context.Promotions.ToListAsync();
>>>>>>> tai
            return View(promotions);
        }

        [HttpPost]
        public async Task<IActionResult> Upsert(Promotion promotion)
        {
<<<<<<< HEAD
            if (string.IsNullOrEmpty(promotion.PromotionName))
                return Json(new { success = false, message = "Tên khuyến mãi không được để trống" });

            if (promotion.PromotionId == 0)
            {
                _context.Promotions.Add(promotion);
            }
            else
            {
                var existing = await _context.Promotions.FindAsync(promotion.PromotionId);
                if (existing == null) return Json(new { success = false, message = "Không tìm thấy thông tin" });

                existing.PromotionName = promotion.PromotionName;
                existing.Description = promotion.Description;
                existing.DiscountPercentage = promotion.DiscountPercentage;
                existing.StartDate = promotion.StartDate;
                existing.EndDate = promotion.EndDate;
                existing.IsActive = promotion.IsActive;
                _context.Promotions.Update(existing);
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var promo = await _context.Promotions.FindAsync(id);
            if (promo == null) return Json(new { success = false });

            _context.Promotions.Remove(promo);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> BulkDelete(List<int> ids)
        {
            if (ids == null || !ids.Any()) return Json(new { success = false });
            var promos = await _context.Promotions.Where(p => ids.Contains(p.PromotionId)).ToListAsync();
            _context.Promotions.RemoveRange(promos);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var promo = await _context.Promotions.FindAsync(id);
            if (promo == null) return Json(new { success = false });

            promo.IsActive = !promo.IsActive;
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
    }
}
=======
            if (ModelState.IsValid)
            {
                if (promotion.PromotionId == 0)
                    _context.Promotions.Add(promotion);
                else
                    _context.Promotions.Update(promotion);

                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }
    }
}
>>>>>>> tai
