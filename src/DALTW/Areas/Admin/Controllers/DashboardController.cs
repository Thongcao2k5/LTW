using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DALTW.Data.Data;
using Microsoft.AspNetCore.Authorization;

namespace DALTW.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        private readonly DALTWDbContext _context;

        public DashboardController(DALTWDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate)
        {
            // Mặc định là từ đầu tháng đến hiện tại nếu không chọn ngày
            var start = startDate ?? new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var end = endDate ?? DateTime.Now;
            
            // Đảm bảo lấy hết dữ liệu của ngày cuối cùng (đến 23:59:59)
            var endOfDay = end.Date.AddDays(1).AddTicks(-1);

            ViewBag.StartDate = start.ToString("yyyy-MM-dd");
            ViewBag.EndDate = end.ToString("yyyy-MM-dd");

            // 1. Thống kê theo khoảng thời gian được lọc
            var filteredOrders = _context.Orders.Where(o => o.OrderDate >= start && o.OrderDate <= endOfDay && o.Status != "Cancelled");

            ViewBag.TotalRevenue = await filteredOrders.SumAsync(o => (decimal?)o.TotalAmount) ?? 0;
            ViewBag.TotalOrders = await filteredOrders.CountAsync();
            
            // Tổng khách hàng và sản phẩm (thường là tổng hệ thống, không theo ngày)
            ViewBag.TotalCustomers = await _context.Customers.CountAsync();
            ViewBag.TotalProducts = await _context.Products.CountAsync();

            // 2. Lấy 5 đơn hàng mới nhất (luôn lấy mới nhất hệ thống)
            var latestOrders = await _context.Orders
                .Include(o => o.Customer)
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .ToListAsync();

            // 3. Dữ liệu biểu đồ doanh thu 12 tháng (cố định theo năm hiện tại để so sánh)
            var currentYear = DateTime.Now.Year;
            var monthlyData = await _context.Orders
                .Where(o => o.OrderDate.Year == currentYear && o.Status != "Cancelled")
                .GroupBy(o => o.OrderDate.Month)
                .Select(g => new { Month = g.Key, Total = g.Sum(o => o.TotalAmount) })
                .ToListAsync();

            decimal[] revenueArray = new decimal[12];
            foreach (var item in monthlyData)
            {
                revenueArray[item.Month - 1] = item.Total;
            }
            ViewBag.RevenueData = revenueArray;

            return View(latestOrders);
        }
    }
}
