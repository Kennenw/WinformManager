## BHX WinForms Demo

Ứng dụng desktop WinForms mô phỏng hệ thống quản lý cho một marketplace (BHX), sử dụng kiến trúc nhiều tầng với Entity Framework Core và Dependency Injection.

### Kiến trúc dự án

- **BHX.Repository**  
  - Chứa `CybersoftMarketplaceContext` (DbContext) và các entity như `User`, `Shop`, `Product`, `ProductVariant`, `VGetAllProductsDetail`, v.v.  
  - Kết nối tới SQL Server: cấu hình trong `Presentation/Program.cs`.

- **BHX.Services**  
  - **Auth**: `AuthServices` xử lý đăng nhập dựa trên bảng `Users`.  
  - **Product**: `ProductServices` + DTO `ProductItemResponse`, `PagedResponse<T>`, `PagingRequest` để lấy danh sách sản phẩm từ view `v_getAllProductsDetail` (có tìm kiếm, phân trang).  
  - **User**: `UserServices` + `UserItemResponse` để lấy danh sách user với tìm kiếm và phân trang.  
  - **Shop**: `ShopServices` + `ShopItemResponse`, `ShopDetailResponse` để lấy danh sách shop và chi tiết shop (bao gồm danh sách sản phẩm của shop).

- **BHX.Presentation (WinForms)**  
  - `Home`: form shell chính, chứa menu (`Hệ thống`, `Quản lý`, `Trợ giúp`) và `panelMain` để hiển thị các màn hình con.  
    - Sau khi đăng nhập thành công, `Home` dùng `ShowChild(...)` để nhúng form con (Products, Users, Shop) vào `panelMain`.  
    - Menu `Hệ thống → Đăng nhập` hiển thị lại UI đăng nhập ở giữa màn hình.  
    - Menu `Quản lý` mở các màn hình: sản phẩm, user, shop (có kiểm tra đã đăng nhập).  
  - **Products**: màn hình danh sách sản phẩm với:
    - Tìm kiếm theo tên, phân trang, nhập số trang.  
    - Hai chế độ xem: bảng (DataGridView) và thẻ (card) có ảnh.  
    - Double‑click dòng hoặc click card sẽ mở `ProductDetail`.  
  - **Users**: danh sách user tương tự Products (bảng + thẻ), xem chi tiết bằng `UserDetail`.  
  - **Shop**: danh sách shop tương tự Products (bảng + thẻ), click mở `ShopDetail`.  
  - **ShopDetail**: hiển thị thông tin shop (tên, chủ shop, mô tả, ảnh) và danh sách sản phẩm của shop trong DataGridView.

### Chạy dự án

1. Mở solution trong Visual Studio (hoặc mở thư mục bằng Cursor/VS Code và dùng `dotnet` CLI nếu có solution).  
2. Đảm bảo có kết nối được tới SQL Server được cấu hình trong:
   - `Presentation/Program.cs` (chuỗi kết nối `CybersoftMarketplaceContext`).  
3. Đặt project `BHX.Presentation` làm **Startup Project**.  
4. F5 để chạy.

### Luồng sử dụng chính

1. Mở ứng dụng, màn hình `Home` hiển thị UI đăng nhập ở giữa.  
2. Nhập `Username` và `Password` hợp lệ, nhấn **Đăng nhập**.  
3. Sau khi đăng nhập:
   - Màn hình sản phẩm hiển thị trong vùng nội dung.  
   - Dùng menu `Quản lý → Khách hàng` để xem danh sách user.  
   - Dùng menu `Quản lý → Sản phẩm` để trở lại danh sách sản phẩm.  
   - Dùng menu `Quản lý → Shop` để xem danh sách shop, double‑click hoặc click card để xem chi tiết shop và sản phẩm của shop.

### Ghi chú kỹ thuật

- Tất cả form danh sách (Products, Users, Shop) dùng cùng một pattern:
  - `PagingRequest` + `PagedResponse<T>` để phân trang.  
  - DataGridView cho chế độ bảng, FlowLayoutPanel + card cho chế độ hộp.  
  - Chống double‑click / bấm nhanh gây lỗi EF bằng cờ `_isLoading`.  
- Các màn hình chi tiết (ProductDetail, UserDetail, ShopDetail) nhận DTO qua constructor để tách UI khỏi entity EF. 

