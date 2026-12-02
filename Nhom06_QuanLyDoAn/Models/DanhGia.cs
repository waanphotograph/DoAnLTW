using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nhom06_QuanLyDoAn.Models
{
    [Table("DanhGia")]
    public class DanhGia
    {
        [Key]
        public int MaDG { get; set; }

        public int MaSP { get; set; }

        [ForeignKey("MaSP")]
        public SanPham? SanPham { get; set; }

        public int MaTK { get; set; }

        [ForeignKey("MaTK")]
        public TaiKhoan? TaiKhoan { get; set; }

        [Range(1, 5, ErrorMessage = "Đánh giá từ 1 đến 5 sao.")]
        public int SoSao { get; set; }

        public string? NoiDung { get; set; }

        public DateTime NgayDanhGia { get; set; } = DateTime.Now;
    }
}
