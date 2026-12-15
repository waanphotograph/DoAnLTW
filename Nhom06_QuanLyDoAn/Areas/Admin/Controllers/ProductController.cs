using Nhom06_QuanLyDoAn.Data;
using Nhom06_QuanLyDoAn.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Nhom06_QuanLyDoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,NhanVien")]
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public IActionResult Index()
        {
            var dsSanPham = _context.SanPhams.Include(p => p.DanhMuc).ToList();
            return View(dsSanPham);
        }

        public IActionResult Create()
        {
            ViewBag.MaDM = new SelectList(_context.DanhMucs, "MaDM", "TenDanhMuc");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(SanPham product, IFormFile? imageFile)
        {
            ModelState.Remove("DanhMuc");
            ModelState.Remove("AnhSanPham");

            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    var fileName = Path.GetFileName(imageFile.FileName);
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

                product.NgayTao = DateTime.Now;
                _context.SanPhams.Add(product);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.MaDM = new SelectList(_context.DanhMucs, "MaDM", "TenDanhMuc", product.MaDM);
            return View(product);
        }

        public IActionResult Edit(int id)
        {
            var product = _context.SanPhams.Find(id);
            if (product == null) return NotFound();

            ViewBag.MaDM = new SelectList(_context.DanhMucs, "MaDM", "TenDanhMuc", product.MaDM);
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, SanPham product, IFormFile? imageFile)
        {
            if (id != product.MaSP) return NotFound();

            ModelState.Remove("DanhMuc");
            ModelState.Remove("AnhSanPham");

            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    var fileName = Path.GetFileName(imageFile.FileName);
                    var uploadPath = Path.Combine(_env.WebRootPath, "images", "products");
                    if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

                    var filePath = Path.Combine(uploadPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        imageFile.CopyTo(stream);
                    }
                    product.AnhSanPham = fileName;
                }

                _context.SanPhams.Update(product);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.MaDM = new SelectList(_context.DanhMucs, "MaDM", "TenDanhMuc", product.MaDM);
            return View(product);
        }

        public IActionResult Delete(int id)
        {
            var product = _context.SanPhams.Include(p => p.DanhMuc).FirstOrDefault(p => p.MaSP == id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = _context.SanPhams.Find(id);
            if (product != null)
            {
                _context.SanPhams.Remove(product);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
