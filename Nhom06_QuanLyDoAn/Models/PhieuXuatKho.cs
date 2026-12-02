using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nhom06_QuanLyDoAn.Models
{
    [Table("PhieuXuatKho")]
    public class PhieuXuatKho
    {
        [Key]
        public int MaPhieuXuat { get; set; }

        [Required]
        [MaxLength(30)]
        public string LoaiXuat { get; set; } = "Xuất đại lý";

        [MaxLength(150)]
        public string? TenDaiLy { get; set; }

        [MaxLength(15)]
        public string? SdtLienHe { get; set; }

        public int MaNguoiXuat { get; set; }

        [ForeignKey("MaNguoiXuat")]
        public TaiKhoan? NguoiXuat { get; set; }

        public DateTime NgayXuat { get; set; } = DateTime.Now;

        [Column(TypeName = "numeric(18,2)")]
        public decimal TongTienXuat { get; set; } = 0;

        public string? GhiChu { get; set; }

        public ICollection<ChiTietPhieuXuat> ChiTietPhieuXuats { get; set; } = new List<ChiTietPhieuXuat>();
    }
}
