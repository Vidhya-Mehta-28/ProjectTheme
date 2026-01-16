using Microsoft.AspNetCore.Mvc;

namespace ProjectTheme.Controllers
{
    public class MeetingTypeController : Controller
    {
        public IActionResult MeetingTypeList()
        {
            return View();
        }
        public IActionResult MeetingTypeAddEdit()
        {
            return View();
        }
    }
}
