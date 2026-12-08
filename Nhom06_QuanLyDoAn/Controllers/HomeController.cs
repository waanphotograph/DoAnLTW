using Nhom06_QuanLyDoAn.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Nhom06_QuanLyDoAn.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(int? categoryId, string? search)
        {
            ViewBag.Categories = _context.DanhMucs.ToList();
            ViewBag.CurrentCategory = categoryId;

            search = search?.Trim();
            ViewBag.Search = search;

            var products = _context.SanPhams
                .Include(p => p.DanhMuc)
                .AsQueryable();

            if (categoryId.HasValue)
            {
                products = products.Where(p => p.MaDM == categoryId.Value);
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

        public IActionResult Products(string? category, string? q, string? sort)
        {
            ViewBag.Categories = _context.DanhMucs.ToList();

            var products = _context.SanPhams.Include(p => p.DanhMuc).AsQueryable();

            if (!string.IsNullOrEmpty(category))
            {
                products = products.Where(p => p.DanhMuc != null &&
                    EF.Functions.ILike(p.DanhMuc.TenDanhMuc, $"%{category}%"));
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

            return View(products.ToList());
        }
    }
}
