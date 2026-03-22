using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DALTW.Data.Data;
<<<<<<< HEAD
using System.Collections.Generic;
using System.Linq;
=======
>>>>>>> tai
using System.Threading.Tasks;

namespace DALTW.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CustomerController : Controller
    {
        private readonly DALTWDbContext _context;

        public CustomerController(DALTWDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
<<<<<<< HEAD
            var customers = await _context.Customers.OrderByDescending(c => c.CreatedDate).ToListAsync();
            return View(customers);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return Json(new { success = false });

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> BulkDelete(List<int> ids)
        {
            if (ids == null || !ids.Any()) return Json(new { success = false });
            var customers = await _context.Customers.Where(c => ids.Contains(c.CustomerId)).ToListAsync();
            _context.Customers.RemoveRange(customers);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
    }
}
=======
            var customers = await _context.Customers.ToListAsync();
            return View(customers);
        }
    }
}
>>>>>>> tai
