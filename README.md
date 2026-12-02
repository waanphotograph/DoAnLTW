# FreshMart – Hệ thống Siêu thị Thực phẩm Trực tuyến (Đồ án Lập trình Web)

> **Lưu ý phạm vi hiện tại:** Dự án đang trong quá trình nâng cấp từ phiên bản cơ bản lên kiến trúc phân lớp hoàn chỉnh. Các tính năng đang phát triển.

## 1. Mục tiêu đề tài
Xây dựng website thương mại điện tử bán thực phẩm tươi sạch (**FreshMart**) sử dụng **ASP.NET Core MVC (.NET 8)** kết hợp **PostgreSQL**, đáp ứng đầy đủ luồng nghiệp vụ giữa Khách hàng và Quản trị viên (Admin), áp dụng kết hợp **ADO.NET** và **Entity Framework Core**, bảo mật phân quyền và tối ưu hiệu năng.

---

## 2. Kiến trúc tổng quan & Công nghệ
* **Backend:** ASP.NET Core MVC (.NET 8)
* **Data Access:**
  * **Entity Framework Core (`Npgsql`)**: Nghiệp vụ giao dịch, giỏ hàng/đặt hàng, quản lý tài khoản, CRUD Admin.
  * **ADO.NET (`NpgsqlConnection`, `NpgsqlCommand`, `DataTable`)**: *(Đang bổ sung)* Thống kê doanh thu, tra cứu & chi tiết sản phẩm liên quan.
* **Database:** PostgreSQL (Render Cloud / Local PostgreSQL)
* **Frontend:** Razor Views, Bootstrap 5, jQuery Validation, Custom CSS (`user.css`, `Style.css`)
* **Tài liệu kiến trúc chi tiết:** Xem thêm tại [ARCHITECTURE.md](./ARCHITECTURE.md) *(sẽ bổ sung ở Sprint 2)*.

---

## 3. Cấu trúc thư mục
```text
DoAnLTW/
├── Areas/
│   └── Admin/              # Phân hệ quản trị (Danh mục, Sản phẩm, Đơn hàng, Khuyến mãi, Thống kê)
├── Controllers/            # Controller phía Khách hàng (Home, Cart, Account)
├── Data/                   # ApplicationDbContext (EF Core) & ADO.NET Helper
├── Migrations/             # EF Core Migrations cho PostgreSQL
├── Models/                 # Entities (Account, Category, Product, Order, OrderDetail)
├── Services/               # (Đang chuẩn hóa) Tầng xử lý nghiệp vụ (I*Service)
├── ViewModels/             # (Đang chuẩn hóa) DTO / ViewModel cho từng màn hình
├── Views/
│   └── Shared/Components/  # (Đang bổ sung) ViewComponents độc lập
├── wwwroot/                # Tài nguyên tĩnh (CSS, JS, hình ảnh)
├── appsettings.json        # Cấu hình chuỗi kết nối & logging
├── schema_v2.sql           # Cấu trúc Database hoàn chỉnh (14 bảng Tiếng Việt, hỗ trợ HSD, Nhập/Xuất, Gmail)
├── doan_db.sql             # Dữ liệu mẫu đầy đủ cho Database v2
└── db.sql                  # Script seed dữ liệu mẫu phiên bản cũ
```

---

## 4. Hướng dẫn cài đặt & Chạy Local
### Yêu cầu môi trường
* [.NET 8 SDK](https://dotnet.microsoft.com/)
* PostgreSQL (Local hoặc Render Cloud)

### Các bước chạy
1. Clone repository:
   ```bash
   git clone https://github.com/waanphotograph/DoAnLTW.git
   cd DoAnLTW
   ```
2. Kiểm tra chuỗi kết nối PostgreSQL trong `DoAnLTW/appsettings.json` (hoặc cấu hình trong `appsettings.Development.json` nếu chạy DB local riêng).
3. Khởi tạo/cập nhật Database & chạy ứng dụng:
   ```bash
   cd DoAnLTW
   dotnet run
   ```
   *(Với Database phiên bản v2 hoàn chỉnh, chạy lần lượt `schema_v2.sql` và `doan_db.sql` trên PostgreSQL trước khi tích hợp vào Models).*

---

## 5. Phân quyền & Tài khoản kiểm thử (Test Accounts)
| Vai trò | Quyền hạn chính | Tài khoản test *(Cập nhật sau khi seed Auth)* |
| :--- | :--- | :--- |
| **Admin** | Quản lý Danh mục, Sản phẩm, Đơn hàng, Khuyến mãi, Thống kê doanh thu | `admin` / `*(Điền sau khi hash password)*` |
| **User** | Xem sản phẩm, tìm kiếm, giỏ hàng, đặt hàng, xem lịch sử đơn | `user1` / `*(Điền sau khi hash password)*` |

---

## 6. Kết quả đo lường hiệu năng *(Cập nhật ở Sprint 2–3)*
* **Index Database:** *(Chưa bổ sung — dự kiến đánh index cho `Products.CategoryId`, `Products.ProductName`, `Orders.Status`, `Orders.OrderDate`)*
* **Caching:** *(Dự kiến dùng `IMemoryCache` cho Danh mục sản phẩm)*
* **Thời gian phản hồi trang (Chrome DevTools Network):** *(Sẽ đính kèm bảng số liệu & ảnh chụp)*

---

## 7. Ảnh chụp màn hình minh họa
*(Chụp và chèn ảnh các luồng chính sau khi hoàn thiện UI)*

---

## 8. Phạm vi chưa thực hiện / Lỗi đã biết (Out of Scope & Known Issues)
* **Known Issues (đang khắc phục ở Sprint 1–2):**
  * Trang chủ (`Index.cshtml`) và Chi tiết (`Detail.cshtml`) hiện đang dùng dữ liệu JS mẫu (`user.js`), đang chuyển sang dữ liệu thật từ PostgreSQL.
  * Hệ thống phân quyền Cookie Auth + `[Authorize(Roles = "Admin")]` và mã hóa mật khẩu BCrypt đang được triển khai.
  * Chức năng Khuyến mãi và Thống kê doanh thu đang được xây dựng.
* **Out of Scope:** Thanh toán thẻ quốc tế thật (chỉ dùng COD / mô phỏng chuyển khoản hoặc Sandbox nếu kịp).

---

## 9. Ghi chú nguồn tham khảo (Credits)
* Giao diện khung mẫu Bootstrap 5: [getbootstrap.com](https://getbootstrap.com/)
* Ảnh minh họa sản phẩm seed ban đầu trong `db.sql`: [Unsplash](https://unsplash.com/)
* Các đoạn mã tham khảo từ tài liệu chính thức của Microsoft ASP.NET Core & công cụ hỗ trợ lập trình đều được kiểm tra, chỉnh sửa và ghi chú rõ trong source code.
