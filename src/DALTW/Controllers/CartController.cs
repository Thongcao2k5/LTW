using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using DALTW.Data.Data;
using DALTW.Business.Interfaces;
using DALTW.Business.DTOs;
using DALTW.Business.Helpers;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace DALTW.Controllers
{
    public class CartController : Controller
    {
        private readonly IProductService _productService;
        private readonly DALTWDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private const string CART_SESSION_KEY = "CartSession";

        public CartController(IProductService productService, DALTWDbContext context, UserManager<IdentityUser> userManager)
        {
            _productService = productService;
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObjectFromJson<CartDto>(CART_SESSION_KEY) ?? new CartDto();
            return View(cart);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var product = await _productService.GetProductByIdAsync(productId);
            if (product == null) return Json(new { success = false, message = "Sản phẩm không tồn tại" });

            var cart = HttpContext.Session.GetObjectFromJson<CartDto>(CART_SESSION_KEY) ?? new CartDto();

            var cartItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (cartItem != null)
            {
                cartItem.Quantity += quantity;
            }
            else
            {
                cart.Items.Add(new CartItemDto
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    Slug = product.Slug,
                    ImageUrl = product.PrimaryImageUrl,
                    Price = product.MinPrice,
                    Quantity = quantity
                });
            }

            HttpContext.Session.SetObjectAsJson(CART_SESSION_KEY, cart);

            return Json(new { 
                success = true, 
                message = "Đã thêm vào giỏ hàng",
                totalItems = cart.TotalItems
            });
        }

        [HttpGet]
        public IActionResult GetCartCount()
        {
            var cart = HttpContext.Session.GetObjectFromJson<CartDto>(CART_SESSION_KEY);
            return Json(new { count = cart?.TotalItems ?? 0 });
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int productId)
        {
            var cart = HttpContext.Session.GetObjectFromJson<CartDto>(CART_SESSION_KEY);
            if (cart != null)
            {
                var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
                if (item != null)
                {
                    cart.Items.Remove(item);
                    HttpContext.Session.SetObjectAsJson(CART_SESSION_KEY, cart);
                }
            }
            return Json(new { success = true, totalItems = cart?.TotalItems ?? 0 });
        }

        public async Task<IActionResult> Checkout()
        {
            var cart = HttpContext.Session.GetObjectFromJson<CartDto>(CART_SESSION_KEY);
            if (cart == null || !cart.Items.Any()) return RedirectToAction("Index");

            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                var customer = await _context.Customers.FirstOrDefaultAsync(c => c.UserId == user.Id);
                ViewBag.Customer = customer;
                ViewBag.UserEmail = user.Email;
            }

            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(string fullName, string phone, string address, string note)
        {
            var cart = HttpContext.Session.GetObjectFromJson<CartDto>(CART_SESSION_KEY);
            if (cart == null || !cart.Items.Any()) return RedirectToAction("Index");

            var user = await _userManager.GetUserAsync(User);
            int? customerId = null;

            if (user != null)
            {
                var customer = await _context.Customers.FirstOrDefaultAsync(c => c.UserId == user.Id);
                if (customer != null) customerId = customer.CustomerId;
            }

            var order = new DALTW.Data.Models.Order
            {
                CustomerId = customerId,
                OrderDate = DateTime.Now,
                TotalAmount = cart.GrandTotal,
                Status = "pending"
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            foreach (var item in cart.Items)
            {
                var variant = await _context.ProductVariants.FirstOrDefaultAsync(v => v.ProductId == item.ProductId);
                var orderItem = new DALTW.Data.Models.OrderItem
                {
                    OrderId = order.OrderId,
                    ProductVariantId = variant?.ProductVariantId,
                    Quantity = item.Quantity,
                    Price = item.Price
                };
                _context.OrderItems.Add(orderItem);
            }

            await _context.SaveChangesAsync();
            HttpContext.Session.Remove(CART_SESSION_KEY);

            return RedirectToAction("Success", new { id = order.OrderId });
        }

        public async Task<IActionResult> Success(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null) return RedirectToAction("Index", "Home");

            return View(order);
        }
    }
}
