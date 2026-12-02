-- ============================================================================
-- DỮ LIỆU MẪU CHUẨN CHO FRESHMART (POSTGRESQL)
-- Chạy sau schema_v2.sql
-- ============================================================================

-- 1. TÀI KHOẢN MẪU (Mật khẩu gốc tài khoản thường: 123456 - đã hash BCrypt)
INSERT INTO "TaiKhoan" ("TenDangNhap", "MatKhauHash", "GoogleId", "Email", "HoTen", "SoDienThoai", "DiaChi", "VaiTro")
VALUES
('admin',                      '$2a$11$rBnK7zW8mQvX2eP9kL4J8uE5Z3Y6wX1cV7bN9mQ2wE4rT6yU8iO0a', NULL,                  'admin@freshmart.vn',        'Quản Trị Viên',    '0909000111', '140 Lê Trọng Tấn, Tân Phú, TP.HCM', 'Admin'),
('nhanvien',                   '$2a$11$rBnK7zW8mQvX2eP9kL4J8uE5Z3Y6wX1cV7bN9mQ2wE4rT6yU8iO0a', NULL,                  'kho@freshmart.vn',          'Nguyễn Minh Kho',  '0909000222', '140 Lê Trọng Tấn, Tân Phú, TP.HCM', 'NhanVien'),
('lananh.freshmart@gmail.com', '$2a$11$rBnK7zW8mQvX2eP9kL4J8uE5Z3Y6wX1cV7bN9mQ2wE4rT6yU8iO0a', 'google-sub-1000001',  'lananh.freshmart@gmail.com','Trần Thị Lan Anh', '0912345678', '25 Nguyễn Huệ, Quận 1, TP.HCM',      'User'),
('hoangnam.dev@gmail.com',     NULL,                                                           'google-sub-1000002',  'hoangnam.dev@gmail.com',    'Lê Hoàng Nam',     '0987654321', '88 Cộng Hòa, Tân Bình, TP.HCM',      'User');

-- 2. DANH MỤC 2 CẤP (Cấp 1: Cha, Cấp 2: Con)
INSERT INTO "DanhMuc" ("MaDM", "TenDanhMuc", "MoTa", "MaDanhMucCha", "ThuTuHienThi") VALUES
(1, 'Rau củ & Trái cây',   'Nông sản tươi sạch mỗi ngày', NULL, 1),
(2, 'Thịt, Cá & Trứng',    'Thực phẩm tươi sống chọn lọc', NULL, 2),
(3, 'Sữa & Chế phẩm sữa',  'Sữa tươi, sữa chua, phô mai các loại', NULL, 3),
(4, 'Bánh kẹo & Đồ uống',  'Thực phẩm đóng gói, đồ ăn vặt và giải khát', NULL, 4),
-- Danh mục con (Cấp 2)
(5, 'Rau xanh & Củ quả',   'Rau xanh tươi, củ quả các loại', 1, 1),
(6, 'Trái cây các loại',   'Trái cây trong nước và nhập khẩu', 1, 2),
(7, 'Thịt heo & Thịt bò',  'Thịt heo, thịt bò tươi ngon chọn lọc', 2, 1),
(8, 'Thịt gà & Hải sản',   'Ức gà, tôm cá tươi sống', 2, 2),
(9, 'Sữa tươi & Sữa chua', 'Sữa tiệt trùng, sữa chua các loại', 3, 1),
(10,'Bánh quy & Snack',    'Bánh quy bơ, snack các loại', 4, 1),
(11,'Nước ép & Trà',       'Nước trái cây, trà đóng chai', 4, 2);

SELECT setval(pg_get_serial_sequence('"DanhMuc"', 'MaDM'), (SELECT MAX("MaDM") FROM "DanhMuc"));

-- 3. NHÀ CUNG CẤP
INSERT INTO "NhaCungCap" ("MaNCC", "TenNCC", "SoDienThoai", "Email", "DiaChi") VALUES
(1, 'Nông Trại Xanh',           '02633888999', 'sales@nongtraixanh.vn', 'Lâm Đồng'),
(2, 'CP Foods Việt Nam',        '02839998888', 'contact@cpfoods.vn',    'Đồng Nai'),
(3, 'Vinamilk Phân Phối',       '1900545499',  'b2b@vinamilk.com.vn',   'Quận 7, TP.HCM'),
(4, 'Nhập Khẩu Thực Phẩm Á Âu', '02837776666', 'import@aaufood.vn',     'Bình Thạnh, TP.HCM');

