using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nhom06_QuanLyDoAn.Data;
using Nhom06_QuanLyDoAn.Models;

namespace Nhom06_QuanLyDoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,NhanVien")]
    public class PromotionController : AdminBaseController
    {
        private readonly ApplicationDbContext _context;

        public PromotionController(ApplicationDbContext context)
        {
            _context = context;
        }

        private void ValidatePromotionBusiness(KhuyenMai model, int? ignoreId = null)
        {
            if (!string.IsNullOrWhiteSpace(model.MaCode))
            {
                var codeUpper = model.MaCode.Trim().ToUpper();
                bool duplicateCode = _context.KhuyenMais
                    .AsNoTracking()
                    .Any(km => km.MaCode.ToUpper() == codeUpper && (!ignoreId.HasValue || km.MaKM != ignoreId.Value));

                if (duplicateCode)
                {
                    ModelState.AddModelError(nameof(model.MaCode), "Mã khuyến mãi này đã tồn tại.");
                }
            }

            if (model.PhanTramGiam < 1 || model.PhanTramGiam > 100)
            {
                ModelState.AddModelError(nameof(model.PhanTramGiam), "Phần trăm giảm phải nằm trong khoảng từ 1% đến 100%.");
            }

            if (model.GiamToiDa < 0)
            {
                ModelState.AddModelError(nameof(model.GiamToiDa), "Giảm tối đa không được nhỏ hơn 0.");
            }

            if (model.DonToiThieu < 0)
            {
                ModelState.AddModelError(nameof(model.DonToiThieu), "Đơn tối thiểu không được nhỏ hơn 0.");
            }

            if (model.SoLuongConLai < 0)
            {
                ModelState.AddModelError(nameof(model.SoLuongConLai), "Số lượng còn lại không được nhỏ hơn 0.");
            }

            if (model.NgayKetThuc < model.NgayBatDau)
            {
                ModelState.AddModelError(nameof(model.NgayKetThuc), "Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu.");
            }
        }

        public IActionResult Index(
            string? search,
            decimal? minMaxDiscount,
            decimal? maxMaxDiscount,
            decimal? minMinOrder,
            decimal? maxMinOrder,
            int? minQuantity,
            int? maxQuantity,
            DateOnly? fromDate,
            DateOnly? toDate,
            string? validity,
            string? activeStatus,
            int? deleteId)
        {
            var query = _context.KhuyenMais
                .AsNoTracking()
                .Include(km => km.DonHangs)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim().ToLower();
                query = query.Where(km =>
                    (km.MaCode != null && km.MaCode.ToLower().Contains(keyword)) ||
                    (km.TenChuongTrinh != null && km.TenChuongTrinh.ToLower().Contains(keyword)));
            }

            if (minMaxDiscount.HasValue)
            {
                query = query.Where(km => km.GiamToiDa >= minMaxDiscount.Value);
            }

            if (maxMaxDiscount.HasValue)
            {
                query = query.Where(km => km.GiamToiDa <= maxMaxDiscount.Value);
            }

            if (minMinOrder.HasValue)
            {
                query = query.Where(km => km.DonToiThieu >= minMinOrder.Value);
            }

            if (maxMinOrder.HasValue)
            {
                query = query.Where(km => km.DonToiThieu <= maxMinOrder.Value);
            }

            if (minQuantity.HasValue)
            {
                query = query.Where(km => km.SoLuongConLai >= minQuantity.Value);
            }

            if (maxQuantity.HasValue)
            {
                query = query.Where(km => km.SoLuongConLai <= maxQuantity.Value);
            }

            if (fromDate.HasValue)
            {
                var startDt = fromDate.Value.ToDateTime(TimeOnly.MinValue);
                query = query.Where(km => km.NgayKetThuc >= startDt);
            }

            if (toDate.HasValue)
            {
                var endDt = toDate.Value.ToDateTime(TimeOnly.MaxValue);
                query = query.Where(km => km.NgayBatDau <= endDt);
            }

            var now = DateTime.Now;
            var cleanValidity = validity?.Trim().ToLower() ?? "";
            switch (cleanValidity)
            {
                case "active_now":
                    query = query.Where(km => km.TrangThai && km.SoLuongConLai > 0 && km.NgayBatDau <= now && km.NgayKetThuc >= now);
                    break;
                case "upcoming":
                    query = query.Where(km => km.NgayBatDau > now);
                    break;
                case "expired_or_out":
                    query = query.Where(km => km.NgayKetThuc < now || km.SoLuongConLai <= 0);
                    break;
            }

            var cleanActiveStatus = activeStatus?.Trim().ToLower() ?? "";
            if (cleanActiveStatus == "true")
            {
                query = query.Where(km => km.TrangThai);
            }
            else if (cleanActiveStatus == "false")
            {
                query = query.Where(km => !km.TrangThai);
            }

            ViewBag.Search = search?.Trim() ?? "";
            ViewBag.MinMaxDiscount = minMaxDiscount;
            ViewBag.MaxMaxDiscount = maxMaxDiscount;
            ViewBag.MinMinOrder = minMinOrder;
            ViewBag.MaxMinOrder = maxMinOrder;
            ViewBag.MinQuantity = minQuantity;
            ViewBag.MaxQuantity = maxQuantity;
            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate;
            ViewBag.Validity = cleanValidity;
            ViewBag.ActiveStatus = cleanActiveStatus;

            if (deleteId.HasValue)
            {
                ViewBag.PromotionToDelete = _context.KhuyenMais
                    .AsNoTracking()
                    .Include(km => km.DonHangs)
                    .FirstOrDefault(km => km.MaKM == deleteId.Value);
            }

            return View(query.OrderByDescending(km => km.MaKM).ToList());
        }

        public IActionResult Create()
        {
            var now = DateTime.Now;
            var model = new KhuyenMai
            {
                PhanTramGiam = 10,
                GiamToiDa = 50000,
                DonToiThieu = 100000,
                SoLuongConLai = 100,
                NgayBatDau = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0),
                NgayKetThuc = new DateTime(now.Year, now.Month, now.Day, 23, 59, 0).AddDays(7),
                TrangThai = true
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(KhuyenMai model)
        {
            ModelState.Remove("DonHangs");
            ValidatePromotionBusiness(model);

            if (ModelState.IsValid)
            {
                model.MaCode = model.MaCode.Trim().ToUpper();
                model.TenChuongTrinh = model.TenChuongTrinh.Trim();

                _context.KhuyenMais.Add(model);
                _context.SaveChanges();
                TempData["Success"] = "Thêm khuyến mãi thành công!";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        public IActionResult Edit(int id)
        {
            var model = _context.KhuyenMais.AsNoTracking().FirstOrDefault(km => km.MaKM == id);
            if (model == null) return NotFound();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, KhuyenMai model)
        {
            if (id != model.MaKM) return NotFound();

            ModelState.Remove("DonHangs");
            ValidatePromotionBusiness(model, id);

            if (ModelState.IsValid)
            {
                var existing = _context.KhuyenMais.FirstOrDefault(km => km.MaKM == id);
                if (existing == null) return NotFound();

                existing.MaCode = model.MaCode.Trim().ToUpper();
                existing.TenChuongTrinh = model.TenChuongTrinh.Trim();
                existing.PhanTramGiam = model.PhanTramGiam;
                existing.GiamToiDa = model.GiamToiDa;
                existing.DonToiThieu = model.DonToiThieu;
                existing.SoLuongConLai = model.SoLuongConLai;
                existing.NgayBatDau = model.NgayBatDau;
                existing.NgayKetThuc = model.NgayKetThuc;
                existing.TrangThai = model.TrangThai;

                _context.SaveChanges();
                TempData["Success"] = "Cập nhật khuyến mãi thành công!";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        public IActionResult Delete(int id)
        {
            var exists = _context.KhuyenMais.AsNoTracking().Any(km => km.MaKM == id);
            if (!exists) return NotFound();

            return RedirectToAction(nameof(Index), new { deleteId = id });
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var existing = _context.KhuyenMais.FirstOrDefault(km => km.MaKM == id);
            if (existing != null)
            {
                bool usedInOrder = _context.DonHangs.Any(dh => dh.MaKM == id);
                if (usedInOrder)
                {
                    TempData["Error"] = "Không thể xóa khuyến mãi vì đã có đơn hàng sử dụng mã này!";
                    return RedirectToAction(nameof(Index));
                }

                _context.KhuyenMais.Remove(existing);
                _context.SaveChanges();
                TempData["Success"] = "Xóa khuyến mãi thành công!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}