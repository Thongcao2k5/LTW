using Microsoft.AspNetCore.Mvc;
<<<<<<< HEAD
=======
using Microsoft.EntityFrameworkCore;
using DALTW.Data.Data;
using System.Linq;
using System.Threading.Tasks;
>>>>>>> tai

namespace DALTW.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : Controller
    {
<<<<<<< HEAD
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Dashboard");
=======
        private readonly DALTWDbContext _context;

        public HomeController(DALTWDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Lấy một số thông tin thống kê cơ bản cho Dashboard
            ViewBag.TotalProducts = await _context.Products.CountAsync();
            ViewBag.TotalOrders = await _context.Orders.CountAsync();
            ViewBag.TotalCustomers = await _context.Customers.CountAsync();
            ViewBag.TotalRevenue = await _context.Orders.SumAsync(o => o.TotalAmount);
            
            // Lấy 5 đơn hàng mới nhất
            var recentOrders = await _context.Orders
                .Include(o => o.Customer)
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .ToListAsync();

            return View(recentOrders);
>>>>>>> tai
        }
    }
}
