using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nhom06_QuanLyDoAn.Models
{
    [Table("TaiKhoan")]
    public class TaiKhoan
    {
        [Key]
        public int MaTK { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập hoặc email.")]
        [MaxLength(120)]
        public string TenDangNhap { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? MatKhauHash { get; set; }

        [MaxLength(100)]
        public string? GoogleId { get; set; }

        [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
        [MaxLength(120)]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
        [MaxLength(100)]
        public string HoTen { get; set; } = string.Empty;

        [RegularExpression(@"^(03|05|07|08|09)[0-9]{8}$", ErrorMessage = "Số điện thoại Việt Nam phải gồm 10 chữ số.")]
        [MaxLength(15)]
        public string? SoDienThoai { get; set; }

        public string? DiaChi { get; set; }

        [MaxLength(500)]
        public string? AnhDaiDien { get; set; } = "default-avatar.png";

        [Required]
        [MaxLength(20)]
        public string VaiTro { get; set; } = "User";

        public bool TrangThaiHoatDong { get; set; } = true;

        public DateTime NgayTao { get; set; } = DateTime.Now;

        public ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();
        public ICollection<DanhGia> DanhGias { get; set; } = new List<DanhGia>();
        public ICollection<GioHangChiTiet> GioHangChiTiets { get; set; } = new List<GioHangChiTiet>();
        public ICollection<PhieuNhapKho> PhieuNhapKhos { get; set; } = new List<PhieuNhapKho>();
        public ICollection<PhieuXuatKho> PhieuXuatKhos { get; set; } = new List<PhieuXuatKho>();
    }
}
