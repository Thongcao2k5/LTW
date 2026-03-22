using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using DALTW.Data.Data;
using System.Linq;
using System.Threading.Tasks;

namespace DALTW.Controllers
{
    public class BaseController : Controller
    {
        protected readonly DALTWDbContext _context;

        public BaseController(DALTWDbContext context)
        {
            _context = context;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);
            var settings = _context.SystemSettings.ToList();
            ViewBag.SystemSettings = settings;
            
            // Helper function for easier access in Views
            ViewBag.GetSetting = new System.Func<string, string>(key => 
                settings.FirstOrDefault(s => s.SettingKey == key)?.SettingValue ?? "");
        }
    }
}