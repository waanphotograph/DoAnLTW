using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nhom06_QuanLyDoAn.Models
{
    [Table("DanhMuc")]
    public class DanhMuc
    {
        [Key]
        public int MaDM { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên danh mục.")]
        [MaxLength(100)]
        public string TenDanhMuc { get; set; } = string.Empty;

        public string? MoTa { get; set; }

        public int? MaDanhMucCha { get; set; }

        [ForeignKey("MaDanhMucCha")]
        public DanhMuc? DanhMucCha { get; set; }

        public ICollection<DanhMuc> DanhMucCons { get; set; } = new List<DanhMuc>();

        public int ThuTuHienThi { get; set; } = 0;

        public bool TrangThai { get; set; } = true;

        public ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
    }
}
