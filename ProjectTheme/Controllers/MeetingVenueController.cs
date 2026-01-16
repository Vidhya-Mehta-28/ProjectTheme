using Microsoft.AspNetCore.Mvc;

namespace ProjectTheme.Controllers
{
    public class MeetingVenueController : Controller
    {
        public IActionResult MeetingVenueList()
        {
            return View();
        }
        public IActionResult MeetingVenueAddEdit()
        {
            return View();
        }
    }
}
