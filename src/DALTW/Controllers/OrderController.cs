using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using DALTW.Data.Data;
using System.Threading.Tasks;
using System.Linq;

namespace DALTW.Controllers
{
    public class OrderController : Controller
    {
        private readonly DALTWDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public OrderController(DALTWDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.UserId == user.Id);
            if (customer == null) return View(new System.Collections.Generic.List<DALTW.Data.Models.Order>());

            var orders = await _context.Orders
                .Where(o => o.CustomerId == customer.CustomerId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.UserId == user.Id);
            if (customer == null) return NotFound();
            
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.ProductVariant)
                .ThenInclude(pv => pv.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id && o.CustomerId == customer.CustomerId);

            if (order == null) return NotFound();

            return View(order);
        }

        public IActionResult Tracking()
        {
            return View();
        }
    }
}
