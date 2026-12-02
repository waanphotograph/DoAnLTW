# Bảng phân công công việc nhóm (TASKS)

* **Nhóm trưởng: Trương Đỗ Minh Quân
* **Thành viên 2: Huỳnh Nhi
* **Thành viên 3: Võ Gia Ngọc
* **Thành viên 4: Nguyễn Anh Đức (Đã nghỉ)

| ID | Công việc | Người phụ trách | Nhánh Git | Trạng thái |

## Sprint 1: Hạ tầng, Giao diện nền & Database v2

| T1.1 | Thiết lập `main` + Branch Protection, hạ `.NET 8`, thiết kế `schema_v2.sql` & `doan_db.sql` | Minh Quân | `main` | `Done` |
| T1.2 | Thiết kế Layout Admin (`_Layout.cshtml`, `Style.css`), tìm kiếm & lọc nhanh Admin | Huỳnh Nhi | `main` | `Done` |
| T1.3 | Thiết kế Layout User (`_UserLayout.cshtml`, `user.css`), tính năng QR, GPS 15km & SĐT | Gia Ngọc | `main` | `Done` |

## Sprint 2: Chia đều phát triển Chức năng (ADO.NET + EF Core + Auth)
### Nhóm việc 1: Nhóm trưởng (Lõi DB, Bảo mật, Đơn hàng & Kho)
| ID | Công việc | Nhánh Git | Trạng thái |
| T2.1 | Cookie Authentication + BCrypt Hash Password + Google OAuth Login + `[Authorize(Roles="Admin,NhanVien")]` | `feature/auth-google` | `Todo` |
| T2.2 | Global Exception (`HomeController.Error`) + `ILogger` + Checkout Transaction (trừ kho, áp Voucher) | `feature/order-transaction` | `Todo` |
| T2.3 | Backend Quản lý Đơn hàng (duyệt/hủy hoàn kho) & Phiếu Nhập/Xuất kho (đại lý/hủy hết hạn) | `feature/warehouse-api` | `Todo` |

### Nhóm việc 2: Huỳnh Nhi (Phân hệ Admin + ADO.NET Thống kê)
| ID | Công việc | Nhánh Git | Trạng thái |
| T2.5 | Cập nhật Controller & View Admin Danh mục (hỗ trợ menu 2 cấp cha-con, chặn xóa khi còn SP) | `feature/admin-catalog` | `Todo` |
| T2.6 | Cập nhật Controller & View Admin Sản phẩm (upload GUID, thêm `radio` Trạng thái, nhập NSX/HSD) | `feature/admin-catalog` | `Todo` |
| T2.7 | Xây dựng CRUD Quản lý Khuyến mãi (Voucher) & Giao diện Phiếu Nhập/Xuất kho | `feature/admin-promo-kho` | `Todo` |
| T2.8 | Xây dựng **Dashboard Thống kê doanh thu & Cảnh báo hết hạn** (`Admin/Home`) bằng **ADO.NET** + Chart.js | `feature/admin-stats-ado` | `Todo` |

### Nhóm việc 3: Gia Ngọc (Phân hệ Khách hàng + ADO.NET Chi tiết + ViewComponents)
| ID | Công việc | Nhánh Git | Trạng thái |
| T2.9 | Bỏ mock JS `user.js`, nối Trang chủ & Danh sách SP thật từ DB + sửa hiển thị ảnh URL/Upload | `feature/client-catalog` | `Todo` |
| T2.10 | Xây dựng **Chi tiết sản phẩm (`Home/Detail`)** bằng **ADO.NET** (nhiều ảnh, `<ul>`, SP liên quan cùng loại/gần giá) | `feature/client-detail-ado` | `Todo` |
| T2.11 | Tạo 2 **ViewComponent** (`CategoryMenuViewComponent` menu 2 cấp + `CartSummaryViewComponent`) & PartialViews | `feature/client-components` | `Todo` |
| T2.12 | Nâng cấp Giỏ hàng (nút `+/-` gọi `UpdateQuantity`), giữ luồng GPS 15km + QR, thêm Lịch sử đơn hàng & Đánh giá | `feature/client-cart-orders` | `Todo` |

## Sprint 3: Tối ưu, Validation, Kiểm thử & Tài liệu (Chia đều 3 người)
| ID | Công việc | Nhánh Git | Trạng thái |
| T3.1 | `IMemoryCache` (Menu 2 cấp) + `.AsNoTracking()` + đo DevTools `< 500ms` + Project `DoAnLTW.Tests` |`feature/perf-tests` | `Todo` |
| T3.2 | Gắn Validation 2 lớp (`_ValidationScriptsPartial`) cho các form Admin + viết phần Admin trong Word |`feature/admin-validation` | `Todo` |
| T3.3 | Thêm breakpoint Tablet (`user.css`) + Validation form User + quay video demo & viết phần User trong Word |`feature/client-validation` | `Todo` |
| T3.4 | Hoàn thiện `ARCHITECTURE.md`, `README.md`, `TESTPLAN.md`, `MEETING_NOTES.md`, `PEER_REVIEW.md` |`docs/final-report` | `Todo` |
