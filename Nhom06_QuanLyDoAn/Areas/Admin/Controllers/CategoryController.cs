using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Nhom06_QuanLyDoAn.Data;
using Nhom06_QuanLyDoAn.Models;

namespace Nhom06_QuanLyDoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,NhanVien")]
    public class CategoryController : AdminBaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;

        public CategoryController(ApplicationDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        private List<DanhMuc> GetParentCategoryCandidates(int? excludeId = null)
        {
            var query = _context.DanhMucs.AsNoTracking().AsQueryable();

            if (excludeId.HasValue)
            {
                var childIds = _context.DanhMucs
                    .AsNoTracking()
                    .Where(d => d.MaDanhMucCha == excludeId.Value)
                    .Select(d => d.MaDM)
                    .ToList();

                query = query.Where(d => d.MaDM != excludeId.Value && !childIds.Contains(d.MaDM));
            }

            return query
                .OrderBy(d => d.ThuTuHienThi)
                .ThenBy(d => d.TenDanhMuc)
                .ToList();
        }

        private (int? ParentId, string? ErrorMessage) ResolveParentCategory(string? parentName, int? currentId = null)
        {
            if (string.IsNullOrWhiteSpace(parentName))
            {
                return (null, null);
            }

            var trimmed = parentName.Trim().ToLower();
            var matched = _context.DanhMucs
                .AsNoTracking()
                .FirstOrDefault(d => d.TenDanhMuc != null && d.TenDanhMuc.ToLower() == trimmed);

            if (matched == null)
            {
                return (null, "Danh mục cha không tồn tại trong hệ thống. Hãy chọn từ danh sách hoặc để trống nếu là danh mục gốc.");
            }

            if (currentId.HasValue)
            {
                if (matched.MaDM == currentId.Value)
                {
                    return (null, "Không thể chọn chính danh mục này làm danh mục cha.");
                }

                bool isDirectChild = _context.DanhMucs
                    .AsNoTracking()
                    .Any(d => d.MaDM == matched.MaDM && d.MaDanhMucCha == currentId.Value);

                if (isDirectChild)
                {
                    return (null, "Không thể chọn danh mục con trực tiếp làm danh mục cha.");
                }
            }

            return (matched.MaDM, null);
        }

        public IActionResult Index(
            string? search,
            string? parentCategory,
            string? status,
            int? deleteId)
        {
            var query = _context.DanhMucs
                .AsNoTracking()
                .Include(d => d.DanhMucCha)
                .Include(d => d.DanhMucCons)
                .Include(d => d.SanPhams)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim().ToLower();
                query = query.Where(d =>
                    (d.TenDanhMuc != null && d.TenDanhMuc.ToLower().Contains(keyword)) ||
                    (d.MoTa != null && d.MoTa.ToLower().Contains(keyword)) ||
                    (d.DanhMucCha != null && d.DanhMucCha.TenDanhMuc != null && d.DanhMucCha.TenDanhMuc.ToLower().Contains(keyword)) ||
                    d.MaDM.ToString().Contains(keyword));
            }

            if (!string.IsNullOrWhiteSpace(parentCategory))
            {
                var pName = parentCategory.Trim().ToLower();
                query = query.Where(d => d.DanhMucCha != null && d.DanhMucCha.TenDanhMuc != null && d.DanhMucCha.TenDanhMuc.ToLower().Contains(pName));
            }

            var cleanStatus = status?.Trim().ToLower() ?? "";
            if (cleanStatus == "active")
            {
                query = query.Where(d => d.TrangThai);
            }
            else if (cleanStatus == "inactive")
            {
                query = query.Where(d => !d.TrangThai);
            }

            ViewBag.ParentCategories = GetParentCategoryCandidates();
            ViewBag.Search = search?.Trim() ?? "";
            ViewBag.ParentCategory = parentCategory?.Trim() ?? "";
            ViewBag.Status = cleanStatus;

            if (deleteId.HasValue)
            {
                ViewBag.CategoryToDelete = _context.DanhMucs
                    .AsNoTracking()
                    .Include(d => d.DanhMucCha)
                    .Include(d => d.DanhMucCons)
                    .Include(d => d.SanPhams)
                    .FirstOrDefault(d => d.MaDM == deleteId.Value);
            }

            return View(query
                .OrderBy(d => d.ThuTuHienThi)
                .ThenBy(d => d.MaDM)
                .ToList());
        }

        public IActionResult Create()
        {
            ViewBag.ParentCategories = GetParentCategoryCandidates();
            var model = new DanhMuc
            {
                ThuTuHienThi = 0,
                TrangThai = true
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DanhMuc category, string? parentCategoryName)
        {
            ModelState.Remove("DanhMucCha");
            ModelState.Remove("DanhMucCons");
            ModelState.Remove("SanPhams");

            var (resolvedParentId, parentError) = ResolveParentCategory(parentCategoryName);
            if (parentError != null)
            {
                ModelState.AddModelError(nameof(category.MaDanhMucCha), parentError);
            }
            else
            {
                category.MaDanhMucCha = resolvedParentId;
            }

            if (ModelState.IsValid)
            {
                category.TenDanhMuc = category.TenDanhMuc.Trim();
                category.MoTa = string.IsNullOrWhiteSpace(category.MoTa) ? null : category.MoTa.Trim();

                _context.DanhMucs.Add(category);
                _context.SaveChanges();
                _cache.Remove("ACTIVE_CATEGORIES");
                TempData["Success"] = "Thêm danh mục thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.ParentCategories = GetParentCategoryCandidates();
            ViewBag.SelectedParentName = parentCategoryName ?? "";
            return View(category);
        }

        public IActionResult Edit(int id)
        {
            var category = _context.DanhMucs
                .AsNoTracking()
                .Include(d => d.DanhMucCha)
                .FirstOrDefault(d => d.MaDM == id);
            if (category == null) return NotFound();

            ViewBag.ParentCategories = GetParentCategoryCandidates(id);
            ViewBag.SelectedParentName = category.DanhMucCha?.TenDanhMuc ?? "";
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, DanhMuc category, string? parentCategoryName)
        {
            if (id != category.MaDM) return NotFound();

            ModelState.Remove("DanhMucCha");
            ModelState.Remove("DanhMucCons");
            ModelState.Remove("SanPhams");

            var (resolvedParentId, parentError) = ResolveParentCategory(parentCategoryName, id);
            if (parentError != null)
            {
                ModelState.AddModelError(nameof(category.MaDanhMucCha), parentError);
            }

            if (ModelState.IsValid)
            {
                var existing = _context.DanhMucs.FirstOrDefault(d => d.MaDM == id);
                if (existing == null) return NotFound();

                existing.TenDanhMuc = category.TenDanhMuc.Trim();
                existing.MoTa = string.IsNullOrWhiteSpace(category.MoTa) ? null : category.MoTa.Trim();
                existing.MaDanhMucCha = resolvedParentId;
                existing.ThuTuHienThi = category.ThuTuHienThi;
                existing.TrangThai = category.TrangThai;

                _context.SaveChanges();
                _cache.Remove("ACTIVE_CATEGORIES");
                TempData["Success"] = "Cập nhật danh mục thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.ParentCategories = GetParentCategoryCandidates(id);
            ViewBag.SelectedParentName = parentCategoryName ?? "";
            return View(category);
        }

        public IActionResult Delete(int id)
        {
            var exists = _context.DanhMucs.AsNoTracking().Any(d => d.MaDM == id);
            if (!exists) return NotFound();

            return RedirectToAction(nameof(Index), new { deleteId = id });
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var category = _context.DanhMucs.FirstOrDefault(d => d.MaDM == id);
            if (category != null)
            {
                bool hasChildren = _context.DanhMucs.Any(d => d.MaDanhMucCha == id);
                bool hasProducts = _context.SanPhams.Any(sp => sp.MaDM == id);

                if (hasChildren || hasProducts)
                {
                    TempData["Error"] = "Không thể xóa danh mục vì vẫn còn danh mục con hoặc sản phẩm trực thuộc!";
                    return RedirectToAction(nameof(Index));
                }

                _context.DanhMucs.Remove(category);
                _context.SaveChanges();
                _cache.Remove("ACTIVE_CATEGORIES");
                TempData["Success"] = "Xóa danh mục thành công!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}