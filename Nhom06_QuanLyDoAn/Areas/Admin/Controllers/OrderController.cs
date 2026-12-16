using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nhom06_QuanLyDoAn.Data;
using Nhom06_QuanLyDoAn.Models;

namespace Nhom06_QuanLyDoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,NhanVien")]
    public class OrderController : AdminBaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<OrderController> _logger;

        private static readonly string[] ValidStatuses =
        {
            "Chờ duyệt",
            "Đang giao",
            "Hoàn thành",
            "Đã hủy"
        };

        public OrderController(ApplicationDbContext context, ILogger<OrderController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index(
            string? search,
            string? status,
            string? paymentStatus,
            decimal? minTotal,
            decimal? maxTotal,
            DateOnly? fromDate,
            DateOnly? toDate)
        {
            var query = _context.DonHangs
                .AsNoTracking()
                .Include(o => o.TaiKhoan)
                .Include(o => o.KhuyenMai)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim().ToLower();
                query = query.Where(o =>
                    o.MaDH.ToString().Contains(keyword) ||
                    (o.TenNguoiNhan != null && o.TenNguoiNhan.ToLower().Contains(keyword)) ||
                    (o.SdtNguoiNhan != null && o.SdtNguoiNhan.ToLower().Contains(keyword)) ||
                    (o.DiaChiGiaoHang != null && o.DiaChiGiaoHang.ToLower().Contains(keyword)) ||
                    (o.TaiKhoan != null && o.TaiKhoan.HoTen != null && o.TaiKhoan.HoTen.ToLower().Contains(keyword)));
            }

            var cleanStatus = status?.Trim() ?? "";
            if (!string.IsNullOrWhiteSpace(cleanStatus))
            {
                query = query.Where(o => o.TrangThaiDonHang == cleanStatus);
            }

            var cleanPaymentStatus = paymentStatus?.Trim() ?? "";
            if (!string.IsNullOrWhiteSpace(cleanPaymentStatus))
            {
                query = query.Where(o => o.TrangThaiThanhToan == cleanPaymentStatus);
            }

            if (minTotal.HasValue)
            {
                query = query.Where(o => o.TongThanhToan >= minTotal.Value);
            }

            if (maxTotal.HasValue)
            {
                query = query.Where(o => o.TongThanhToan <= maxTotal.Value);
            }

            if (fromDate.HasValue)
            {
                var startDt = fromDate.Value.ToDateTime(TimeOnly.MinValue);
                query = query.Where(o => o.NgayDat >= startDt);
            }

            if (toDate.HasValue)
            {
                var endDt = toDate.Value.ToDateTime(TimeOnly.MaxValue);
                query = query.Where(o => o.NgayDat <= endDt);
            }

            ViewBag.Search = search?.Trim() ?? "";
            ViewBag.CurrentStatus = cleanStatus;
            ViewBag.PaymentStatus = cleanPaymentStatus;
            ViewBag.MinTotal = minTotal;
            ViewBag.MaxTotal = maxTotal;
            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate;

            return View(query.OrderByDescending(o => o.NgayDat).ThenByDescending(o => o.MaDH).ToList());
        }

        public IActionResult Details(int id)
        {
            var order = _context.DonHangs
                .AsNoTracking()
                .Include(o => o.TaiKhoan)
                .Include(o => o.KhuyenMai)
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
            var newStatus = status?.Trim() ?? "";
            if (!ValidStatuses.Contains(newStatus))
            {
                TempData["Error"] = "Trạng thái đơn hàng không hợp lệ.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var order = _context.DonHangs
                .Include(o => o.ChiTietDonHangs)
                .FirstOrDefault(o => o.MaDH == id);

            if (order == null) return NotFound();

            var previousStatus = order.TrangThaiDonHang;
            if (previousStatus == newStatus)
            {
                return RedirectToAction(nameof(Details), new { id });
            }

            if (previousStatus == "Hoàn thành")
            {
                TempData["Error"] = $"Đơn hàng #{id} đã hoàn thành, không thể thay đổi trạng thái.";
                return RedirectToAction(nameof(Details), new { id });
            }

            if (previousStatus == "Đã hủy" && newStatus == "Hoàn thành")
            {
                TempData["Error"] = $"Không thể chuyển trực tiếp đơn hàng #{id} từ Đã hủy sang Hoàn thành.";
                return RedirectToAction(nameof(Details), new { id });
            }

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                if (previousStatus != "Đã hủy" && newStatus == "Đã hủy")
                {
                    foreach (var detail in order.ChiTietDonHangs)
                    {
                        var product = _context.SanPhams.FirstOrDefault(p => p.MaSP == detail.MaSP);
                        if (product != null)
                        {
                            product.SoLuongTon += detail.SoLuong;
                            if (product.SoLuongTon > 0 && product.TrangThai == "Hết hàng")
                            {
                                product.TrangThai = "Đang bán";
                            }
                        }
                    }

                    if (order.MaKM.HasValue)
                    {
                        var voucher = _context.KhuyenMais.FirstOrDefault(km => km.MaKM == order.MaKM.Value);
                        if (voucher != null)
                        {
                            voucher.SoLuongConLai += 1;
                        }
                    }
                }
                else if (previousStatus == "Đã hủy" && newStatus != "Đã hủy")
                {
                    foreach (var detail in order.ChiTietDonHangs)
                    {
                        var product = _context.SanPhams.FirstOrDefault(p => p.MaSP == detail.MaSP);
                        if (product == null || product.SoLuongTon < detail.SoLuong)
                        {
                            transaction.Rollback();
                            TempData["Error"] = $"Không đủ tồn kho để khôi phục đơn hàng #{id}.";
                            return RedirectToAction(nameof(Details), new { id });
                        }
                        product.SoLuongTon -= detail.SoLuong;
                        if (product.SoLuongTon == 0)
                        {
                            product.TrangThai = "Hết hàng";
                        }
                    }

                    if (order.MaKM.HasValue)
                    {
                        var voucher = _context.KhuyenMais.FirstOrDefault(km => km.MaKM == order.MaKM.Value);
                        if (voucher != null && voucher.SoLuongConLai > 0)
                        {
                            voucher.SoLuongConLai -= 1;
                        }
                    }
                }

                order.TrangThaiDonHang = newStatus;

                if (newStatus == "Hoàn thành")
                {
                    order.TrangThaiThanhToan = "Đã thanh toán";
                    var now = DateTime.Now;
                    foreach (var detail in order.ChiTietDonHangs)
                    {
                        var product = _context.SanPhams.FirstOrDefault(p => p.MaSP == detail.MaSP);
                        if (product != null)
                        {
                            product.NgayXuatGanNhat = now;
                        }
                    }
                }

                _context.SaveChanges();
                transaction.Commit();

                _logger.LogInformation("Order #{OrderId} status changed from {OldStatus} to {NewStatus}", id, previousStatus, newStatus);
                TempData["Success"] = $"Đã cập nhật đơn hàng #{id} sang trạng thái: {newStatus}";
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
