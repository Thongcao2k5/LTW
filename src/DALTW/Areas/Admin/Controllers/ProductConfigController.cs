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
    public class ProductConfigController : Controller
    {
        private readonly DALTWDbContext _context;

        public ProductConfigController(DALTWDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.CountCat = await _context.Categories.CountAsync();
            ViewBag.CountBrand = await _context.Brands.CountAsync();
            ViewBag.CountUnit = await _context.Units.CountAsync();
            ViewBag.CountAttr = await _context.ProductAttributes.CountAsync();

            var settings = await _context.SystemSettings.ToListAsync();
            return View(settings);
        }

        public async Task<IActionResult> Manage()
        {
            ViewBag.Attributes = await _context.ProductAttributes.Include(a => a.AttributeValues).ToListAsync();
            ViewBag.Units = await _context.Units.ToListAsync();
            ViewBag.Brands = await _context.Brands.ToListAsync();
            ViewBag.Settings = await _context.SystemSettings.ToListAsync();

            return View();
        }

        #region System Settings
        [HttpPost]
        public async Task<IActionResult> SaveSettings(Dictionary<string, string> settings)
        {
            try
            {
                foreach (var item in settings)
                {
                    var setting = await _context.SystemSettings.FirstOrDefaultAsync(s => s.SettingKey == item.Key);
                    if (setting != null)
                    {
                        setting.SettingValue = item.Value;
                    }
                    else
                    {
                        _context.SystemSettings.Add(new SystemSetting { SettingKey = item.Key, SettingValue = item.Value });
                    }
                }
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            catch { return Json(new { success = false }); }
        }
        #endregion

        #region Attributes
        [HttpPost]
        public async Task<IActionResult> UpsertAttribute(int? id, string name)
        {
            if (string.IsNullOrEmpty(name)) return Json(new { success = false, message = "Tên không được để trống" });
            if (id == null || id == 0)
            {
                _context.ProductAttributes.Add(new ProductAttribute { AttributeName = name });
            }
            else
            {
                var attr = await _context.ProductAttributes.FindAsync(id);
                if (attr == null) return Json(new { success = false });
                attr.AttributeName = name;
            }
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAttribute(int id)
        {
            var attr = await _context.ProductAttributes.Include(a => a.AttributeValues).FirstOrDefaultAsync(a => a.AttributeId == id);
            if (attr == null) return Json(new { success = false });
            _context.ProductAttributes.Remove(attr);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> AddValue(int attrId, string value)
        {
            if (string.IsNullOrEmpty(value)) return Json(new { success = false });
            _context.AttributeValues.Add(new AttributeValue { AttributeId = attrId, Value = value });
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteValue(int id)
        {
            var val = await _context.AttributeValues.FindAsync(id);
            if (val == null) return Json(new { success = false });
            _context.AttributeValues.Remove(val);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
        #endregion

        #region Units
        [HttpPost]
        public async Task<IActionResult> UpsertUnit(int? id, string name, string symbol)
        {
            if (string.IsNullOrEmpty(name)) return Json(new { success = false });
            if (id == null || id == 0)
            {
                _context.Units.Add(new Unit { UnitName = name, Symbol = symbol });
            }
            else
            {
                var unit = await _context.Units.FindAsync(id);
                if (unit == null) return Json(new { success = false });
                unit.UnitName = name;
                unit.Symbol = symbol;
            }
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUnit(int id)
        {
            var unit = await _context.Units.FindAsync(id);
            if (unit == null) return Json(new { success = false });
            _context.Units.Remove(unit);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
        #endregion

        #region Brands
        [HttpPost]
        public async Task<IActionResult> UpsertBrand(int? id, string name, string description)
        {
            if (string.IsNullOrEmpty(name)) return Json(new { success = false });
            if (id == null || id == 0)
            {
                _context.Brands.Add(new Brand { BrandName = name, Description = description });
            }
            else
            {
                var brand = await _context.Brands.FindAsync(id);
                if (brand == null) return Json(new { success = false });
                brand.BrandName = name;
                brand.Description = description;
            }
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteBrand(int id)
        {
            var brand = await _context.Brands.FindAsync(id);
            if (brand == null) return Json(new { success = false });
            _context.Brands.Remove(brand);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
        #endregion
    }
}