SELECT setval(pg_get_serial_sequence('"NhaCungCap"', 'MaNCC'), (SELECT MAX("MaNCC") FROM "NhaCungCap"));

-- 4. SẢN PHẨM (Ngày sản xuất, Hạn sử dụng, Ngày nhập/xuất rõ ràng)
INSERT INTO "SanPham" (
    "MaSP", "TenSanPham", "MaDM", "DonViTinh", "GiaNhap", "GiaBan", "MoTa",
    "AnhSanPham", "SoLuongTon", "NgaySanXuat", "HanSuDung", "NgayNhapGanNhat", "NgayXuatGanNhat",
    "TrangThai"
) VALUES
(1, 'Cải thìa xanh 500g', 5, 'Gói 500g', 12000, 18000,
 'Rau xanh tươi chọn lọc mỗi ngày;Giòn ngọt tự nhiên, thích hợp xào hoặc nấu canh',
 'https://images.unsplash.com/photo-1576045057995-568f588f82fb?w=600', 45,
 '2026-11-30', '2026-12-06', '2026-12-01 07:30:00', '2026-12-02 10:15:00',
 'Đang bán'), -- Sắp hết hạn (còn 4 ngày)

(2, 'Cà chua bi 500g', 5, 'Hộp 500g', 18000, 25000,
 'Cà chua bi chín mọng đỏ đều;Giàu Vitamin C, thích hợp ăn sống hoặc làm salad',
 'https://images.unsplash.com/photo-1546470427-e26264be0b0d?w=600', 38,
 '2026-12-01', '2026-12-08', '2026-12-01 07:30:00', '2026-12-02 11:00:00',
 'Đang bán'), -- Sắp hết hạn (còn 6 ngày)

(3, 'Xà lách Romaine 300g', 5, 'Túi 300g', 14000, 22000,
 'Lá giòn mát, giữ độ tươi khi bảo quản lạnh;Dùng cho món salad hoặc cuốn',
 'https://images.unsplash.com/photo-1622206151226-18ca2c9ab4a1?w=600', 30,
 '2026-11-26', '2026-12-01', '2026-11-27 08:00:00', '2026-11-30 15:00:00',
 'Tạm ngừng'), -- Đã hết hạn ngày 01/12 (test cảnh báo Admin)

(4, 'Táo Envy New Zealand 1kg', 6, 'Túi 1kg', 105000, 135000,
 'Táo Envy nhập khẩu;Vỏ đỏ sọc vàng, thịt giòn ngọt thơm dịu',
 'https://images.unsplash.com/photo-1560806887-1e4cd0b6cbd6?w=600', 50,
 '2026-11-25', '2026-12-28', '2026-11-28 09:00:00', '2026-12-02 14:20:00',
 'Đang bán'),

(5, 'Cam sành Vĩnh Long 1kg', 6, 'Túi 1kg', 22000, 32000,
 'Cam sành mọng nước ngọt thanh;Bổ sung Vitamin C tự nhiên',
 'https://images.unsplash.com/photo-1582979512210-99b6a53386f9?w=600', 60,
 '2026-11-29', '2026-12-14', '2026-11-30 08:30:00', NULL,
 'Đang bán'),

(6, 'Thịt ba rọi heo 500g', 7, 'Khay 500g', 58000, 75000,
 'Thịt ba rọi tỷ lệ nạc mỡ hài hòa;Thích hợp kho tiêu, luộc hoặc nướng',
 'https://images.unsplash.com/photo-1607623814075-e51df1bdc82f?w=600', 25,
 '2026-12-02', '2026-12-05', '2026-12-02 06:00:00', '2026-12-02 15:30:00',
 'Đang bán'), -- Sắp hết hạn (thịt tươi 3 ngày)

(7, 'Thịt bò thăn cắt lát 400g', 7, 'Khay 400g', 105000, 135000,
 'Thịt bò thăn mềm ngọt;Thái lát sẵn vừa ăn cho món xào hoặc áp chảo',
 'https://images.unsplash.com/photo-1588168333986-5078d3ae3976?w=600', 18,
 '2026-12-02', '2026-12-06', '2026-12-02 06:00:00', '2026-12-02 16:00:00',
 'Đang bán'),

(8, 'Ức gà phi lê 500g', 8, 'Khay 500g', 36000, 48000,
 'Ức gà không xương ít béo giàu đạm;Phù hợp thực đơn eat clean',
 'https://images.unsplash.com/photo-1604503468506-a8da13d82791?w=600', 40,
 '2026-12-02', '2026-12-05', '2026-12-02 06:00:00', NULL,
 'Đang bán'),

