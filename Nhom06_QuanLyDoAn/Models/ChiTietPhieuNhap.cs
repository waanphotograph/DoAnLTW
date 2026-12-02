using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nhom06_QuanLyDoAn.Models
{
    [Table("ChiTietPhieuNhap")]
    public class ChiTietPhieuNhap
    {
        [Key]
        public int MaCTPN { get; set; }

        public int MaPhieuNhap { get; set; }

        [ForeignKey("MaPhieuNhap")]
        public PhieuNhapKho? PhieuNhapKho { get; set; }

        public int MaSP { get; set; }

        [ForeignKey("MaSP")]
        public SanPham? SanPham { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Số lượng nhập phải lớn hơn 0.")]
        public int SoLuongNhap { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Đơn giá nhập không được âm.")]
        [Column(TypeName = "numeric(18,2)")]
        public decimal DonGiaNhap { get; set; }

        [DataType(DataType.Date)]
        public DateOnly NgaySanXuat { get; set; }

        [DataType(DataType.Date)]
        public DateOnly HanSuDung { get; set; }
    }
}
