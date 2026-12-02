using Nhom06_QuanLyDoAn.Data;
using Nhom06_QuanLyDoAn.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Nhom06_QuanLyDoAn.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const string CART_KEY = "MY_CART";

        private const double StoreLatitude = 10.806178;
        private const double StoreLongitude = 106.628658;
        private const double MaxDeliveryDistance = 15;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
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

        public IActionResult AddToCart(int id)
        {
            var product = _context.SanPhams.Find(id);
            if (product == null) return NotFound();

            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.MaSP == id);

            if (item != null)
            {
                item.SoLuong++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    MaSP = product.MaSP,
                    TenSanPham = product.TenSanPham,
                    AnhSanPham = product.AnhSanPham ?? "no-image.jpg",
                    GiaBan = product.GiaBan,
                    SoLuong = 1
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
            string paymentMethod)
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
            decimal grandTotal = subtotal + shippingFee;

            int accountId = HttpContext.Session.GetInt32("AccountId") ?? 3;
            string customerName = HttpContext.Session.GetString("FullName") ?? "Khách hàng";

            var order = new DonHang
            {
                NgayDat = DateTime.Now,
                TamTinh = subtotal,
                TienGiam = 0,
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
                MaTK = accountId
            };

            _context.DonHangs.Add(order);
            _context.SaveChanges();

            foreach (var item in cart)
            {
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
            HttpContext.Session.Remove(CART_KEY);

            return View("OrderSuccess", order);
        }
    }
}
