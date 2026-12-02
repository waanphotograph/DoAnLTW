using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nhom06_QuanLyDoAn.Models
{
    [Table("ChiTietDonHang")]
    public class ChiTietDonHang
    {
        [Key]
        public int MaCTDH { get; set; }

        public int MaDH { get; set; }

        [ForeignKey("MaDH")]
        public DonHang? DonHang { get; set; }

        public int MaSP { get; set; }

        [ForeignKey("MaSP")]
        public SanPham? SanPham { get; set; }

        [Range(1, int.MaxValue)]
        public int SoLuong { get; set; }

        [Column(TypeName = "numeric(18,2)")]
        public decimal DonGiaBan { get; set; }
    }
}
