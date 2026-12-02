-- ============================================================================
-- HỆ THỐNG CƠ SỞ DỮ LIỆU FRESHMART - PHIÊN BẢN TINH GỌN & THỰC TẾ (POSTGRESQL)
-- Mô hình: Cửa hàng thực phẩm (Bán lẻ Online + Nhập kho NCC + Xuất kho Đại lý)
-- ============================================================================

DROP VIEW IF EXISTS "vw_SanPhamSapHetHan" CASCADE;
DROP VIEW IF EXISTS "vw_ThongKeDoanhThuTheoNgay" CASCADE;

DROP TABLE IF EXISTS "GioHangChiTiet" CASCADE;
DROP TABLE IF EXISTS "DanhGia" CASCADE;
DROP TABLE IF EXISTS "ChiTietDonHang" CASCADE;
DROP TABLE IF EXISTS "DonHang" CASCADE;
DROP TABLE IF EXISTS "KhuyenMai" CASCADE;
DROP TABLE IF EXISTS "ChiTietPhieuXuat" CASCADE;
DROP TABLE IF EXISTS "PhieuXuatKho" CASCADE;
DROP TABLE IF EXISTS "ChiTietPhieuNhap" CASCADE;
DROP TABLE IF EXISTS "PhieuNhapKho" CASCADE;
DROP TABLE IF EXISTS "HinhAnhSanPham" CASCADE;
DROP TABLE IF EXISTS "SanPham" CASCADE;
DROP TABLE IF EXISTS "NhaCungCap" CASCADE;
DROP TABLE IF EXISTS "DanhMuc" CASCADE;
DROP TABLE IF EXISTS "TaiKhoan" CASCADE;

