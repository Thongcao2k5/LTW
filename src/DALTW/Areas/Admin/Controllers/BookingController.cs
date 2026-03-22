using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DALTW.Data.Data;
using System.Linq;
using System.Threading.Tasks;
<<<<<<< HEAD
using System.Collections.Generic;
=======
>>>>>>> tai

namespace DALTW.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BookingController : Controller
    {
        private readonly DALTWDbContext _context;

        public BookingController(DALTWDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
<<<<<<< HEAD
            try 
            {
                var bookings = await _context.ServiceBookings
                    .Include(b => b.Customer)
                    .Include(b => b.Service)
                    .OrderByDescending(b => b.BookingDate)
                    .ToListAsync();
                
                return View(bookings ?? new List<DALTW.Data.Models.ServiceBooking>());
            }
            catch (System.Exception ex)
            {
                // Nếu lỗi DB, trả về danh sách rỗng thay vì làm sập trang
                return View(new List<DALTW.Data.Models.ServiceBooking>());
            }
=======
            var bookings = await _context.ServiceBookings
                .Include(b => b.Customer)
                .Include(b => b.Service)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
            return View(bookings);
>>>>>>> tai
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var booking = await _context.ServiceBookings.FindAsync(id);
            if (booking == null) return Json(new { success = false });

            booking.Status = status;
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
<<<<<<< HEAD

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var booking = await _context.ServiceBookings.FindAsync(id);
            if (booking == null) return Json(new { success = false });
            _context.ServiceBookings.Remove(booking);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> BulkDelete(List<int> ids)
        {
            if (ids == null || !ids.Any()) return Json(new { success = false });
            var bookings = await _context.ServiceBookings.Where(b => ids.Contains(b.BookingId)).ToListAsync();
            _context.ServiceBookings.RemoveRange(bookings);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
    }
}
=======
    }
}
>>>>>>> tai
