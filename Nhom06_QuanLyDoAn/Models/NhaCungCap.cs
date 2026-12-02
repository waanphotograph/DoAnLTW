using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nhom06_QuanLyDoAn.Models
{
    [Table("NhaCungCap")]
    public class NhaCungCap
    {
        [Key]
        public int MaNCC { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên nhà cung cấp.")]
        [MaxLength(150)]
        public string TenNCC { get; set; } = string.Empty;

        [MaxLength(15)]
        public string? SoDienThoai { get; set; }

        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        [MaxLength(120)]
        public string? Email { get; set; }

        public string? DiaChi { get; set; }

        public bool TrangThai { get; set; } = true;

        public ICollection<PhieuNhapKho> PhieuNhapKhos { get; set; } = new List<PhieuNhapKho>();
    }
}
