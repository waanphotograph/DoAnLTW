using System.Security.Claims;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Nhom06_QuanLyDoAn.Data;
using Nhom06_QuanLyDoAn.Models;

namespace Nhom06_QuanLyDoAn.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CartController> _logger;
        private const string CART_KEY = "MY_CART";

        private const double StoreLatitude = 10.806178;
        private const double StoreLongitude = 106.628658;
        private const double MaxDeliveryDistance = 15;

        public CartController(ApplicationDbContext context, ILogger<CartController> logger)
        {
            _context = context;
            _logger = logger;
        }

        private List<CartItem> GetCart()
        {
            var json = HttpContext.Session.GetString(CART_KEY);

            return string.IsNullOrEmpty(json)
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(json)
                    ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString(
                CART_KEY, JsonSerializer.Serialize(cart));
        }

        public IActionResult Index()
        {
            return View(GetCart());
        }

        public IActionResult AddToCart(int id, int quantity = 1)
        {
            if (quantity < 1) quantity = 1;

            var product = _context.SanPhams.Find(id);
            if (product == null) return NotFound();

            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.MaSP == id);

            if (item != null)
            {
                item.SoLuong += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    MaSP = product.MaSP,
                    TenSanPham = product.TenSanPham,
                    AnhSanPham = product.AnhSanPham ?? "no-image.jpg",
                    GiaBan = product.GiaBan,
                    SoLuong = quantity
                });
            }

            SaveCart(cart);

            string referer = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referer))
                return Redirect(referer);

            return RedirectToAction("Products", "Home");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int id, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.MaSP == id);

            if (item != null)
            {
                if (quantity > 0)
                    item.SoLuong = quantity;
                else
                    cart.Remove(item);

                SaveCart(cart);
            }

            return RedirectToAction("Index");
        }

        public IActionResult Remove(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.MaSP == id);

            if (item != null)
            {
                cart.Remove(item);
                SaveCart(cart);
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult CheckVoucher(string? code)
        {
            var cart = GetCart();
            if (!cart.Any())
                return Json(new { valid = false, discount = 0m, message = "Giỏ hàng đang trống." });

            if (string.IsNullOrWhiteSpace(code))
                return Json(new { valid = false, discount = 0m, message = "Vui lòng nhập mã giảm giá." });

            decimal subtotal = cart.Sum(c => c.GiaBan * c.SoLuong);
            var normalized = code.Trim().ToUpper();
            var now = DateTime.Now;

            var voucher = _context.KhuyenMais.FirstOrDefault(k =>
                k.MaCode.ToUpper() == normalized &&
                k.TrangThai &&
                k.NgayBatDau <= now &&
                k.NgayKetThuc >= now &&
                k.SoLuongConLai > 0);

            if (voucher == null)
                return Json(new { valid = false, discount = 0m, message = "Mã giảm giá không hợp lệ hoặc đã hết hạn." });

            if (subtotal < voucher.DonToiThieu)
                return Json(new { valid = false, discount = 0m, message = $"Đơn hàng tối thiểu {voucher.DonToiThieu:N0}đ." });

            decimal discount = Math.Round(subtotal * voucher.PhanTramGiam / 100m, 0);
            if (voucher.GiamToiDa > 0 && discount > voucher.GiamToiDa)
            {
                discount = voucher.GiamToiDa;
            }

            return Json(new
            {
                valid = true,
                discount,
                message = $"Áp dụng mã {voucher.MaCode}: giảm {discount:N0}đ"
            });
        }

        private double CalculateDistance(
            double lat1, double lon1,
            double lat2, double lon2)
        {
            const double R = 6371;

            double dLat = (lat2 - lat1) * Math.PI / 180;
            double dLon = (lon2 - lon1) * Math.PI / 180;

            double a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(lat1 * Math.PI / 180) *
                Math.Cos(lat2 * Math.PI / 180) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(
                Math.Sqrt(a), Math.Sqrt(1 - a));

            return R * c;
        }

        private decimal CalculateShippingFee(double distance)
        {
            if (distance <= 2)
                return 15000;

            double extraKm = Math.Ceiling(distance - 2);
            return 15000 + (decimal)extraKm * 4000;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Checkout(
            string shippingAddress,
            string orderPhone,
            double deliveryLatitude,
            double deliveryLongitude,
            string paymentMethod,
            string? voucherCode = null)
        {
            var cart = GetCart();
            if (!cart.Any())
                return RedirectToAction("Index");

            if (string.IsNullOrWhiteSpace(shippingAddress))
            {
                TempData["Error"] = "Vui lòng nhập địa chỉ giao hàng.";
                return RedirectToAction("Index");
            }

            if (!Regex.IsMatch(
                orderPhone ?? "",
                @"^(03|05|07|08|09)[0-9]{8}$"))
            {
                TempData["Error"] = "Số điện thoại không đúng định dạng Việt Nam.";
                return RedirectToAction("Index");
            }

            if (deliveryLatitude < -90 || deliveryLatitude > 90 ||
                deliveryLongitude < -180 || deliveryLongitude > 180 ||
                (deliveryLatitude == 0 && deliveryLongitude == 0))
            {
                TempData["Error"] = "Vui lòng xác định vị trí giao hàng bằng GPS.";
                return RedirectToAction("Index");
            }

            if (paymentMethod != "QR" && paymentMethod != "COD")
            {
                TempData["Error"] = "Phương thức thanh toán không hợp lệ.";
                return RedirectToAction("Index");
            }

            double distance = CalculateDistance(
                StoreLatitude,
                StoreLongitude,
                deliveryLatitude,
                deliveryLongitude
            );

            if (distance > MaxDeliveryDistance)
            {
                TempData["Error"] = "Địa chỉ của bạn nằm ngoài phạm vi giao hàng 15 km.";
                return RedirectToAction("Index");
            }

            decimal subtotal = cart.Sum(c => c.GiaBan * c.SoLuong);
            decimal shippingFee = subtotal > 200000 ? 0 : CalculateShippingFee(distance);

            int? sessionAccountId = HttpContext.Session.GetInt32("AccountId");
            if (!sessionAccountId.HasValue && int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var claimAccountId))
            {
                sessionAccountId = claimAccountId;
            }
            int accountId = sessionAccountId
                ?? _context.TaiKhoans.OrderBy(t => t.MaTK).Select(t => t.MaTK).FirstOrDefault();

            string customerName = HttpContext.Session.GetString("FullName")
                ?? User.Identity?.Name
                ?? "Khách hàng";

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                int? maKm = null;
                decimal discount = 0;

                if (!string.IsNullOrWhiteSpace(voucherCode))
                {
                    var code = voucherCode.Trim().ToUpper();
                    var now = DateTime.Now;
                    var voucher = _context.KhuyenMais.FirstOrDefault(k =>
                        k.MaCode.ToUpper() == code &&
                        k.TrangThai &&
                        k.NgayBatDau <= now &&
                        k.NgayKetThuc >= now &&
                        k.SoLuongConLai > 0);

                    if (voucher == null)
                    {
                        transaction.Rollback();
                        TempData["Error"] = "Mã giảm giá không hợp lệ hoặc đã hết hạn.";
                        return RedirectToAction("Index");
                    }

                    if (subtotal < voucher.DonToiThieu)
                    {
                        transaction.Rollback();
                        TempData["Error"] = $"Đơn hàng tối thiểu {voucher.DonToiThieu:N0}đ để áp dụng mã này.";
                        return RedirectToAction("Index");
                    }

                    discount = Math.Round(subtotal * voucher.PhanTramGiam / 100m, 0);
                    if (voucher.GiamToiDa > 0 && discount > voucher.GiamToiDa)
                    {
                        discount = voucher.GiamToiDa;
                    }

                    voucher.SoLuongConLai -= 1;
                    maKm = voucher.MaKM;
                }

                decimal grandTotal = Math.Max(0, subtotal - discount) + shippingFee;

                var order = new DonHang
                {
                    NgayDat = DateTime.Now,
                    TamTinh = subtotal,
                    TienGiam = discount,
                    PhiVanChuyen = shippingFee,
                    TongThanhToan = grandTotal,
                    KhoangCachKm = Math.Round((decimal)distance, 2),
                    TrangThaiDonHang = "Chờ duyệt",
                    TenNguoiNhan = customerName,
                    DiaChiGiaoHang = shippingAddress,
                    SdtNguoiNhan = orderPhone!,
                    ViDoGiao = deliveryLatitude,
                    KinhDoGiao = deliveryLongitude,
                    PhuongThucThanhToan = paymentMethod == "QR" ? "Chuyển khoản" : "COD",
                    TrangThaiThanhToan = "Chưa thanh toán",
                    MaTK = accountId,
                    MaKM = maKm
                };

                _context.DonHangs.Add(order);
                _context.SaveChanges();

                foreach (var item in cart)
                {
                    var product = _context.SanPhams.FirstOrDefault(p => p.MaSP == item.MaSP);
                    if (product == null || product.SoLuongTon < item.SoLuong)
                    {
                        transaction.Rollback();
                        TempData["Error"] = $"Sản phẩm '{item.TenSanPham}' không đủ số lượng tồn kho.";
                        return RedirectToAction("Index");
                    }

                    product.SoLuongTon -= item.SoLuong;
                    product.NgayXuatGanNhat = DateTime.Now;
                    if (product.SoLuongTon == 0)
                    {
                        product.TrangThai = "Hết hàng";
                    }

                    var detail = new ChiTietDonHang
                    {
                        MaDH = order.MaDH,
                        MaSP = item.MaSP,
                        SoLuong = item.SoLuong,
                        DonGiaBan = item.GiaBan
                    };

                    _context.ChiTietDonHangs.Add(detail);
                }

                _context.SaveChanges();
                transaction.Commit();

                _logger.LogInformation("Order #{OrderId} created by account {AccountId}, total {Total}", order.MaDH, accountId, grandTotal);
                HttpContext.Session.Remove(CART_KEY);

                return View("OrderSuccess", order);
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.LogError(ex, "Checkout transaction failed for account {AccountId}", accountId);
                TempData["Error"] = "Có lỗi xảy ra khi đặt hàng, vui lòng thử lại.";
                return RedirectToAction("Index");
            }
        }
    }
}
