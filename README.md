# Pastel Bookstore

Ứng dụng desktop quản lý nhà sách được xây dựng bằng **C# và .NET 8 Windows Forms**. Hệ thống sử dụng **SQL Server** để lưu trữ dữ liệu, hỗ trợ các nghiệp vụ bán hàng, kho, kế toán, chăm sóc khách hàng và quản lý.

## Công nghệ sử dụng

- .NET 8 Windows Forms (`net8.0-windows`)
- SQL Server và `Microsoft.Data.SqlClient`
- ClosedXML để xuất Excel
- QuestPDF để tạo PDF
- QRCoder để tạo mã QR

## Yêu cầu

- Windows 10/11
- .NET 8 SDK hoặc Visual Studio 2022 với workload **.NET desktop development**
- SQL Server Express (mặc định sử dụng instance `.\SQLEXPRESS`) và quyền tạo database
- SQL Server Management Studio (SSMS) nếu muốn quản lý database hoặc khởi tạo thủ công

## Cài đặt và chạy

1. Cài đặt, khởi động SQL Server Express.
2. Kiểm tra chuỗi kết nối trong `BookstoreManagementSystem\appsettings.json`. Cấu hình mặc định dùng Windows Authentication:

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=.\\SQLEXPRESS;Database=BookstoreDB;Trusted_Connection=True;TrustServerCertificate=True;"
     }
   }
   ```

   Nếu SQL Server của bạn dùng instance hoặc phương thức xác thực khác, hãy cập nhật chuỗi kết nối cho phù hợp. Tài khoản kết nối cần quyền tạo database lần đầu.

3. Mở `BookstoreManagementSystem.sln` bằng Visual Studio 2022, chờ NuGet restore hoàn tất, rồi nhấn **F5**.

   Hoặc chạy từ thư mục chứa solution bằng PowerShell:

   ```powershell
   dotnet restore .\BookstoreManagementSystem.sln
   dotnet build .\BookstoreManagementSystem.sln
   dotnet run --project .\BookstoreManagementSystem\BookstoreManagementSystem.csproj
   ```

Khi ứng dụng khởi động, hệ thống tự tạo database `BookstoreDB` nếu chưa có, sau đó khởi tạo cấu trúc, dữ liệu tham chiếu và dữ liệu mẫu. Nếu cần tạo database thủ công, có thể chạy `Database\BookstoreDB.sql` trong SSMS trước khi mở ứng dụng.

## Tài khoản mẫu

Các tài khoản sau được tạo cho dữ liệu mẫu khi khởi tạo database:

| Tên đăng nhập | Mật khẩu mặc định | Nhân viên mẫu | Vai trò |
| --- | --- | --- | --- |
| `admin` | `Book1234@` | Lê Duyên | Admin |
| `quanly` | `Book1234@` | Đăng | Quản lý cửa hàng |
| `nhanvien` | `Book1234@` | Dung | Nhân viên |
| `ketoan` | `Book1234@` | Long | Kế toán |
| `kho` | `Book1234@` | Hải | Nhân viên kho |
| `cskh` | `Book1234@` | Phong | Chăm sóc khách hàng |
`Book1234@`
> Đây là thông tin đăng nhập công khai dành riêng cho dữ liệu demo. Không dùng các tài khoản hoặc mật khẩu này cho môi trường thật; hãy thay thế hoặc vô hiệu hóa chúng trước khi sử dụng dữ liệu thực tế.

## Chức năng chính

- **Quản lý:** dashboard tổng hợp, sách và danh mục, nhân viên, tài khoản và phân quyền; theo dõi hoạt động bán hàng/kho/kế toán; báo cáo kinh doanh, tồn kho và nhật ký audit.
- **Bán hàng:** POS, tra cứu sách, lịch sử đơn hàng và hóa đơn.
- **Kho:** quản lý tồn kho, nhập/xuất, kiểm kê, sách sắp hết hàng và lịch sử nhập xuất.
- **Kế toán:** hóa đơn bán hàng, phiếu nhập, sổ thu/chi, công nợ, đối soát thanh toán và báo cáo doanh thu/chi phí/tài chính.
- **Chăm sóc khách hàng:** hồ sơ khách hàng, thẻ thành viên, lịch sử mua hàng và chăm sóc khách hàng.
- **Báo cáo và xuất dữ liệu:** hỗ trợ xuất Excel và PDF tại các chức năng tương ứng.

