using Microsoft.AspNetCore.Mvc;

namespace Nhom06_QuanLyDoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
