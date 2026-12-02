using Nhom06_QuanLyDoAn.Models;
using Microsoft.EntityFrameworkCore;

namespace Nhom06_QuanLyDoAn.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<TaiKhoan> TaiKhoans { get; set; }
        public DbSet<DanhMuc> DanhMucs { get; set; }
        public DbSet<NhaCungCap> NhaCungCaps { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<HinhAnhSanPham> HinhAnhSanPhams { get; set; }
        public DbSet<PhieuNhapKho> PhieuNhapKhos { get; set; }
        public DbSet<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; }
        public DbSet<PhieuXuatKho> PhieuXuatKhos { get; set; }
        public DbSet<ChiTietPhieuXuat> ChiTietPhieuXuats { get; set; }
        public DbSet<KhuyenMai> KhuyenMais { get; set; }
        public DbSet<DonHang> DonHangs { get; set; }
        public DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }
        public DbSet<DanhGia> DanhGias { get; set; }
        public DbSet<GioHangChiTiet> GioHangChiTiets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TaiKhoan>().HasIndex(x => x.TenDangNhap).IsUnique();
            modelBuilder.Entity<TaiKhoan>().HasIndex(x => x.GoogleId).IsUnique();
            modelBuilder.Entity<TaiKhoan>().HasIndex(x => x.Email).IsUnique();
            modelBuilder.Entity<KhuyenMai>().HasIndex(x => x.MaCode).IsUnique();
            modelBuilder.Entity<GioHangChiTiet>().HasIndex(x => new { x.MaTK, x.MaSP }).IsUnique();

            modelBuilder.Entity<SanPham>().HasIndex(x => x.MaDM);
            modelBuilder.Entity<SanPham>().HasIndex(x => x.TenSanPham);
            modelBuilder.Entity<SanPham>().HasIndex(x => x.HanSuDung);
            modelBuilder.Entity<SanPham>().HasIndex(x => x.TrangThai);
            modelBuilder.Entity<DonHang>().HasIndex(x => x.MaTK);
            modelBuilder.Entity<DonHang>().HasIndex(x => x.TrangThaiDonHang);
            modelBuilder.Entity<DonHang>().HasIndex(x => x.NgayDat);

            modelBuilder.Entity<DanhMuc>()
                .HasOne(d => d.DanhMucCha)
                .WithMany(d => d.DanhMucCons)
                .HasForeignKey(d => d.MaDanhMucCha)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<SanPham>()
                .HasOne(s => s.DanhMuc)
                .WithMany(d => d.SanPhams)
                .HasForeignKey(s => s.MaDM)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DonHang>()
                .HasOne(d => d.TaiKhoan)
                .WithMany(t => t.DonHangs)
                .HasForeignKey(d => d.MaTK)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
