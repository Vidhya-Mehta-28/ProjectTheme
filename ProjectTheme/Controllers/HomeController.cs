using Microsoft.AspNetCore.Mvc;

namespace ProjectTheme.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