-- 1. BẢNG TÀI KHOẢN
-- Admin đăng nhập bằng TenDangNhap riêng (vd: 'admin') + MatKhauHash
-- Khách hàng có thể đăng nhập bằng Email (TenDangNhap = Email) hoặc liên kết Google (GoogleId)
CREATE TABLE "TaiKhoan" (
    "MaTK"                SERIAL PRIMARY KEY,
    "TenDangNhap"         VARCHAR(120) NOT NULL UNIQUE,        -- Admin dùng username riêng; Khách dùng Email
    "MatKhauHash"         VARCHAR(255) NULL,                   -- NULL nếu khách chỉ đăng nhập bằng Google
    "GoogleId"            VARCHAR(100) UNIQUE NULL,            -- Lưu Google ID khi đăng nhập/liên kết Gmail
    "Email"               VARCHAR(120) UNIQUE NULL,            -- Email liên hệ / Gmail
    "HoTen"               VARCHAR(100) NOT NULL,
    "SoDienThoai"         VARCHAR(15),
    "DiaChi"              TEXT,
    "AnhDaiDien"          VARCHAR(500) DEFAULT 'default-avatar.png',
    "VaiTro"              VARCHAR(20) NOT NULL DEFAULT 'User' CHECK ("VaiTro" IN ('Admin', 'NhanVien', 'User')),
    "TrangThaiHoatDong"   BOOLEAN NOT NULL DEFAULT TRUE,
    "NgayTao"             TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- 2. BẢNG DANH MỤC (Hỗ trợ Menu 2 cấp cha - con)
CREATE TABLE "DanhMuc" (
    "MaDM"                SERIAL PRIMARY KEY,
    "TenDanhMuc"          VARCHAR(100) NOT NULL,
    "MoTa"                TEXT,
    "MaDanhMucCha"        INT NULL REFERENCES "DanhMuc"("MaDM") ON DELETE SET NULL,
    "ThuTuHienThi"        INT NOT NULL DEFAULT 0,
    "TrangThai"           BOOLEAN NOT NULL DEFAULT TRUE
);

-- 3. BẢNG NHÀ CUNG CẤP
CREATE TABLE "NhaCungCap" (
    "MaNCC"               SERIAL PRIMARY KEY,
    "TenNCC"              VARCHAR(150) NOT NULL,
    "SoDienThoai"         VARCHAR(15),
    "Email"               VARCHAR(120),
    "DiaChi"              TEXT,
    "TrangThai"           BOOLEAN NOT NULL DEFAULT TRUE
);

-- 4. BẢNG SẢN PHẨM
CREATE TABLE "SanPham" (
    "MaSP"                SERIAL PRIMARY KEY,
    "TenSanPham"          VARCHAR(200) NOT NULL,
    "MaDM"                INT NOT NULL REFERENCES "DanhMuc"("MaDM") ON DELETE RESTRICT,
    "DonViTinh"           VARCHAR(30) NOT NULL DEFAULT 'Gói',
    "GiaNhap"             NUMERIC(18, 2) NOT NULL CHECK ("GiaNhap" >= 0),
    "GiaBan"              NUMERIC(18, 2) NOT NULL CHECK ("GiaBan" >= 0),
    "MoTa"                TEXT,
    "AnhSanPham"          VARCHAR(500) DEFAULT 'no-image.jpg',
    "SoLuongTon"          INT NOT NULL DEFAULT 0 CHECK ("SoLuongTon" >= 0),
    "NgaySanXuat"         DATE,
    "HanSuDung"           DATE,
    "NgayNhapGanNhat"     TIMESTAMP,
    "NgayXuatGanNhat"     TIMESTAMP,
    "TrangThai"           VARCHAR(30) NOT NULL DEFAULT 'Đang bán' CHECK ("TrangThai" IN ('Đang bán', 'Tạm ngừng', 'Hết hàng')),
    "NgayTao"             TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- 5. BẢNG HÌNH ẢNH SẢN PHẨM (Lưu các ảnh phụ cho trang Chi tiết)
CREATE TABLE "HinhAnhSanPham" (
    "MaHinh"              SERIAL PRIMARY KEY,
    "MaSP"                INT NOT NULL REFERENCES "SanPham"("MaSP") ON DELETE CASCADE,
    "DuongDanAnh"         VARCHAR(500) NOT NULL
);

-- 6. BẢNG PHIẾU NHẬP KHO (Nhập hàng từ Nhà cung cấp)
CREATE TABLE "PhieuNhapKho" (
    "MaPhieuNhap"         SERIAL PRIMARY KEY,
    "MaNCC"               INT NOT NULL REFERENCES "NhaCungCap"("MaNCC") ON DELETE RESTRICT,
    "MaNguoiNhap"         INT NOT NULL REFERENCES "TaiKhoan"("MaTK") ON DELETE RESTRICT,
    "NgayNhap"            TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "TongTienNhap"        NUMERIC(18, 2) NOT NULL DEFAULT 0,
    "GhiChu"              TEXT
);

-- 7. BẢNG CHI TIẾT PHIẾU NHẬP
CREATE TABLE "ChiTietPhieuNhap" (
    "MaCTPN"              SERIAL PRIMARY KEY,
    "MaPhieuNhap"         INT NOT NULL REFERENCES "PhieuNhapKho"("MaPhieuNhap") ON DELETE CASCADE,
    "MaSP"                INT NOT NULL REFERENCES "SanPham"("MaSP") ON DELETE RESTRICT,
    "SoLuongNhap"         INT NOT NULL CHECK ("SoLuongNhap" > 0),
    "DonGiaNhap"          NUMERIC(18, 2) NOT NULL CHECK ("DonGiaNhap" >= 0),
    "NgaySanXuat"         DATE NOT NULL,
    "HanSuDung"           DATE NOT NULL
);

-- 8. BẢNG PHIẾU XUẤT KHO (Xuất cho đại lý nhỏ lẻ, xuất bán hoặc xuất hủy hết hạn)
CREATE TABLE "PhieuXuatKho" (
    "MaPhieuXuat"         SERIAL PRIMARY KEY,
    "LoaiXuat"            VARCHAR(30) NOT NULL DEFAULT 'Xuất đại lý' CHECK ("LoaiXuat" IN ('Xuất đại lý', 'Xuất bán lẻ', 'Xuất hủy hết hạn')),
    "TenDaiLy"            VARCHAR(150),                        -- Tên đại lý nhỏ lẻ hoặc người nhận
    "SdtLienHe"           VARCHAR(15),
    "MaNguoiXuat"         INT NOT NULL REFERENCES "TaiKhoan"("MaTK") ON DELETE RESTRICT,
    "NgayXuat"            TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "TongTienXuat"        NUMERIC(18, 2) NOT NULL DEFAULT 0,
    "GhiChu"              TEXT
);

-- 9. BẢNG CHI TIẾT PHIẾU XUẤT
CREATE TABLE "ChiTietPhieuXuat" (
    "MaCTPX"              SERIAL PRIMARY KEY,
    "MaPhieuXuat"         INT NOT NULL REFERENCES "PhieuXuatKho"("MaPhieuXuat") ON DELETE CASCADE,
    "MaSP"                INT NOT NULL REFERENCES "SanPham"("MaSP") ON DELETE RESTRICT,
    "SoLuongXuat"         INT NOT NULL CHECK ("SoLuongXuat" > 0),
    "DonGiaXuat"          NUMERIC(18, 2) NOT NULL CHECK ("DonGiaXuat" >= 0)
);

-- 10. BẢNG KHUYẾN MÃI (Mã giảm giá)
CREATE TABLE "KhuyenMai" (
    "MaKM"                SERIAL PRIMARY KEY,
    "MaCode"              VARCHAR(30) NOT NULL UNIQUE,
    "TenChuongTrinh"      VARCHAR(150) NOT NULL,
    "PhanTramGiam"        INT NOT NULL CHECK ("PhanTramGiam" BETWEEN 1 AND 100),
    "GiamToiDa"           NUMERIC(18, 2) NOT NULL DEFAULT 0,
    "DonToiThieu"         NUMERIC(18, 2) NOT NULL DEFAULT 0,
    "SoLuongConLai"       INT NOT NULL DEFAULT 100 CHECK ("SoLuongConLai" >= 0),
    "NgayBatDau"          TIMESTAMP NOT NULL,
    "NgayKetThuc"         TIMESTAMP NOT NULL,
    "TrangThai"           BOOLEAN NOT NULL DEFAULT TRUE
);

-- 11. BẢNG ĐƠN HÀNG (Khách mua online)
CREATE TABLE "DonHang" (
    "MaDH"                SERIAL PRIMARY KEY,
    "MaTK"                INT NOT NULL REFERENCES "TaiKhoan"("MaTK") ON DELETE RESTRICT,
    "MaKM"                INT NULL REFERENCES "KhuyenMai"("MaKM") ON DELETE SET NULL,
    "NgayDat"             TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "TamTinh"             NUMERIC(18, 2) NOT NULL DEFAULT 0,
    "TienGiam"            NUMERIC(18, 2) NOT NULL DEFAULT 0,
    "PhiVanChuyen"        NUMERIC(18, 2) NOT NULL DEFAULT 0,
    "TongThanhToan"       NUMERIC(18, 2) NOT NULL DEFAULT 0,
    "PhuongThucThanhToan" VARCHAR(30) NOT NULL DEFAULT 'COD' CHECK ("PhuongThucThanhToan" IN ('COD', 'Chuyển khoản', 'VNPAY')),
    "TrangThaiThanhToan"  VARCHAR(30) NOT NULL DEFAULT 'Chưa thanh toán' CHECK ("TrangThaiThanhToan" IN ('Chưa thanh toán', 'Đã thanh toán', 'Hoàn tiền')),
    "TrangThaiDonHang"    VARCHAR(30) NOT NULL DEFAULT 'Chờ duyệt' CHECK ("TrangThaiDonHang" IN ('Chờ duyệt', 'Đang xử lý', 'Đang giao', 'Hoàn thành', 'Đã hủy')),
    "TenNguoiNhan"        VARCHAR(100) NOT NULL,
    "SdtNguoiNhan"        VARCHAR(15) NOT NULL,
    "DiaChiGiaoHang"      TEXT NOT NULL,
    "KhoangCachKm"        NUMERIC(10, 2) NOT NULL DEFAULT 0,
    "ViDoGiao"            DOUBLE PRECISION,
    "KinhDoGiao"          DOUBLE PRECISION,
    "GhiChu"              TEXT
);

-- 12. BẢNG CHI TIẾT ĐƠN HÀNG
CREATE TABLE "ChiTietDonHang" (
    "MaCTDH"              SERIAL PRIMARY KEY,
    "MaDH"                INT NOT NULL REFERENCES "DonHang"("MaDH") ON DELETE CASCADE,
    "MaSP"                INT NOT NULL REFERENCES "SanPham"("MaSP") ON DELETE RESTRICT,
    "SoLuong"             INT NOT NULL CHECK ("SoLuong" > 0),
    "DonGiaBan"           NUMERIC(18, 2) NOT NULL CHECK ("DonGiaBan" >= 0)
);

-- 13. BẢNG ĐÁNH GIÁ SẢN PHẨM
CREATE TABLE "DanhGia" (
    "MaDG"                SERIAL PRIMARY KEY,
    "MaSP"                INT NOT NULL REFERENCES "SanPham"("MaSP") ON DELETE CASCADE,
    "MaTK"                INT NOT NULL REFERENCES "TaiKhoan"("MaTK") ON DELETE CASCADE,
    "SoSao"               INT NOT NULL CHECK ("SoSao" BETWEEN 1 AND 5),
    "NoiDung"             TEXT,
    "NgayDanhGia"         TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- 14. BẢNG GIỎ HÀNG CHI TIẾT
CREATE TABLE "GioHangChiTiet" (
    "MaGH"                SERIAL PRIMARY KEY,
    "MaTK"                INT NOT NULL REFERENCES "TaiKhoan"("MaTK") ON DELETE CASCADE,
    "MaSP"                INT NOT NULL REFERENCES "SanPham"("MaSP") ON DELETE CASCADE,
    "SoLuong"             INT NOT NULL CHECK ("SoLuong" > 0),
    "NgayThem"            TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UNIQUE ("MaTK", "MaSP")
);

-- ============================================================================
-- INDEX TỐI ƯU HIỆU NĂNG TRUY VẤN
-- ============================================================================
CREATE INDEX "IX_SanPham_MaDM" ON "SanPham" ("MaDM");
CREATE INDEX "IX_SanPham_TenSanPham" ON "SanPham" ("TenSanPham");
CREATE INDEX "IX_SanPham_HanSuDung" ON "SanPham" ("HanSuDung");
CREATE INDEX "IX_SanPham_TrangThai" ON "SanPham" ("TrangThai");
CREATE INDEX "IX_DonHang_MaTK" ON "DonHang" ("MaTK");
CREATE INDEX "IX_DonHang_TrangThai" ON "DonHang" ("TrangThaiDonHang");
CREATE INDEX "IX_DonHang_NgayDat" ON "DonHang" ("NgayDat" DESC);
CREATE INDEX "IX_PhieuNhap_NgayNhap" ON "PhieuNhapKho" ("NgayNhap" DESC);
CREATE INDEX "IX_PhieuXuat_NgayXuat" ON "PhieuXuatKho" ("NgayXuat" DESC);

-- ============================================================================
-- VIEWS HỖ TRỢ THỐNG KÊ (Dùng cho ADO.NET ở Admin)
-- ============================================================================

CREATE OR REPLACE VIEW "vw_SanPhamSapHetHan" AS
SELECT
    sp."MaSP",
    sp."TenSanPham",
    dm."TenDanhMuc",
    sp."SoLuongTon",
    sp."NgaySanXuat",
    sp."HanSuDung",
    (sp."HanSuDung" - CURRENT_DATE) AS "SoNgayConLai",
    CASE
        WHEN sp."HanSuDung" < CURRENT_DATE THEN 'Đã hết hạn'
        WHEN sp."HanSuDung" <= CURRENT_DATE + INTERVAL '7 days' THEN 'Sắp hết hạn'
        ELSE 'Còn hạn'
    END AS "TinhTrangHSD"
FROM "SanPham" sp
JOIN "DanhMuc" dm ON sp."MaDM" = dm."MaDM"
WHERE sp."HanSuDung" IS NOT NULL
  AND sp."HanSuDung" <= CURRENT_DATE + INTERVAL '7 days'
ORDER BY sp."HanSuDung" ASC;

CREATE OR REPLACE VIEW "vw_ThongKeDoanhThuTheoNgay" AS
SELECT
    DATE("NgayDat") AS "Ngay",
    COUNT("MaDH") AS "SoDonHang",
    COALESCE(SUM("TongThanhToan"), 0) AS "DoanhThu"
FROM "DonHang"
WHERE "TrangThaiDonHang" = 'Hoàn thành'
GROUP BY DATE("NgayDat")
ORDER BY "Ngay" DESC;
