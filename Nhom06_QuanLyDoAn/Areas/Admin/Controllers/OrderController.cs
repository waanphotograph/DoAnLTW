using Nhom06_QuanLyDoAn.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Nhom06_QuanLyDoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,NhanVien")]
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<OrderController> _logger;

        public OrderController(ApplicationDbContext context, ILogger<OrderController> logger)
        {
            _context = context;
            _logger = logger;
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
            var order = _context.DonHangs
                .Include(o => o.ChiTietDonHangs)
                .FirstOrDefault(o => o.MaDH == id);

            if (order == null) return NotFound();

            if (order.TrangThaiDonHang == status)
            {
                return RedirectToAction(nameof(Details), new { id });
            }

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var previousStatus = order.TrangThaiDonHang;

                if (previousStatus != "Đã hủy" && status == "Đã hủy")
                {
                    foreach (var detail in order.ChiTietDonHangs)
                    {
                        var product = _context.SanPhams.Find(detail.MaSP);
                        if (product != null)
                        {
                            product.SoLuongTon += detail.SoLuong;
                        }
                    }

                    if (order.MaKM.HasValue)
                    {
                        var voucher = _context.KhuyenMais.Find(order.MaKM.Value);
                        if (voucher != null)
                        {
                            voucher.SoLuongConLai += 1;
                        }
                    }
                }
                else if (previousStatus == "Đã hủy" && status != "Đã hủy")
                {
                    foreach (var detail in order.ChiTietDonHangs)
                    {
                        var product = _context.SanPhams.Find(detail.MaSP);
                        if (product == null || product.SoLuongTon < detail.SoLuong)
                        {
                            transaction.Rollback();
                            TempData["Error"] = $"Không đủ tồn kho để khôi phục đơn hàng #{id}.";
                            return RedirectToAction(nameof(Details), new { id });
                        }
                        product.SoLuongTon -= detail.SoLuong;
                    }
                }

                order.TrangThaiDonHang = status;
                if (status == "Hoàn thành")
                {
                    order.TrangThaiThanhToan = "Đã thanh toán";
                }

                _context.SaveChanges();
                transaction.Commit();

                _logger.LogInformation("Order #{OrderId} status changed from {OldStatus} to {NewStatus}", id, previousStatus, status);
                TempData["Success"] = $"Đã cập nhật đơn hàng #{id} sang trạng thái: {status}";
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.LogError(ex, "Failed to update status for order #{OrderId}", id);
                TempData["Error"] = "Cập nhật trạng thái đơn hàng thất bại.";
            }

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
