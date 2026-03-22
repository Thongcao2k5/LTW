using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DALTW.Data.Data;
using DALTW.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DALTW.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class InventoryController : Controller
    {
        private readonly DALTWDbContext _context;

        public InventoryController(DALTWDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var stock = await _context.ProductVariants
                .Include(pv => pv.Product)
                .Include(pv => pv.BaseUnit)
                .ToListAsync();

            var unitConversions = await _context.VariantUnits
                .Include(vu => vu.Unit)
                .ToListAsync();
            
            ViewBag.UnitConversions = unitConversions;
            return View(stock);
        }

        public async Task<IActionResult> History()
        {
            var history = await _context.InventoryTransactions
                .Include(t => t.ProductVariant)
                    .ThenInclude(pv => pv.Product)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();
            return View(history);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStock(int variantId, decimal quantity, int? unitId, string note)
        {
            var variant = await _context.ProductVariants.FindAsync(variantId);
            if (variant == null) return Json(new { success = false, message = "Không tìm thấy sản phẩm" });

            decimal actualQuantity = quantity;
            string unitName = "Cái"; // Mặc định

            if (unitId.HasValue)
            {
                var conversion = await _context.VariantUnits
                    .Include(u => u.Unit)
                    .FirstOrDefaultAsync(vu => vu.ProductVariantId == variantId && vu.UnitId == unitId.Value);

                if (conversion != null)
                {
                    actualQuantity = quantity * conversion.QuantityInBase;
                    unitName = conversion.Unit?.UnitName ?? "Đơn vị";
                }
            }

            // Cập nhật tồn kho
            variant.StockQuantity += (int)actualQuantity;

            // Lưu lịch sử
            var transaction = new InventoryTransaction
            {
                ProductVariantId = variantId,
                Quantity = (int)actualQuantity,
                TransactionType = "IN",
                TransactionDate = DateTime.Now,
                Note = string.IsNullOrEmpty(note) ? $"Nhập {quantity} {unitName}" : note
            };

            _context.InventoryTransactions.Add(transaction);
            await _context.SaveChangesAsync();

            // Trả về số lượng mới để cập nhật UI
            return Json(new { 
                success = true, 
                newStock = variant.StockQuantity,
                message = $"Đã nhập thành công {actualQuantity} đơn vị gốc. Tồn kho mới: {variant.StockQuantity}"
            });
        }
    }
}
