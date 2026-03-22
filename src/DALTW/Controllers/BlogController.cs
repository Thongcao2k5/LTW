using Microsoft.AspNetCore.Mvc;

namespace DALTW.Controllers
{
    public class BlogController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Detail(string slug)
        {
            return View();
        }
    }
}
