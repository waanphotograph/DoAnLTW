using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nhom06_QuanLyDoAn.Models
{
    [Table("HinhAnhSanPham")]
    public class HinhAnhSanPham
    {
        [Key]
        public int MaHinh { get; set; }

        public int MaSP { get; set; }

        [ForeignKey("MaSP")]
        public SanPham? SanPham { get; set; }

        [Required]
        [MaxLength(500)]
        public string DuongDanAnh { get; set; } = string.Empty;
    }
}
