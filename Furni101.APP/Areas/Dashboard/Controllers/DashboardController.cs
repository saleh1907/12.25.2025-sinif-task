using Microsoft.AspNetCore.Mvc;

namespace Furni101.APP.Areas.Dashboard.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return Content("Admin Panel");
        }
    }
}
