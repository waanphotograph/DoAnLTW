using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nhom06_QuanLyDoAn.Models
{
    [Table("DonHang")]
    public class DonHang
    {
        [Key]
        public int MaDH { get; set; }

        public int MaTK { get; set; }

        [ForeignKey("MaTK")]
        public TaiKhoan? TaiKhoan { get; set; }

        public int? MaKM { get; set; }

        [ForeignKey("MaKM")]
        public KhuyenMai? KhuyenMai { get; set; }

        public DateTime NgayDat { get; set; } = DateTime.Now;

        [Column(TypeName = "numeric(18,2)")]
        public decimal TamTinh { get; set; } = 0;

        [Column(TypeName = "numeric(18,2)")]
        public decimal TienGiam { get; set; } = 0;

        [Column(TypeName = "numeric(18,2)")]
        public decimal PhiVanChuyen { get; set; } = 0;

        [Column(TypeName = "numeric(18,2)")]
        public decimal TongThanhToan { get; set; } = 0;

        [Required]
        [MaxLength(30)]
        public string PhuongThucThanhToan { get; set; } = "COD";

        [Required]
        [MaxLength(30)]
        public string TrangThaiThanhToan { get; set; } = "Chưa thanh toán";

        [Required]
        [MaxLength(30)]
        public string TrangThaiDonHang { get; set; } = "Chờ duyệt";

        [Required(ErrorMessage = "Vui lòng nhập tên người nhận.")]
        [MaxLength(100)]
        public string TenNguoiNhan { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
        [RegularExpression(@"^(03|05|07|08|09)[0-9]{8}$", ErrorMessage = "Số điện thoại không đúng định dạng Việt Nam.")]
        [MaxLength(15)]
        public string SdtNguoiNhan { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng.")]
        public string DiaChiGiaoHang { get; set; } = string.Empty;

        [Column(TypeName = "numeric(10,2)")]
        public decimal KhoangCachKm { get; set; } = 0;

        public double? ViDoGiao { get; set; }

        public double? KinhDoGiao { get; set; }

        public string? GhiChu { get; set; }

        public ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();
    }
}
