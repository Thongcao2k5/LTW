using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DALTW.Data.Data;
using System.Linq;
using System.Threading.Tasks;

namespace DALTW.ViewComponents
{
    public class MegaMenuViewComponent : ViewComponent
    {
        private readonly DALTWDbContext _context;

        public MegaMenuViewComponent(DALTWDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _context.Categories
                .Where(c => c.IsActive && c.ParentId == null)
                .Include(c => c.SubCategories.Where(sc => sc.IsActive).OrderBy(sc => sc.DisplayOrder))
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();

            return View(categories);
        }
    }
}
