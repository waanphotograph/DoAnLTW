using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nhom06_QuanLyDoAn.Data;
using Nhom06_QuanLyDoAn.Models;

namespace Nhom06_QuanLyDoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,NhanVien")]
    public class ProductController : AdminBaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        private List<DanhMuc> GetDanhMucList()
        {
            return _context.DanhMucs
                .AsNoTracking()
                .OrderBy(d => d.TenDanhMuc)
                .ToList();
        }

        private int? ResolveCategoryId(string? categoryName, int? fallbackMaDM = null)
        {
            if (!string.IsNullOrWhiteSpace(categoryName))
            {
                var trimmed = categoryName.Trim();
                var matched = _context.DanhMucs
                    .AsNoTracking()
                    .FirstOrDefault(d => d.TenDanhMuc != null && d.TenDanhMuc.ToLower() == trimmed.ToLower());

                if (matched != null)
                {
                    return matched.MaDM;
                }
            }

            return fallbackMaDM;
        }

        public IActionResult Index(
            string? search,
            string? category,
            decimal? minPrice,
            decimal? maxPrice,
            int? minStock,
            int? maxStock,
            string? expiryFilter,
            string? status,
            int? deleteId)
        {
            var query = _context.SanPhams
                .AsNoTracking()
                .Include(p => p.DanhMuc)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim().ToLower();
                query = query.Where(p =>
                    (p.TenSanPham != null && p.TenSanPham.ToLower().Contains(keyword)) ||
                    (p.MoTa != null && p.MoTa.ToLower().Contains(keyword)) ||
                    (p.DanhMuc != null && p.DanhMuc.TenDanhMuc != null && p.DanhMuc.TenDanhMuc.ToLower().Contains(keyword)));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                var catName = category.Trim().ToLower();
                query = query.Where(p => p.DanhMuc != null && p.DanhMuc.TenDanhMuc != null && p.DanhMuc.TenDanhMuc.ToLower().Contains(catName));
            }

            if (minPrice.HasValue)
            {
                query = query.Where(p => p.GiaBan >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.GiaBan <= maxPrice.Value);
            }

            if (minStock.HasValue)
            {
                query = query.Where(p => p.SoLuongTon >= minStock.Value);
            }

            if (maxStock.HasValue)
            {
                query = query.Where(p => p.SoLuongTon <= maxStock.Value);
            }

            var cleanExpiry = expiryFilter?.Trim().ToLower() ?? "";
            var today = DateOnly.FromDateTime(DateTime.Today);
            var nearExpiryDate = today.AddDays(7);

            switch (cleanExpiry)
            {
                case "expired":
                    query = query.Where(p => p.HanSuDung.HasValue && p.HanSuDung.Value < today);
                    break;
                case "expiring_soon":
                    query = query.Where(p => p.HanSuDung.HasValue && p.HanSuDung.Value >= today && p.HanSuDung.Value <= nearExpiryDate);
                    break;
                case "valid":
                    query = query.Where(p => p.HanSuDung.HasValue && p.HanSuDung.Value > nearExpiryDate);
                    break;
                case "no_expiry":
                    query = query.Where(p => !p.HanSuDung.HasValue);
                    break;
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                var st = status.Trim();
                query = query.Where(p => p.TrangThai == st);
            }

            ViewBag.DanhMucList = GetDanhMucList();
            ViewBag.Search = search?.Trim() ?? "";
            ViewBag.Category = category?.Trim() ?? "";
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.MinStock = minStock;
            ViewBag.MaxStock = maxStock;
            ViewBag.ExpiryFilter = cleanExpiry;
            ViewBag.Status = status?.Trim() ?? "";

            if (deleteId.HasValue)
            {
                ViewBag.ProductToDelete = _context.SanPhams
                    .AsNoTracking()
                    .Include(p => p.DanhMuc)
                    .FirstOrDefault(p => p.MaSP == deleteId.Value);
            }

            return View(query.OrderByDescending(p => p.MaSP).ToList());
        }

        public IActionResult Create()
        {
            ViewBag.MaDM = new SelectList(_context.DanhMucs, "MaDM", "TenDanhMuc");
            return View(new SanPham());
            ViewBag.DanhMucList = GetDanhMucList();
            var model = new SanPham
            {
                DonViTinh = "Gói",
                SoLuongTon = 10,
                TrangThai = "Đang bán"
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(SanPham product, string? categoryName, IFormFile? imageFile)
        {
            var resolvedMaDM = ResolveCategoryId(categoryName, product.MaDM > 0 ? product.MaDM : null);
            if (resolvedMaDM.HasValue)
            {
                product.MaDM = resolvedMaDM.Value;
            }
            else
            {
                ModelState.AddModelError(nameof(product.MaDM), "Vui lòng chọn hoặc nhập đúng tên danh mục có trong hệ thống.");
            }

            ModelState.Remove("DanhMuc");
            ModelState.Remove("AnhSanPham");
            ModelState.Remove("NgayTao");

            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    var ext = Path.GetExtension(imageFile.FileName);
                    var fileName = $"{Guid.NewGuid()}{ext}";
                    var uploadPath = Path.Combine(_env.WebRootPath, "images", "products");
                    if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

                    var filePath = Path.Combine(uploadPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        imageFile.CopyTo(stream);
                    }
                    product.AnhSanPham = fileName;
                }
                else
                {
                    product.AnhSanPham = "no-image.jpg";
                }

                if (string.IsNullOrWhiteSpace(product.TrangThai))
                {
                    product.TrangThai = "Đang bán";
                }

                product.NgayTao = DateTime.Now;
                _context.SanPhams.Add(product);
                _context.SaveChanges();
                TempData["Success"] = "Thêm sản phẩm thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.DanhMucList = GetDanhMucList();
            ViewBag.SelectedCategoryName = categoryName ?? "";
            return View(product);
        }

        public IActionResult Edit(int id)
        {
            var product = _context.SanPhams
                .AsNoTracking()
                .Include(p => p.DanhMuc)
                .FirstOrDefault(p => p.MaSP == id);
            if (product == null) return NotFound();

            ViewBag.DanhMucList = GetDanhMucList();
            ViewBag.SelectedCategoryName = product.DanhMuc?.TenDanhMuc ?? "";
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, SanPham product, string? categoryName, IFormFile? imageFile)
        {
            if (id != product.MaSP) return NotFound();

            var resolvedMaDM = ResolveCategoryId(categoryName, product.MaDM > 0 ? product.MaDM : null);
            if (resolvedMaDM.HasValue)
            {
                product.MaDM = resolvedMaDM.Value;
            }
            else
            {
                ModelState.AddModelError(nameof(product.MaDM), "Vui lòng chọn hoặc nhập đúng tên danh mục có trong hệ thống.");
            }

            ModelState.Remove("DanhMuc");
            ModelState.Remove("AnhSanPham");
            ModelState.Remove("NgayTao");

            if (ModelState.IsValid)
            {
                var existing = _context.SanPhams.FirstOrDefault(p => p.MaSP == id);
                if (existing == null) return NotFound();

                if (imageFile != null && imageFile.Length > 0)
                {
                    var ext = Path.GetExtension(imageFile.FileName);
                    var fileName = $"{Guid.NewGuid()}{ext}";
                    var uploadPath = Path.Combine(_env.WebRootPath, "images", "products");
                    if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

                    var filePath = Path.Combine(uploadPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        imageFile.CopyTo(stream);
                    }
                    existing.AnhSanPham = fileName;
                }
                else if (string.IsNullOrWhiteSpace(existing.AnhSanPham))
                {
                    existing.AnhSanPham = !string.IsNullOrWhiteSpace(product.AnhSanPham) ? product.AnhSanPham : "no-image.jpg";
                }

                existing.TenSanPham = product.TenSanPham;
                existing.MaDM = product.MaDM;
                existing.DonViTinh = product.DonViTinh;
                existing.GiaNhap = product.GiaNhap;
                existing.GiaBan = product.GiaBan;
                existing.SoLuongTon = product.SoLuongTon;
                existing.NgaySanXuat = product.NgaySanXuat;
                existing.HanSuDung = product.HanSuDung;
                existing.TrangThai = string.IsNullOrWhiteSpace(product.TrangThai) ? existing.TrangThai : product.TrangThai;
                existing.MoTa = product.MoTa;

                _context.SaveChanges();
                TempData["Success"] = "Cập nhật sản phẩm thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.DanhMucList = GetDanhMucList();
            ViewBag.SelectedCategoryName = categoryName ?? "";
            return View(product);
        }

        public IActionResult Delete(int id)
        {
            var exists = _context.SanPhams.AsNoTracking().Any(p => p.MaSP == id);
            if (!exists) return NotFound();

            return RedirectToAction(nameof(Index), new { deleteId = id });
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = _context.SanPhams.FirstOrDefault(p => p.MaSP == id);
            if (product != null)
            {
                bool hasOrderDetails = _context.ChiTietDonHangs.Any(ct => ct.MaSP == id);
                bool hasImportDetails = _context.ChiTietPhieuNhaps.Any(ct => ct.MaSP == id);
                bool hasExportDetails = _context.ChiTietPhieuXuats.Any(ct => ct.MaSP == id);

                if (hasOrderDetails || hasImportDetails || hasExportDetails)
                {
                    TempData["Error"] = "Không thể xóa sản phẩm vì đã phát sinh trong đơn hàng hoặc phiếu nhập/xuất kho!";
                    return RedirectToAction(nameof(Index));
                }

                _context.SanPhams.Remove(product);
                _context.SaveChanges();
                TempData["Success"] = "Xóa sản phẩm thành công!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}