(9, 'Sữa tươi tiệt trùng ít đường 1L', 9, 'Hộp 1L', 27000, 34000,
 '100% sữa bò tươi nguyên chất;Bổ sung Canxi và Vitamin D3',
 'https://images.unsplash.com/photo-1563636619-e9143da7973b?w=600', 80,
 '2026-11-01', '2027-05-01', '2026-11-20 10:00:00', '2026-12-02 09:00:00',
 'Đang bán'),

(10,'Sữa chua uống men sống lốc 5 chai', 9, 'Lốc 5x65ml', 21000, 28000,
 'Hỗ trợ tiêu hóa;Hương vị chua ngọt dễ uống',
 'https://images.unsplash.com/photo-1488477181946-6428a0291777?w=600', 70,
 '2026-11-20', '2026-12-25', '2026-11-25 14:00:00', NULL,
 'Đang bán'),

(11,'Bánh quy bơ Danisa 454g', 10, 'Hộp 454g', 92000, 115000,
 'Bánh quy bơ thơm béo;Thích hợp dùng trà chiều hoặc làm quà tặng',
 'https://images.unsplash.com/photo-1558961363-fa8fdf82db35?w=600', 22,
 '2026-10-01', '2027-10-01', '2026-11-15 11:00:00', NULL,
 'Đang bán'),

(12,'Snack khoai tây vị tự nhiên 160g', 10, 'Lon 160g', 23000, 32000,
 'Khoai tây lát mỏng giòn rụm;Đậm đà hương vị khoai tây tự nhiên',
 'https://images.unsplash.com/photo-1566478989037-eec170784d0b?w=600', 65,
 '2026-11-10', '2027-05-10', '2026-11-22 15:00:00', NULL,
 'Đang bán'),

(13,'Nước cam ép nguyên chất 1L', 11, 'Chai 1L', 33000, 45000,
 'Ép từ cam tươi chọn lọc;Giải nhiệt sảng khoái',
 'https://images.unsplash.com/photo-1621506289937-a8e4df240d0b?w=600', 55,
 '2026-11-15', '2027-03-15', '2026-11-24 09:30:00', NULL,
 'Đang bán');

SELECT setval(pg_get_serial_sequence('"SanPham"', 'MaSP'), (SELECT MAX("MaSP") FROM "SanPham"));

-- 5. ẢNH PHỤ SẢN PHẨM
INSERT INTO "HinhAnhSanPham" ("MaSP", "DuongDanAnh") VALUES
(1, 'https://images.unsplash.com/photo-1540420773420-3366772f4999?w=600'),
(4, 'https://images.unsplash.com/photo-1570913149827-d2ac84ab3f9a?w=600'),
(6, 'https://images.unsplash.com/photo-1544025162-d76694265947?w=600');

-- 6. PHIẾU NHẬP KHO & CHI TIẾT NHẬP KHO
INSERT INTO "PhieuNhapKho" ("MaPhieuNhap", "MaNCC", "MaNguoiNhap", "NgayNhap", "TongTienNhap", "GhiChu") VALUES
(1, 1, 2, '2026-12-01 07:30:00', 1320000, 'Nhập rau củ tươi đầu ngày'),
(2, 2, 2, '2026-12-02 06:00:00', 3840000, 'Nhập thịt tươi CP Foods');

SELECT setval(pg_get_serial_sequence('"PhieuNhapKho"', 'MaPhieuNhap'), (SELECT MAX("MaPhieuNhap") FROM "PhieuNhapKho"));

INSERT INTO "ChiTietPhieuNhap" ("MaPhieuNhap", "MaSP", "SoLuongNhap", "DonGiaNhap", "NgaySanXuat", "HanSuDung") VALUES
(1, 1, 50, 12000,  '2026-11-30', '2026-12-06'),
(1, 2, 40, 18000,  '2026-12-01', '2026-12-08'),
(2, 6, 30, 58000,  '2026-12-02', '2026-12-05'),
(2, 7, 20, 105000, '2026-12-02', '2026-12-06');

-- 7. PHIẾU XUẤT KHO & CHI TIẾT XUẤT KHO (Xuất cho đại lý nhỏ lẻ & xuất hủy hết hạn)
INSERT INTO "PhieuXuatKho" ("MaPhieuXuat", "LoaiXuat", "TenDaiLy", "SdtLienHe", "MaNguoiXuat", "NgayXuat", "TongTienXuat", "GhiChu") VALUES
(1, 'Xuất đại lý',     'Tạp hóa Cô Ba (Q. Tân Phú)', '0903111222', 2, '2026-12-02 10:15:00', 980000, 'Xuất sỉ rau củ và sữa cho đại lý'),
(2, 'Xuất hủy hết hạn', NULL,                         NULL,         2, '2026-12-02 17:00:00', 0,      'Xuất hủy 5 túi xà lách hết hạn');

