using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nhom06_QuanLyDoAn.Models
{
    [Table("ChiTietPhieuXuat")]
    public class ChiTietPhieuXuat
    {
        [Key]
        public int MaCTPX { get; set; }

        public int MaPhieuXuat { get; set; }

        [ForeignKey("MaPhieuXuat")]
        public PhieuXuatKho? PhieuXuatKho { get; set; }

        public int MaSP { get; set; }

        [ForeignKey("MaSP")]
        public SanPham? SanPham { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Số lượng xuất phải lớn hơn 0.")]
        public int SoLuongXuat { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Đơn giá xuất không được âm.")]
        [Column(TypeName = "numeric(18,2)")]
        public decimal DonGiaXuat { get; set; }
    }
}
