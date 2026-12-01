# QuanAoShop – Website quản lý bán quần áo (ASP.NET Core MVC + ADO.NET)

Đồ án Lập trình Web: website bán quần áo gồm **trang khách hàng** và **trang quản trị**.
Công nghệ: ASP.NET Core MVC (.NET 8), ADO.NET (`Microsoft.Data.SqlClient`), SQL Server, Session.

## Chức năng

**Khách hàng**
- Trang chủ: sản phẩm mới về, sản phẩm bán chạy
- Danh sách sản phẩm: lọc theo danh mục, từ khóa, sắp xếp theo giá/tên
- Tìm kiếm theo tên / thương hiệu (form GET → `/Home/Search`)
- Chi tiết sản phẩm: chọn size, số lượng, sản phẩm cùng loại
- Giỏ hàng (lưu Session): thêm, đổi số lượng, xóa
- Đăng ký / đăng nhập / đăng xuất (mật khẩu băm PBKDF2)
- Đặt hàng (COD): kiểm tra giá & tồn kho từ CSDL, trừ kho trong một transaction
- Lịch sử đơn hàng, xem chi tiết, tự hủy đơn khi còn "Chờ xử lý"
- Trang liên hệ (form POST, trả kết quả qua ViewBag)

**Quản trị (`/Admin`, chỉ vai trò Admin)**
- Tổng quan: số sản phẩm, đơn, đơn chờ xử lý, khách hàng, doanh thu
- Sản phẩm: thêm / sửa / ẩn-hiện, upload ảnh (jpg, png, webp, gif ≤ 3 MB)
- Danh mục: thêm / sửa / xóa (không xóa được khi còn sản phẩm)
- Đơn hàng: lọc theo trạng thái, xem chi tiết, đổi trạng thái (hủy đơn sẽ hoàn lại tồn kho)

## Cài đặt & chạy

1. Mở SQL Server Management Studio, chạy lần lượt:
   - `Database/script_database.sql` (tạo CSDL `QuanAoShop` và các bảng)
   - `Database/data_database.sql` (dữ liệu mẫu: 6 danh mục, 12 sản phẩm)
2. Sửa chuỗi kết nối trong `appsettings.json` cho đúng máy của bạn, ví dụ:
   - `Server=.\\SQLEXPRESS;Database=QuanAoShop;Trusted_Connection=True;TrustServerCertificate=True;`
   - hoặc SQL Authentication: `Server=.;Database=QuanAoShop;User Id=sa;Password=...;TrustServerCertificate=True;`
3. Chạy:
   ```
   dotnet restore
   dotnet run
   ```
   rồi mở URL hiển thị trong terminal (vd: https://localhost:5001).

**Tài khoản admin** được tự tạo ở lần chạy đầu tiên:
`admin@quanaoshop.vn` / `Admin@123` (nên đổi sau khi nộp/triển khai).
Khách hàng tự đăng ký tại `/Account/Register`.

## Cấu trúc thư mục

```
Areas/
  KhachHang/   Trang bán hàng: Controllers (Home, SanPham, Cart, Account, Order) + Views + _Layout riêng (menu, tìm kiếm, giỏ hàng)
  Admin/       Khu quản trị: Controllers (Admin) + Views + _Layout riêng (thanh menu bên trái)
Models/        Entities.cs (DanhMuc, SanPham, TaiKhoan, DonHang, ChiTietDonHang, CartItem), ViewModels.cs
Services/      DanhMucService, SanPhamService, TaiKhoanService, DonHangService, CartService (ADO.NET)
Data/Db.cs     Hàm trợ giúp ADO.NET (mở kết nối, truy vấn có tham số)
Filters/       LoginRequired, AdminOnly
Helpers/       Fmt (định dạng tiền/ngày), PasswordHasher
Database/      script_database.sql, data_database.sql
wwwroot/       css (site.css cho khách hàng, admin.css cho quản trị), images/sanpham (ảnh minh họa SVG + ảnh upload)
```

## Sơ đồ CSDL

`DanhMuc (MaDanhMuc, TenDanhMuc)` 1—n `SanPham (MaSanPham, TenSanPham, ThuongHieu, GiaBan, AnhBia, MoTa, Sizes, SoLuongTon, Moi, Hien, MaDanhMuc, NgayTao)`

`TaiKhoan (MaTK, HoTen, Email, SDT, MatKhauHash, VaiTro)` 1—n `DonHang (MaDH, MaTK, NgayDat, TenNguoiNhan, SDT, DiaChi, GhiChu, TongTien, TrangThai)` 1—n `ChiTietDonHang (MaCT, MaDH, MaSanPham, Size, SoLuong, DonGia)`

## Ghi chú

- Ảnh sản phẩm mẫu là SVG minh họa; ảnh thật có thể upload ở trang quản trị.
- Tên sản phẩm/giá trong dữ liệu mẫu chỉ để minh họa.
- Nếu đề yêu cầu đặt tên solution theo quy ước (ví dụ `SoMay_HoTenSV_MaSoSV`), đổi tên thư mục và file `.csproj`/namespace tương ứng.

## Area và Layout

Project chia thành 2 Area, mỗi Area có Controllers, Views, `_ViewImports`, `_ViewStart` và `Shared/_Layout.cshtml` riêng:

- **KhachHang** (mặc định, đường dẫn `/`, `/SanPham`, `/Cart`, `/Order`, `/Account`): layout cửa hàng.
- **Admin** (đường dẫn `/Admin/...`): layout quản trị có sidebar. Controller gắn `[Area("Admin")]` và `[AdminOnly]`.

Muốn đổi sang template khác: thay phần khung (header, menu, footer, link CSS/JS) trong `_Layout.cshtml` của từng Area, giữ nguyên `@RenderBody()` và khối `TempData`; đặt file CSS/JS của template vào `wwwroot`. Route khai báo trong `Program.cs` (`MapAreaControllerRoute`). Link sang Area khác phải ghi `asp-area="..."`.
