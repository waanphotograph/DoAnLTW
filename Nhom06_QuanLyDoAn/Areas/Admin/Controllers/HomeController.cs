
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nhom06_QuanLyDoAn.Data;
﻿using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Nhom06_QuanLyDoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,NhanVien")]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var homNay = DateTime.Today;
            var dauThang = new DateTime(homNay.Year, homNay.Month, 1);
            var ngayBatDau = homNay.AddDays(-6);

            // Chỉ tính doanh thu từ đơn hoàn thành
            var donHoanThanh = _context.DonHangs
                .Where(x => x.TrangThaiDonHang == "Hoàn thành");

            // Tổng doanh thu
            ViewBag.TongDoanhThu = donHoanThanh
                .Sum(x => (decimal?)x.TongThanhToan) ?? 0;

            // Doanh thu hôm nay
            ViewBag.DoanhThuHomNay = donHoanThanh
                .Where(x => x.NgayDat >= homNay)
                .Sum(x => (decimal?)x.TongThanhToan) ?? 0;

            // Doanh thu tháng này
            ViewBag.DoanhThuThang = donHoanThanh
                .Where(x => x.NgayDat >= dauThang)
                .Sum(x => (decimal?)x.TongThanhToan) ?? 0;

            // Thống kê đơn hàng
            ViewBag.TongDonHang = _context.DonHangs.Count();

            ViewBag.DonChoDuyet = _context.DonHangs
                .Count(x => x.TrangThaiDonHang == "Chờ duyệt");

            ViewBag.DonDangGiao = _context.DonHangs
                .Count(x => x.TrangThaiDonHang == "Đang giao");

            ViewBag.DonHoanThanh = donHoanThanh.Count();

            ViewBag.DonDaHuy = _context.DonHangs.Count(x => x.TrangThaiDonHang == "Đã hủy");

            // Thống kê sản phẩm và khách hàng
            ViewBag.TongSanPham = _context.SanPhams.Count();

            ViewBag.TongKhachHang = _context.TaiKhoans
                .Count(x => x.VaiTro == "User");

            // Lấy đơn hàng mới nhất
            ViewBag.DonHangMoi = _context.DonHangs
                .Include(x => x.TaiKhoan)
                .OrderByDescending(x => x.NgayDat)
                .Take(5)
                .ToList();

            // Biểu đồ doanh thu 7 ngày gần nhất
            var danhSachDoanhThu = donHoanThanh
                .Where(x => x.NgayDat >= ngayBatDau
                         && x.NgayDat < homNay.AddDays(1))
                .ToList();

            var nhanNgay = new List<string>();
            var duLieuDoanhThu = new List<decimal>();

            for (int i = 0; i < 7; i++)
            {
                var ngay = ngayBatDau.AddDays(i);

                nhanNgay.Add(ngay.ToString("dd/MM"));

                var doanhThu = danhSachDoanhThu
                    .Where(x => x.NgayDat.Date == ngay.Date)
                    .Sum(x => x.TongThanhToan);

                duLieuDoanhThu.Add(doanhThu);
            }

            ViewBag.NhanNgay = System.Text.Json.JsonSerializer.Serialize(nhanNgay);
            ViewBag.DuLieuDoanhThu = System.Text.Json.JsonSerializer.Serialize(duLieuDoanhThu);

            return View();
        }
    }
}
