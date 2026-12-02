namespace Nhom06_QuanLyDoAn.Models
{
    public class CartItem
    {
        public int MaSP { get; set; }
        public string TenSanPham { get; set; } = string.Empty;
        public string AnhSanPham { get; set; } = string.Empty;
        public decimal GiaBan { get; set; }
        public int SoLuong { get; set; }
        public decimal ThanhTien => GiaBan * SoLuong;
    }
}
