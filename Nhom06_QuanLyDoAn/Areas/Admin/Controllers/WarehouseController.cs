using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nhom06_QuanLyDoAn.Data;
using Nhom06_QuanLyDoAn.Models;

namespace Nhom06_QuanLyDoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,NhanVien")]
    public class WarehouseController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<WarehouseController> _logger;

        public WarehouseController(ApplicationDbContext context, ILogger<WarehouseController> logger)
        {
            _context = context;
            _logger = logger;
        }

        private int GetCurrentUserId()
        {
            var sessionId = HttpContext.Session.GetInt32("AccountId");
            if (sessionId.HasValue) return sessionId.Value;

            if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var claimId))
            {
                return claimId;
            }

            return _context.TaiKhoans.OrderBy(t => t.MaTK).Select(t => t.MaTK).FirstOrDefault();
        }

        public IActionResult Index()
        {
            ViewData["ActiveMenu"] = "Warehouse";
            ViewBag.NhaCungCaps = _context.NhaCungCaps.OrderBy(n => n.TenNCC).ToList();
            ViewBag.SanPhams = _context.SanPhams.OrderBy(s => s.TenSanPham).ToList();
            ViewBag.PhieuNhaps = _context.PhieuNhapKhos
                .Include(p => p.NhaCungCap)
                .Include(p => p.NguoiNhap)
                .Include(p => p.ChiTietPhieuNhaps)
                    .ThenInclude(c => c.SanPham)
                .OrderByDescending(p => p.NgayNhap)
                .ToList();

            ViewBag.PhieuXuats = _context.PhieuXuatKhos
                .Include(p => p.NguoiXuat)
                .Include(p => p.ChiTietPhieuXuats)
                    .ThenInclude(c => c.SanPham)
                .OrderByDescending(p => p.NgayXuat)
                .ToList();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ImportStock(
            int maNcc,
            string? ghiChu,
            List<int> maSp,
            List<int> soLuong,
            List<decimal> donGia,
            List<DateOnly> ngaySanXuat,
            List<DateOnly> hanSuDung)
        {
            if (maSp == null || !maSp.Any())
            {
                TempData["Error"] = "Vui lòng chọn ít nhất một sản phẩm để nhập kho.";
                return RedirectToAction(nameof(Index));
            }

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var phieuNhap = new PhieuNhapKho
                {
                    MaNCC = maNcc,
                    MaNguoiNhap = GetCurrentUserId(),
                    NgayNhap = DateTime.Now,
                    GhiChu = ghiChu
                };

                _context.PhieuNhapKhos.Add(phieuNhap);
                _context.SaveChanges();

                decimal tongTien = 0;
                for (int i = 0; i < maSp.Count; i++)
                {
                    int qty = i < soLuong.Count ? soLuong[i] : 0;
                    decimal price = i < donGia.Count ? donGia[i] : 0;
                    if (qty <= 0) continue;

                    var product = _context.SanPhams.Find(maSp[i]);
                    if (product == null)
                    {
                        transaction.Rollback();
                        TempData["Error"] = "Sản phẩm nhập kho không tồn tại.";
                        return RedirectToAction(nameof(Index));
                    }

                    DateOnly nsx = i < ngaySanXuat.Count ? ngaySanXuat[i] : DateOnly.FromDateTime(DateTime.Today);
                    DateOnly hsd = i < hanSuDung.Count ? hanSuDung[i] : DateOnly.FromDateTime(DateTime.Today.AddMonths(1));

                    var detail = new ChiTietPhieuNhap
                    {
                        MaPhieuNhap = phieuNhap.MaPhieuNhap,
                        MaSP = product.MaSP,
                        SoLuongNhap = qty,
                        DonGiaNhap = price,
                        NgaySanXuat = nsx,
                        HanSuDung = hsd
                    };

                    _context.ChiTietPhieuNhaps.Add(detail);

                    product.SoLuongTon += qty;
                    if (product.SoLuongTon > 0 && product.TrangThai == "Hết hàng")
                    {
                        product.TrangThai = "Đang bán";
                    }
                    product.GiaNhap = price;
                    product.NgaySanXuat = nsx;
                    product.HanSuDung = hsd;
                    product.NgayNhapGanNhat = DateTime.Now;

                    tongTien += qty * price;
                }

                phieuNhap.TongTienNhap = tongTien;
                _context.SaveChanges();
                transaction.Commit();

                _logger.LogInformation("Import receipt #{ReceiptId} created, total {Total}", phieuNhap.MaPhieuNhap, tongTien);
                TempData["Success"] = $"Đã tạo phiếu nhập kho #{phieuNhap.MaPhieuNhap}.";
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.LogError(ex, "ImportStock failed");
                TempData["Error"] = "Tạo phiếu nhập kho thất bại.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ExportStock(
            string loaiXuat,
            string? tenDaiLy,
            string? sdtLienHe,
            string? ghiChu,
            List<int> maSp,
            List<int> soLuong,
            List<decimal> donGia)
        {
            if (maSp == null || !maSp.Any())
            {
                TempData["Error"] = "Vui lòng chọn ít nhất một sản phẩm để xuất kho.";
                return RedirectToAction(nameof(Index));
            }

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var phieuXuat = new PhieuXuatKho
                {
                    LoaiXuat = string.IsNullOrWhiteSpace(loaiXuat) ? "Xuất đại lý" : loaiXuat,
                    TenDaiLy = tenDaiLy,
                    SdtLienHe = sdtLienHe,
                    MaNguoiXuat = GetCurrentUserId(),
                    NgayXuat = DateTime.Now,
                    GhiChu = ghiChu
                };

                _context.PhieuXuatKhos.Add(phieuXuat);
                _context.SaveChanges();

                decimal tongTien = 0;
                for (int i = 0; i < maSp.Count; i++)
                {
                    int qty = i < soLuong.Count ? soLuong[i] : 0;
                    decimal price = i < donGia.Count ? donGia[i] : 0;
                    if (qty <= 0) continue;

                    var product = _context.SanPhams.Find(maSp[i]);
                    if (product == null || product.SoLuongTon < qty)
                    {
                        transaction.Rollback();
                        TempData["Error"] = $"Sản phẩm '{product?.TenSanPham ?? maSp[i].ToString()}' không đủ tồn kho để xuất.";
                        return RedirectToAction(nameof(Index));
                    }

                    var detail = new ChiTietPhieuXuat
                    {
                        MaPhieuXuat = phieuXuat.MaPhieuXuat,
                        MaSP = product.MaSP,
                        SoLuongXuat = qty,
                        DonGiaXuat = price
                    };

                    _context.ChiTietPhieuXuats.Add(detail);

                    product.SoLuongTon -= qty;
                    if (product.SoLuongTon == 0)
                    {
                        product.TrangThai = "Hết hàng";
                    }
                    product.NgayXuatGanNhat = DateTime.Now;

                    tongTien += qty * price;
                }

                phieuXuat.TongTienXuat = tongTien;
                _context.SaveChanges();
                transaction.Commit();

                _logger.LogInformation("Export receipt #{ReceiptId} ({Type}) created, total {Total}", phieuXuat.MaPhieuXuat, phieuXuat.LoaiXuat, tongTien);
                TempData["Success"] = $"Đã tạo phiếu xuất kho #{phieuXuat.MaPhieuXuat}.";
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.LogError(ex, "ExportStock failed");
                TempData["Error"] = "Tạo phiếu xuất kho thất bại.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
