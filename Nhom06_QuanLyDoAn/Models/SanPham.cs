using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nhom06_QuanLyDoAn.Models
{
    [Table("SanPham")]
    public class SanPham
    {
        [Key]
        public int MaSP { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm.")]
        [MaxLength(200)]
        public string TenSanPham { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn danh mục.")]
        public int MaDM { get; set; }

        [ForeignKey("MaDM")]
        public DanhMuc? DanhMuc { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập đơn vị tính.")]
        [MaxLength(30)]
        public string DonViTinh { get; set; } = "Gói";

        [Required(ErrorMessage = "Vui lòng nhập giá nhập.")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá nhập không được âm.")]
        [Column(TypeName = "numeric(18,2)")]
        public decimal GiaNhap { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá bán.")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá bán không được âm.")]
        [Column(TypeName = "numeric(18,2)")]
        public decimal GiaBan { get; set; }

        public string? MoTa { get; set; }

        [MaxLength(500)]
        public string? AnhSanPham { get; set; } = "no-image.jpg";

        [Range(0, int.MaxValue, ErrorMessage = "Số lượng tồn không được âm.")]
        public int SoLuongTon { get; set; } = 0;

        [DataType(DataType.Date)]
        public DateOnly? NgaySanXuat { get; set; }

        [DataType(DataType.Date)]
        public DateOnly? HanSuDung { get; set; }

        public DateTime? NgayNhapGanNhat { get; set; }

        public DateTime? NgayXuatGanNhat { get; set; }

        [Required]
        [MaxLength(30)]
        public string TrangThai { get; set; } = "Đang bán";

        public DateTime NgayTao { get; set; } = DateTime.Now;

        public ICollection<HinhAnhSanPham> HinhAnhSanPhams { get; set; } = new List<HinhAnhSanPham>();
        public ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; } = new List<ChiTietPhieuNhap>();
        public ICollection<ChiTietPhieuXuat> ChiTietPhieuXuats { get; set; } = new List<ChiTietPhieuXuat>();
        public ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();
        public ICollection<DanhGia> DanhGias { get; set; } = new List<DanhGia>();
    }
}
