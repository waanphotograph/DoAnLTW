using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Nhom06_QuanLyDoAn.Data;
using Nhom06_QuanLyDoAn.Models;

namespace Nhom06_QuanLyDoAn.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;
        private readonly string _connectionString;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger, IConfiguration configuration)
        {
            _context = context;
            _logger = logger;
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        }

        public IActionResult Index(int? categoryId, string? search)
        {
            ViewBag.Categories = _context.DanhMucs.AsNoTracking().ToList();
            ViewBag.CurrentCategory = categoryId;

            search = search?.Trim();
            ViewBag.Search = search;

            var products = _context.SanPhams
                .Include(p => p.DanhMuc)
                .AsNoTracking()
                .Include(p => p.DanhMuc)
                .ThenInclude(d => d!.DanhMucCha)
                .AsQueryable();

            if (categoryId.HasValue)
            {
                products = products.Where(p =>
                    p.MaDM == categoryId.Value ||
                    (p.DanhMuc != null && p.DanhMuc.MaDanhMucCha == categoryId.Value));
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                products = products.Where(p =>
                    EF.Functions.ILike(p.TenSanPham, $"%{search}%") ||
                    (p.DanhMuc != null &&
                     EF.Functions.ILike(p.DanhMuc.TenDanhMuc, $"%{search}%"))
                );
            }

            return View(products.OrderByDescending(p => p.MaSP).ToList());
        }

        public IActionResult Products(int? categoryId, string? category, string? q, string? sort, int page = 1)
        {
            ViewBag.Categories = _context.DanhMucs
                .AsNoTracking()
                .Where(d => d.TrangThai)
                .OrderBy(d => d.ThuTuHienThi)
                .ThenBy(d => d.TenDanhMuc)
                .ToList();

            var products = _context.SanPhams
                .AsNoTracking()
                .Include(p => p.DanhMuc)
                .ThenInclude(d => d!.DanhMucCha)
                .AsQueryable();

            if (categoryId.HasValue)
            {
                products = products.Where(p =>
                    p.MaDM == categoryId.Value ||
                    (p.DanhMuc != null && p.DanhMuc.MaDanhMucCha == categoryId.Value));
                ViewBag.SelectedCategoryId = categoryId.Value;
                ViewBag.SelectedCategoryName = _context.DanhMucs
                    .AsNoTracking()
                    .Where(d => d.MaDM == categoryId.Value)
                    .Select(d => d.TenDanhMuc)
                    .FirstOrDefault();
            }
            else if (!string.IsNullOrWhiteSpace(category))
            {
                var cat = category.Trim();
                var matchedCategory = _context.DanhMucs
                    .AsNoTracking()
                    .Where(d => d.TrangThai && EF.Functions.ILike(d.TenDanhMuc, $"%{cat}%"))
                    .OrderBy(d => d.MaDanhMucCha == null ? 1 : 0)
                    .FirstOrDefault();

                if (matchedCategory != null)
                {
                    ViewBag.SelectedCategoryId = matchedCategory.MaDM;
                    ViewBag.SelectedCategoryName = matchedCategory.TenDanhMuc;
                }

                products = products.Where(p => p.DanhMuc != null && (
                    EF.Functions.ILike(p.DanhMuc.TenDanhMuc, $"%{cat}%") ||
                    (p.DanhMuc.DanhMucCha != null && EF.Functions.ILike(p.DanhMuc.DanhMucCha.TenDanhMuc, $"%{cat}%"))
                ));
            }

            if (!string.IsNullOrEmpty(q))
            {
                products = products.Where(p => EF.Functions.ILike(p.TenSanPham, $"%{q}%"));
            }

            products = sort switch
            {
                "low" => products.OrderBy(p => p.GiaBan),
                "high" => products.OrderByDescending(p => p.GiaBan),
                _ => products.OrderByDescending(p => p.MaSP)
            };

            const int pageSize = 12;
            if (page < 1) page = 1;
            int totalItems = products.Count();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            if (totalPages > 0 && page > totalPages) page = totalPages;

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalItems = totalItems;

            return View(products.Skip((page - 1) * pageSize).Take(pageSize).ToList());
        }

        public IActionResult Detail(int id)
        {
            SanPham? product = null;
            var extraImages = new List<string>();
            var relatedProducts = new List<SanPham>();

            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();

            const string sqlProduct = @"
                SELECT s.""MaSP"", s.""TenSanPham"", s.""MaDM"", s.""DonViTinh"", s.""GiaNhap"", s.""GiaBan"",
                       s.""MoTa"", s.""AnhSanPham"", s.""SoLuongTon"", s.""NgaySanXuat"", s.""HanSuDung"", s.""TrangThai"",
                       d.""TenDanhMuc""
                FROM ""SanPham"" s
                LEFT JOIN ""DanhMuc"" d ON s.""MaDM"" = d.""MaDM""
                WHERE s.""MaSP"" = @id";

            using (var cmd = new NpgsqlCommand(sqlProduct, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    product = new SanPham
                    {
                        MaSP = reader.GetInt32(0),
                        TenSanPham = reader.GetString(1),
                        MaDM = reader.GetInt32(2),
                        DonViTinh = reader.GetString(3),
                        GiaNhap = reader.GetDecimal(4),
                        GiaBan = reader.GetDecimal(5),
                        MoTa = reader.IsDBNull(6) ? null : reader.GetString(6),
                        AnhSanPham = reader.IsDBNull(7) ? "no-image.jpg" : reader.GetString(7),
                        SoLuongTon = reader.GetInt32(8),
                        NgaySanXuat = reader.IsDBNull(9) ? null : DateOnly.FromDateTime(reader.GetDateTime(9)),
                        HanSuDung = reader.IsDBNull(10) ? null : DateOnly.FromDateTime(reader.GetDateTime(10)),
                        TrangThai = reader.GetString(11),
                        DanhMuc = reader.IsDBNull(12) ? null : new DanhMuc
                        {
                            MaDM = reader.GetInt32(2),
                            TenDanhMuc = reader.GetString(12)
                        }
                    };
                }
            }

            if (product == null) return NotFound();

            const string sqlImages = @"SELECT ""DuongDanAnh"" FROM ""HinhAnhSanPham"" WHERE ""MaSP"" = @id ORDER BY ""MaHinh""";
            using (var cmdImg = new NpgsqlCommand(sqlImages, conn))
            {
                cmdImg.Parameters.AddWithValue("@id", id);
                using var readerImg = cmdImg.ExecuteReader();
                while (readerImg.Read())
                {
                    extraImages.Add(readerImg.GetString(0));
                }
            }

            const string sqlRelated = @"
                SELECT s.""MaSP"", s.""TenSanPham"", s.""MaDM"", s.""DonViTinh"", s.""GiaBan"", s.""AnhSanPham"", d.""TenDanhMuc""
                FROM ""SanPham"" s
                LEFT JOIN ""DanhMuc"" d ON s.""MaDM"" = d.""MaDM""
                WHERE s.""MaSP"" <> @id
                  AND (s.""MaDM"" = @maDm OR ABS(s.""GiaBan"" - @giaBan) <= @giaBan * 0.35)
                ORDER BY (CASE WHEN s.""MaDM"" = @maDm THEN 0 ELSE 1 END), ABS(s.""GiaBan"" - @giaBan)
                LIMIT 4";

            using (var cmdRel = new NpgsqlCommand(sqlRelated, conn))
            {
                cmdRel.Parameters.AddWithValue("@id", id);
                cmdRel.Parameters.AddWithValue("@maDm", product.MaDM);
                cmdRel.Parameters.AddWithValue("@giaBan", product.GiaBan);
                using var readerRel = cmdRel.ExecuteReader();
                while (readerRel.Read())
                {
                    relatedProducts.Add(new SanPham
                    {
                        MaSP = readerRel.GetInt32(0),
                        TenSanPham = readerRel.GetString(1),
                        MaDM = readerRel.GetInt32(2),
                        DonViTinh = readerRel.GetString(3),
                        GiaBan = readerRel.GetDecimal(4),
                        AnhSanPham = readerRel.IsDBNull(5) ? "no-image.jpg" : readerRel.GetString(5),
                        DanhMuc = readerRel.IsDBNull(6) ? null : new DanhMuc { TenDanhMuc = readerRel.GetString(6) }
                    });
                }
            }

            ViewBag.ExtraImages = extraImages;
            ViewBag.RelatedProducts = relatedProducts;
            return View(product);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
            if (exceptionFeature != null)
            {
                _logger.LogError(exceptionFeature.Error, "Unhandled exception at {Path}", exceptionFeature.Path);
            }

            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
