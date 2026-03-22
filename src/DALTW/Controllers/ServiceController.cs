using Microsoft.AspNetCore.Mvc;
<<<<<<< HEAD
=======
using DALTW.Data.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
>>>>>>> tai

namespace DALTW.Controllers
{
    public class ServiceController : Controller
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

        public ServiceController(DALTWDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var services = await _context.Services.ToListAsync();
            return View(services);
        }

        [HttpPost]
        public async Task<IActionResult> QuickBooking(string fullName, string phone, int serviceId, DateTime? serviceDate, string notes)
        {
            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(phone))
            {
                return Json(new { success = false, message = "Vui lòng nhập đầy đủ Họ tên và Số điện thoại!" });
            }

            try {
                // 1. Tìm hoặc Tạo khách hàng mới (Dựa trên SĐT)
                var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Phone == phone);
                if (customer == null)
                {
                    customer = new DALTW.Data.Models.Customer
                    {
                        FullName = fullName,
                        Phone = phone,
                        UserId = "Guest", // Hoặc gắn với tài khoản đang đăng nhập nếu có
                        Address = "Chưa cập nhật",
                        CreatedDate = DateTime.Now
                    };
                    _context.Customers.Add(customer);
                    await _context.SaveChangesAsync();
                }

                // 2. Tạo Booking mới
                var booking = new DALTW.Data.Models.ServiceBooking
                {
                    CustomerId = customer.CustomerId,
                    ServiceId = serviceId,
                    BookingDate = DateTime.Now,
                    ServiceDate = serviceDate ?? DateTime.Now.AddDays(1), // Mặc định là ngày mai nếu không chọn
                    Status = "Chờ xác nhận",
                    Notes = notes
                };

                _context.ServiceBookings.Add(booking);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Đặt lịch thành công! Nhân viên sẽ liên hệ với bạn sớm nhất." });
            }
            catch (Exception ex) {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        public IActionResult Detail(int id)
        {
            var service = _context.Services.FirstOrDefault(s => s.ServiceId == id);
            if (service == null) return NotFound();
            return View(service);
>>>>>>> tai
        }

        public IActionResult Booking()
        {
            return View();
        }

        public IActionResult BookingSuccess()
        {
            return View();
        }
    }
}
