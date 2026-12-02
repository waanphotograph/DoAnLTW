using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nhom06_QuanLyDoAn.Models
{
    [Table("GioHangChiTiet")]
    public class GioHangChiTiet
    {
        [Key]
        public int MaGH { get; set; }

        public int MaTK { get; set; }

        [ForeignKey("MaTK")]
        public TaiKhoan? TaiKhoan { get; set; }

        public int MaSP { get; set; }

        [ForeignKey("MaSP")]
        public SanPham? SanPham { get; set; }

        [Range(1, int.MaxValue)]
        public int SoLuong { get; set; }

        public DateTime NgayThem { get; set; } = DateTime.Now;
    }
}
