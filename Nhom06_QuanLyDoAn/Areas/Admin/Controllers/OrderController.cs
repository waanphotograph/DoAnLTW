using Nhom06_QuanLyDoAn.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Nhom06_QuanLyDoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? status)
        {
            var query = _context.DonHangs
                .Include(o => o.TaiKhoan)
                .OrderByDescending(o => o.NgayDat)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(o => o.TrangThaiDonHang == status);
            }

            ViewBag.CurrentStatus = status;
            return View(query.ToList());
        }

        public IActionResult Details(int id)
        {
            var order = _context.DonHangs
                .Include(o => o.TaiKhoan)
                .Include(o => o.ChiTietDonHangs)
                    .ThenInclude(od => od.SanPham)
                .FirstOrDefault(o => o.MaDH == id);

            if (order == null) return NotFound();

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(int id, string status)
        {
            var order = _context.DonHangs.Find(id);
            if (order == null) return NotFound();

            order.TrangThaiDonHang = status;
            _context.SaveChanges();

            TempData["Success"] = $"Đã cập nhật đơn hàng #{id} sang trạng thái: {status}";
            return RedirectToAction(nameof(Details), new { id = id });
        }
    }
}
