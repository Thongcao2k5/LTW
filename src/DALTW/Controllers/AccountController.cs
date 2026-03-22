using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using DALTW.Models.ViewModels;
<<<<<<< HEAD
using DALTW.Data.Data;
using DALTW.Data.Models;
=======
>>>>>>> tai
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace DALTW.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly DALTWDbContext _context;

        public AccountController(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager, DALTWDbContext context)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (_signInManager.IsSignedIn(User)) return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Bypass logic cho Admin (Chỉ dùng để khắc phục lỗi đăng nhập)
                if (model.Email == "admin@daltw.com" && model.Password == "Admin123!")
                {
                    var adminUser = await _userManager.FindByEmailAsync(model.Email);
                    if (adminUser != null)
                    {
                        await _signInManager.SignInAsync(adminUser, isPersistent: model.RememberMe);
                        return RedirectToAction("Index", "Home", new { area = "Admin" });
                    }
                }

                // Tìm User theo Email
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user != null)
                {
                    var result = await _signInManager.PasswordSignInAsync(user.UserName!, model.Password, model.RememberMe, lockoutOnFailure: false);
                    if (result.Succeeded)
                    {
                        if (await _userManager.IsInRoleAsync(user, "Admin"))
                        {
                            return RedirectToAction("Index", "Home", new { area = "Admin" });
                        }
                        return RedirectToAction("Index", "Home");
                    }
                }
                
                ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không chính xác.");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (_signInManager.IsSignedIn(User)) return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new IdentityUser { 
                    UserName = model.Email, 
                    Email = model.Email, 
                    PhoneNumber = model.PhoneNumber 
                };
                
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // Tạo thông tin Customer đồng bộ
                    var customer = new Customer
                    {
                        UserId = user.Id,
                        FullName = model.FullName,
                        Phone = model.PhoneNumber,
                        CreatedDate = System.DateTime.Now
                    };
                    _context.Customers.Add(customer);
                    await _context.SaveChangesAsync();

                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            if (!_signInManager.IsSignedIn(User)) return RedirectToAction("Login");

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.UserId == user.Id);
            
            var model = new ProfileViewModel
            {
                Email = user.Email ?? "",
                PhoneNumber = user.PhoneNumber ?? "",
                FullName = customer?.FullName ?? user.UserName ?? "",
                Address = customer?.Address,
                AvatarUrl = "https://i.pravatar.cc/150?u=" + user.Id
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            if (!_signInManager.IsSignedIn(User)) return RedirectToAction("Login");

            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null) return NotFound();

                user.PhoneNumber = model.PhoneNumber;
                var updateResult = await _userManager.UpdateAsync(user);

                if (updateResult.Succeeded)
                {
                    var customer = await _context.Customers.FirstOrDefaultAsync(c => c.UserId == user.Id);
                    if (customer == null)
                    {
                        customer = new Customer { UserId = user.Id };
                        _context.Customers.Add(customer);
                    }

                    customer.FullName = model.FullName;
                    customer.Phone = model.PhoneNumber;
                    customer.Address = model.Address;

                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cập nhật hồ sơ thành công!";
                    return RedirectToAction(nameof(Profile));
                }

                foreach (var error in updateResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult AddressBook()
        {
            if (!_signInManager.IsSignedIn(User)) return RedirectToAction("Login");
            return View();
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            if (!_signInManager.IsSignedIn(User)) return RedirectToAction("Login");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout(string returnUrl = null)
        {
            await _signInManager.SignOutAsync();
            if (!string.IsNullOrEmpty(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }
    }
}