SELECT setval(pg_get_serial_sequence('"PhieuXuatKho"', 'MaPhieuXuat'), (SELECT MAX("MaPhieuXuat") FROM "PhieuXuatKho"));

INSERT INTO "ChiTietPhieuXuat" ("MaPhieuXuat", "MaSP", "SoLuongXuat", "DonGiaXuat") VALUES
(1, 1, 10, 15000),
(1, 9, 25, 30000),
(1, 2, 4,  20000),
(2, 3, 5,  0);

-- 8. MÃ KHUYẾN MÃI (VOUCHER)
INSERT INTO "KhuyenMai" ("MaKM", "MaCode", "TenChuongTrinh", "PhanTramGiam", "GiamToiDa", "DonToiThieu", "SoLuongConLai", "NgayBatDau", "NgayKetThuc") VALUES
(1, 'FRESH10',    'Giảm 10% đơn hàng đầu tiên',     10, 30000, 100000, 100, '2026-11-20 00:00:00', '2026-12-31 23:59:59'),
(2, 'TUOISONG20', 'Ưu đãi thực phẩm tươi sống 20%', 20, 50000, 250000, 50,  '2026-11-25 00:00:00', '2026-12-20 23:59:59'),
(3, 'HETHAN01',   'Mã đã hết hạn (dùng để test)',   15, 20000, 50000,  10,  '2026-11-01 00:00:00', '2026-11-30 23:59:59');

SELECT setval(pg_get_serial_sequence('"KhuyenMai"', 'MaKM'), (SELECT MAX("MaKM") FROM "KhuyenMai"));

-- 9. ĐƠN HÀNG & CHI TIẾT ĐƠN HÀNG MẪU
INSERT INTO "DonHang" (
    "MaDH", "MaTK", "MaKM", "NgayDat", "TamTinh", "TienGiam", "PhiVanChuyen", "TongThanhToan",
    "PhuongThucThanhToan", "TrangThaiThanhToan", "TrangThaiDonHang", "TenNguoiNhan", "SdtNguoiNhan", "DiaChiGiaoHang", "GhiChu"
) VALUES
(1, 3, 1,    '2026-11-29 14:20:00', 216000, 21600, 0,     194400, 'VNPAY', 'Đã thanh toán',   'Hoàn thành', 'Trần Thị Lan Anh', '0912345678', '25 Nguyễn Huệ, Q1, TP.HCM',     'Giao giờ hành chính'),
(2, 4, NULL, '2026-12-01 16:45:00', 285000, 0,     15000, 300000, 'COD',   'Đã thanh toán',   'Hoàn thành', 'Lê Hoàng Nam',     '0987654321', '88 Cộng Hòa, Tân Bình, TP.HCM', NULL),
(3, 3, NULL, '2026-12-02 15:10:00', 135000, 0,     15000, 150000, 'COD',   'Chưa thanh toán', 'Chờ duyệt',  'Trần Thị Lan Anh', '0912345678', '25 Nguyễn Huệ, Q1, TP.HCM',     'Gọi trước khi giao');

SELECT setval(pg_get_serial_sequence('"DonHang"', 'MaDH'), (SELECT MAX("MaDH") FROM "DonHang"));

INSERT INTO "ChiTietDonHang" ("MaDH", "MaSP", "SoLuong", "DonGiaBan") VALUES
(1, 1, 2, 18000),
(1, 4, 1, 135000),
(1, 13, 1, 45000),
(2, 6, 2, 75000),
(2, 7, 1, 135000),
(3, 4, 1, 135000);

-- 10. ĐÁNH GIÁ SẢN PHẨM
INSERT INTO "DanhGia" ("MaSP", "MaTK", "SoSao", "NoiDung", "NgayDanhGia") VALUES
(1, 3, 5, 'Rau rất tươi xanh, đóng gói sạch sẽ, giao nhanh!', '2026-11-30 10:00:00'),
(4, 3, 5, 'Táo Envy giòn ngọt đúng chuẩn, sẽ ủng hộ tiếp.',   '2026-11-30 10:05:00'),
(6, 4, 4, 'Thịt ba rọi tươi ngon, tỷ lệ nạc mỡ vừa đẹp.',      '2026-12-02 09:15:00');
