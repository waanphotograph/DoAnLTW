using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nhom06_QuanLyDoAn.Models
{
    [Table("KhuyenMai")]
    public class KhuyenMai
    {
        [Key]
        public int MaKM { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã code.")]
        [MaxLength(30)]
        public string MaCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tên chương trình.")]
        [MaxLength(150)]
        public string TenChuongTrinh { get; set; } = string.Empty;

        [Range(1, 100, ErrorMessage = "Phần trăm giảm từ 1% đến 100%.")]
        public int PhanTramGiam { get; set; }

        [Column(TypeName = "numeric(18,2)")]
        public decimal GiamToiDa { get; set; } = 0;

        [Column(TypeName = "numeric(18,2)")]
        public decimal DonToiThieu { get; set; } = 0;

        [Range(0, int.MaxValue)]
        public int SoLuongConLai { get; set; } = 100;

        public DateTime NgayBatDau { get; set; }

        public DateTime NgayKetThuc { get; set; }

        public bool TrangThai { get; set; } = true;

        public ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();
    }
}
