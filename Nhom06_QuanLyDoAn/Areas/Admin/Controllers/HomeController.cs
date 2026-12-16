using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using Nhom06_QuanLyDoAn.Models;

namespace Nhom06_QuanLyDoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,NhanVien")]
    public class HomeController : AdminBaseController
    {
        private readonly string _connectionString;

        public HomeController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        }

        public IActionResult Index()
        {
            decimal tongDoanhThu = 0;
            decimal doanhThuHomNay = 0;
            decimal doanhThuThang = 0;
            int tongDonHang = 0;
            int donChoDuyet = 0;
            int donDangGiao = 0;
            int donHoanThanh = 0;
            int donDaHuy = 0;
            int tongSanPham = 0;
            int tongKhachHang = 0;

            var recentOrders = new List<DonHang>();
            var expiringProducts = new List<SanPham>();
            var revenueByDate = new Dictionary<DateTime, decimal>();

            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();

            const string sqlStats = @"
                SELECT
                    COALESCE(SUM(CASE WHEN ""TrangThaiDonHang"" = 'Hoàn thành' THEN ""TongThanhToan"" ELSE 0 END), 0),
                    COALESCE(SUM(CASE WHEN ""TrangThaiDonHang"" = 'Hoàn thành' AND ""NgayDat""::date = CURRENT_DATE THEN ""TongThanhToan"" ELSE 0 END), 0),
                    COALESCE(SUM(CASE WHEN ""TrangThaiDonHang"" = 'Hoàn thành' AND DATE_TRUNC('month', ""NgayDat"") = DATE_TRUNC('month', CURRENT_DATE) THEN ""TongThanhToan"" ELSE 0 END), 0),
                    COUNT(*),
                    COUNT(*) FILTER (WHERE ""TrangThaiDonHang"" = 'Chờ duyệt'),
                    COUNT(*) FILTER (WHERE ""TrangThaiDonHang"" = 'Đang giao'),
                    COUNT(*) FILTER (WHERE ""TrangThaiDonHang"" = 'Hoàn thành'),
                    COUNT(*) FILTER (WHERE ""TrangThaiDonHang"" = 'Đã hủy')
                FROM ""DonHang""";

            using (var cmd = new NpgsqlCommand(sqlStats, conn))
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    tongDoanhThu = reader.GetDecimal(0);
                    doanhThuHomNay = reader.GetDecimal(1);
                    doanhThuThang = reader.GetDecimal(2);
                    tongDonHang = reader.GetInt32(3);
                    donChoDuyet = reader.GetInt32(4);
                    donDangGiao = reader.GetInt32(5);
                    donHoanThanh = reader.GetInt32(6);
                    donDaHuy = reader.GetInt32(7);
                }
            }

            using (var cmdSp = new NpgsqlCommand(@"SELECT COUNT(*) FROM ""SanPham""", conn))
            {
                tongSanPham = Convert.ToInt32(cmdSp.ExecuteScalar());
            }

            using (var cmdKh = new NpgsqlCommand(@"SELECT COUNT(*) FROM ""TaiKhoan"" WHERE ""VaiTro"" = 'User'", conn))
            {
                tongKhachHang = Convert.ToInt32(cmdKh.ExecuteScalar());
            }

            const string sqlChart = @"
                SELECT ""NgayDat""::date AS ngay, COALESCE(SUM(""TongThanhToan""), 0)
                FROM ""DonHang""
                WHERE ""TrangThaiDonHang"" = 'Hoàn thành'
                  AND ""NgayDat""::date >= CURRENT_DATE - INTERVAL '6 days'
                GROUP BY ""NgayDat""::date";

            using (var cmdChart = new NpgsqlCommand(sqlChart, conn))
            using (var readerChart = cmdChart.ExecuteReader())
            {
                while (readerChart.Read())
                {
                    revenueByDate[readerChart.GetDateTime(0).Date] = readerChart.GetDecimal(1);
                }
            }

            const string sqlExpiring = @"
                SELECT ""MaSP"", ""TenSanPham"", ""SoLuongTon"", ""HanSuDung""
                FROM ""SanPham""
                WHERE ""SoLuongTon"" > 0
                  AND ""HanSuDung"" IS NOT NULL
                  AND ""HanSuDung"" <= CURRENT_DATE + INTERVAL '7 days'
                ORDER BY ""HanSuDung"" ASC
                LIMIT 6";

            using (var cmdExp = new NpgsqlCommand(sqlExpiring, conn))
            using (var readerExp = cmdExp.ExecuteReader())
            {
                while (readerExp.Read())
                {
                    expiringProducts.Add(new SanPham
                    {
                        MaSP = readerExp.GetInt32(0),
                        TenSanPham = readerExp.GetString(1),
                        SoLuongTon = readerExp.GetInt32(2),
                        HanSuDung = DateOnly.FromDateTime(readerExp.GetDateTime(3))
                    });
                }
            }

            const string sqlRecent = @"
                SELECT ""MaDH"", ""TenNguoiNhan"", ""NgayDat"", ""TongThanhToan"", ""TrangThaiDonHang""
                FROM ""DonHang""
                ORDER BY ""NgayDat"" DESC
                LIMIT 5";

            using (var cmdRec = new NpgsqlCommand(sqlRecent, conn))
            using (var readerRec = cmdRec.ExecuteReader())
            {
                while (readerRec.Read())
                {
                    recentOrders.Add(new DonHang
                    {
                        MaDH = readerRec.GetInt32(0),
                        TenNguoiNhan = readerRec.GetString(1),
                        NgayDat = readerRec.GetDateTime(2),
                        TongThanhToan = readerRec.GetDecimal(3),
                        TrangThaiDonHang = readerRec.GetString(4)
                    });
                }
            }

            var labels = new List<string>();
            var values = new List<decimal>();
            var startDate = DateTime.Today.AddDays(-6);
            for (int i = 0; i < 7; i++)
            {
                var d = startDate.AddDays(i).Date;
                labels.Add(d.ToString("dd/MM"));
                values.Add(revenueByDate.TryGetValue(d, out var val) ? val : 0);
            }

            ViewBag.TongDoanhThu = tongDoanhThu;
            ViewBag.DoanhThuHomNay = doanhThuHomNay;
            ViewBag.DoanhThuThang = doanhThuThang;
            ViewBag.TongDonHang = tongDonHang;
            ViewBag.DonChoDuyet = donChoDuyet;
            ViewBag.DonDangGiao = donDangGiao;
            ViewBag.DonHoanThanh = donHoanThanh;
            ViewBag.DonDaHuy = donDaHuy;
            ViewBag.TongSanPham = tongSanPham;
            ViewBag.TongKhachHang = tongKhachHang;
            ViewBag.ExpiringProducts = expiringProducts;
            ViewBag.DonHangMoi = recentOrders;
            ViewBag.NhanNgay = JsonSerializer.Serialize(labels);
            ViewBag.DuLieuDoanhThu = JsonSerializer.Serialize(values);

            return View();
        }
    }
}
