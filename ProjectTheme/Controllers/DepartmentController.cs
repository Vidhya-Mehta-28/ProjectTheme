using Microsoft.AspNetCore.Mvc;

namespace ProjectTheme.Controllers
{
    public class DepartmentController : Controller
    {
        public IActionResult DepartmentList()
        {
            return View();
        }
        public IActionResult DepartmentAddEdit()
        {
            return View();
        }
         
    }
}
