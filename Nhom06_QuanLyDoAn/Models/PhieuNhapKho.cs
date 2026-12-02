using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nhom06_QuanLyDoAn.Models
{
    [Table("PhieuNhapKho")]
    public class PhieuNhapKho
    {
        [Key]
        public int MaPhieuNhap { get; set; }

        public int MaNCC { get; set; }

        [ForeignKey("MaNCC")]
        public NhaCungCap? NhaCungCap { get; set; }

        public int MaNguoiNhap { get; set; }

        [ForeignKey("MaNguoiNhap")]
        public TaiKhoan? NguoiNhap { get; set; }

        public DateTime NgayNhap { get; set; } = DateTime.Now;

        [Column(TypeName = "numeric(18,2)")]
        public decimal TongTienNhap { get; set; } = 0;

        public string? GhiChu { get; set; }

        public ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; } = new List<ChiTietPhieuNhap>();
    }
}
