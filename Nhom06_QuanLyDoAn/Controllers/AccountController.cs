using Nhom06_QuanLyDoAn.Data;
using Nhom06_QuanLyDoAn.Models;
using Microsoft.AspNetCore.Mvc;

namespace Nhom06_QuanLyDoAn.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string username, string password)
        {
            var acc = _context.TaiKhoans.FirstOrDefault(a =>
                a.TenDangNhap == username && a.MatKhauHash == password && a.TrangThaiHoatDong);

            if (acc == null)
            {
                ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu!";
                return View();
            }

            HttpContext.Session.SetInt32("AccountId", acc.MaTK);
            HttpContext.Session.SetString("FullName", acc.HoTen ?? acc.TenDangNhap);
            HttpContext.Session.SetString("Role", acc.VaiTro ?? "User");

            if (acc.VaiTro == "Admin" || acc.VaiTro == "NhanVien")
            {
                return RedirectToAction("Index", "Order", new { area = "Admin" });
            }

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(TaiKhoan account)
        {
            ModelState.Remove("VaiTro");

            if (string.IsNullOrWhiteSpace(account.Email))
            {
                account.Email = account.TenDangNhap;
            }

            if (_context.TaiKhoans.Any(a => a.TenDangNhap == account.TenDangNhap))
            {
                ViewBag.Error = "Tên đăng nhập này đã tồn tại!";
                return View(account);
            }

            if (ModelState.IsValid)
            {
                account.VaiTro = "User";
                account.TrangThaiHoatDong = true;
                account.NgayTao = DateTime.Now;

                _context.TaiKhoans.Add(account);
                _context.SaveChanges();

                TempData["Success"] = "Đăng ký thành công! Vui lòng đăng nhập.";
                return RedirectToAction("Login");
            }

            return View(account);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
