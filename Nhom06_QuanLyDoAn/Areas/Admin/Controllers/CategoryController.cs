using Nhom06_QuanLyDoAn.Data;
using Nhom06_QuanLyDoAn.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Nhom06_QuanLyDoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,NhanVien")]
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var dsDanhMuc = _context.DanhMucs.ToList();
            return View(dsDanhMuc);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DanhMuc category)
        {
            ModelState.Remove("SanPhams");
            ModelState.Remove("DanhMucCons");

            if (ModelState.IsValid)
            {
                _context.DanhMucs.Add(category);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        public IActionResult Edit(int id)
        {
            var category = _context.DanhMucs.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, DanhMuc category)
        {
            if (id != category.MaDM)
            {
                return NotFound();
            }

            ModelState.Remove("SanPhams");
            ModelState.Remove("DanhMucCons");

            if (ModelState.IsValid)
            {
                _context.DanhMucs.Update(category);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        public IActionResult Delete(int id)
        {
            var category = _context.DanhMucs.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var category = _context.DanhMucs.Find(id);
            if (category != null)
            {
                _context.DanhMucs.Remove(category);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
