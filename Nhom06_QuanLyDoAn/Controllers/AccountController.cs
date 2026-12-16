using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;
using Nhom06_QuanLyDoAn.Data;
using Nhom06_QuanLyDoAn.Models;

namespace Nhom06_QuanLyDoAn.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IAuthenticationSchemeProvider _schemeProvider;

        public AccountController(ApplicationDbContext context, IAuthenticationSchemeProvider schemeProvider)
        {
            _context = context;
            _schemeProvider = schemeProvider;
        }

        private async Task SignInAccountAsync(TaiKhoan acc)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, acc.MaTK.ToString()),
                new Claim(ClaimTypes.Name, acc.HoTen ?? acc.TenDangNhap),
                new Claim(ClaimTypes.Role, acc.VaiTro ?? "User")
            };

            if (!string.IsNullOrWhiteSpace(acc.Email))
            {
                claims.Add(new Claim(ClaimTypes.Email, acc.Email));
            }

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            HttpContext.Session.SetInt32("AccountId", acc.MaTK);
            HttpContext.Session.SetString("FullName", acc.HoTen ?? acc.TenDangNhap);
            HttpContext.Session.SetString("Role", acc.VaiTro ?? "User");
        }

        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password, string? returnUrl = null)
        {
            var acc = _context.TaiKhoans.FirstOrDefault(a =>
                (a.TenDangNhap == username || a.Email == username) && a.TrangThaiHoatDong);

            bool validPassword = false;
            const string seedPlaceholderHash = "$2a$11$rBnK7zW8mQvX2eP9kL4J8uE5Z3Y6wX1cV7bN9mQ2wE4rT6yU8iO0a";
            if (acc != null && !string.IsNullOrEmpty(acc.MatKhauHash))
            {
                if (acc.MatKhauHash == seedPlaceholderHash && password == "123456")
                {
                    validPassword = true;
                    acc.MatKhauHash = BCrypt.Net.BCrypt.HashPassword(password);
                    _context.SaveChanges();
                }
                else if (acc.MatKhauHash.StartsWith("$2"))
                {
                    try
                    {
                        validPassword = BCrypt.Net.BCrypt.Verify(password, acc.MatKhauHash);
                    }
                    catch
                    {
                        validPassword = false;
                    }
                }
                else if (acc.MatKhauHash == password)
                {
                    validPassword = true;
                    acc.MatKhauHash = BCrypt.Net.BCrypt.HashPassword(password);
                    _context.SaveChanges();
                }
            }

            if (acc == null || !validPassword)
            {
                ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu!";
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            await SignInAccountAsync(acc);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            if (acc.VaiTro == "Admin" || acc.VaiTro == "NhanVien")
            {
                return RedirectToAction("Index", "Order", new { area = "Admin" });
            }

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> GoogleLogin(string? returnUrl = null)
        {
            var googleScheme = await _schemeProvider.GetSchemeAsync(GoogleDefaults.AuthenticationScheme);
            if (googleScheme == null)
            {
                TempData["Error"] = "Đăng nhập Google chưa được cấu hình ClientId/ClientSecret.";
                return RedirectToAction("Login", new { returnUrl });
            }

            var properties = new AuthenticationProperties
            {
                RedirectUri = Url.Action(nameof(GoogleResponse), new { returnUrl })
            };
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        public async Task<IActionResult> GoogleResponse(string? returnUrl = null)
        {
            var result = await HttpContext.AuthenticateAsync(GoogleDefaults.AuthenticationScheme);
            if (!result.Succeeded || result.Principal == null)
            {
                TempData["Error"] = "Đăng nhập Google thất bại.";
                return RedirectToAction("Login");
            }

            var googleId = result.Principal.FindFirstValue(ClaimTypes.NameIdentifier);
            var email = result.Principal.FindFirstValue(ClaimTypes.Email);
            var name = result.Principal.FindFirstValue(ClaimTypes.Name) ?? email ?? "Người dùng Google";

            var acc = _context.TaiKhoans.FirstOrDefault(a =>
                (!string.IsNullOrEmpty(googleId) && a.GoogleId == googleId) ||
                (!string.IsNullOrEmpty(email) && (a.Email == email || a.TenDangNhap == email)));

            if (acc == null)
            {
                acc = new TaiKhoan
                {
                    TenDangNhap = email ?? $"google_{googleId}",
                    Email = email,
                    GoogleId = googleId,
                    HoTen = name,
                    VaiTro = "User",
                    TrangThaiHoatDong = true,
                    NgayTao = DateTime.Now
                };
                _context.TaiKhoans.Add(acc);
                _context.SaveChanges();
            }
            else if (string.IsNullOrEmpty(acc.GoogleId) && !string.IsNullOrEmpty(googleId))
            {
                acc.GoogleId = googleId;
                _context.SaveChanges();
            }

            if (!acc.TrangThaiHoatDong)
            {
                TempData["Error"] = "Tài khoản của bạn đã bị khóa.";
                return RedirectToAction("Login");
            }

            await SignInAccountAsync(acc);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            if (acc.VaiTro == "Admin" || acc.VaiTro == "NhanVien")
            {
                return RedirectToAction("Index", "Order", new { area = "Admin" });
            }

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(TaiKhoan account)
        {
            ModelState.Remove("VaiTro");

            account.TenDangNhap = (account.TenDangNhap ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(account.Email) &&
                account.TenDangNhap.Contains("@") &&
                account.TenDangNhap.Contains("."))
            {
                account.Email = account.TenDangNhap;
            }

            if (_context.TaiKhoans.Any(a => a.TenDangNhap == account.TenDangNhap))
            {
                ViewBag.Error = "Tên đăng nhập này đã tồn tại!";
                return View(account);
            }

            if (!string.IsNullOrWhiteSpace(account.Email) &&
                _context.TaiKhoans.Any(a => a.Email == account.Email))
            {
                ViewBag.Error = "Email này đã được sử dụng!";
                return View(account);
            }

            if (string.IsNullOrWhiteSpace(account.MatKhauHash))
            {
                ViewBag.Error = "Vui lòng nhập mật khẩu!";
                return View(account);
            }

            if (ModelState.IsValid)
            {
                account.MatKhauHash = BCrypt.Net.BCrypt.HashPassword(account.MatKhauHash);
                account.VaiTro = "User";
                account.TrangThaiHoatDong = true;
                account.NgayTao = DateTime.Now;

                _context.TaiKhoans.Add(account);
                _context.SaveChanges();

                TempData["Success"] = "Đăng ký thành công! Vui lòng đăng nhập.";
                return RedirectToAction("Login");
            }

            return View(account);
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
