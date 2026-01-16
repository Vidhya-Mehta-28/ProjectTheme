using Microsoft.AspNetCore.Mvc;

namespace ProjectTheme.Controllers
{
    public class StaffController : Controller
    {
        public IActionResult StaffList()
        {
            return View();
        }
        public IActionResult StaffAddEdit()
        {
            return View();
        }
    }
}
