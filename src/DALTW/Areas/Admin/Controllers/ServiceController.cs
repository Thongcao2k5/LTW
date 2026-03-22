using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DALTW.Data.Data;
using DALTW.Data.Models;
<<<<<<< HEAD
using System.Collections.Generic;
using System.Linq;
=======
>>>>>>> tai
using System.Threading.Tasks;

namespace DALTW.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ServiceController : Controller
    {
        private readonly DALTWDbContext _context;

        public ServiceController(DALTWDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
<<<<<<< HEAD
            var services = await _context.Services.OrderByDescending(s => s.ServiceId).ToListAsync();
            return View(services);
        }

        [HttpPost]
        public async Task<IActionResult> Upsert(Service service)
        {
            if (string.IsNullOrEmpty(service.ServiceName)) 
                return Json(new { success = false, message = "Tên dịch vụ không được để trống" });

            if (service.ServiceId == 0) // Create
            {
                _context.Services.Add(service);
            }
            else // Update
            {
                var existing = await _context.Services.FindAsync(service.ServiceId);
                if (existing == null) return Json(new { success = false, message = "Không tìm thấy dịch vụ" });
                
                existing.ServiceName = service.ServiceName;
                existing.Price = service.Price;
                existing.Description = service.Description;
                existing.ImageUrl = service.ImageUrl;
                existing.IsActive = service.IsActive;
                _context.Services.Update(existing);
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service == null) return Json(new { success = false });

            _context.Services.Remove(service);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> BulkDelete(List<int> ids)
        {
            if (ids == null || !ids.Any()) return Json(new { success = false });
            var services = await _context.Services.Where(s => ids.Contains(s.ServiceId)).ToListAsync();
            _context.Services.RemoveRange(services);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
    }
}
=======
            var services = await _context.Services.ToListAsync();
            return View(services);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Service service)
        {
            if (ModelState.IsValid)
            {
                _context.Services.Add(service);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(service);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service == null) return NotFound();
            return View(service);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Service service)
        {
            if (ModelState.IsValid)
            {
                _context.Services.Update(service);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(service);
        }
    }
}
>>>>>>> tai
