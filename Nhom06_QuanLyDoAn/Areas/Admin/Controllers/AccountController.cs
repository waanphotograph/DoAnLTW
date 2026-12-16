using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nhom06_QuanLyDoAn.Data;

namespace Nhom06_QuanLyDoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,NhanVien")]
    public class AccountController : AdminBaseController
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int? GetCurrentAdminId()
        {
            var sessionId = HttpContext.Session.GetInt32("AccountId");
            if (sessionId.HasValue) return sessionId.Value;

            if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var claimId))
            {
                return claimId;
            }

            return null;
        }

        public IActionResult Index(string? search, string? role, string? status)
        {
            var query = _context.TaiKhoans.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim().ToLower();
                query = query.Where(t =>
                    t.TenDangNhap.ToLower().Contains(keyword) ||
                    t.HoTen.ToLower().Contains(keyword) ||
                    (t.Email != null && t.Email.ToLower().Contains(keyword)) ||
                    (t.SoDienThoai != null && t.SoDienThoai.Contains(keyword)));
            }

            if (!string.IsNullOrWhiteSpace(role))
            {
                query = query.Where(t => t.VaiTro == role);
            }

            var cleanStatus = status?.Trim().ToLower() ?? "";
            if (cleanStatus == "active")
            {
                query = query.Where(t => t.TrangThaiHoatDong);
            }
            else if (cleanStatus == "locked")
            {
                query = query.Where(t => !t.TrangThaiHoatDong);
            }

            ViewBag.Search = search?.Trim() ?? "";
            ViewBag.Role = role?.Trim() ?? "";
            ViewBag.Status = cleanStatus;
            ViewBag.CurrentAdminId = GetCurrentAdminId();
            ViewData["ActiveMenu"] = "Account";

            return View(query.OrderBy(t => t.MaTK).ToList());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleStatus(int id)
        {
            var currentId = GetCurrentAdminId();
            if (currentId == id)
            {
                TempData["Error"] = "Không thể tự khóa tài khoản đang đăng nhập.";
                return RedirectToAction(nameof(Index));
            }

            var acc = _context.TaiKhoans.Find(id);
            if (acc == null) return NotFound();

            acc.TrangThaiHoatDong = !acc.TrangThaiHoatDong;
            _context.SaveChanges();

            TempData["Success"] = acc.TrangThaiHoatDong
                ? $"Đã mở khóa tài khoản {acc.TenDangNhap}."
                : $"Đã khóa tài khoản {acc.TenDangNhap}.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangeRole(int id, string vaiTro)
        {
            var currentId = GetCurrentAdminId();
            if (currentId == id)
            {
                TempData["Error"] = "Không thể tự thay đổi quyền của tài khoản đang đăng nhập.";
                return RedirectToAction(nameof(Index));
            }

            if (vaiTro != "Admin" && vaiTro != "NhanVien" && vaiTro != "User")
            {
                TempData["Error"] = "Vai trò không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            var acc = _context.TaiKhoans.Find(id);
            if (acc == null) return NotFound();

            acc.VaiTro = vaiTro;
            _context.SaveChanges();

            TempData["Success"] = $"Đã cập nhật quyền của {acc.TenDangNhap} thành {vaiTro}.";
            return RedirectToAction(nameof(Index));
        }
    }
}
