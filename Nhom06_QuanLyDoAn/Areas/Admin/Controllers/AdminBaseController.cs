using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Nhom06_QuanLyDoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,NhanVien")]
    public class AdminBaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

            var controllerName = RouteData.Values["controller"]?.ToString() ?? "";
            ViewData["ActiveMenu"] = controllerName;
            ViewData["AdminName"] = HttpContext.Session.GetString("FullName")
                ?? User.Identity?.Name
                ?? "Admin";
        }
    }
}