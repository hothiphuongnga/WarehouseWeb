# 🏭 Hệ Thống Quản Lý Tồn Kho - Warehouse Management System

**NHÓM 11 - IE103 Cuối Kỳ**

Ứng dụng web ASP.NET Core để thực thi Stored Procedures và Functions của SQL Server - Giao diện đơn giản như W3Schools.

## 🚀 Tính năng

### Stored Procedures
- ✅ **sp_BanHang** - Tạo đơn bán hàng và trừ tồn kho
- ✅ **sp_HuyDonBan** - Hủy đơn bán và hoàn lại kho
- ✅ **sp_TaoDonMua** - Tạo đơn mua hàng từ nhà cung cấp
- ✅ **sp_DieuChinhKho** - Điều chỉnh tăng/giảm tồn kho
- ✅ **sp_ChuyenKho** - Chuyển hàng giữa các kho

### Functions
- 💰 **fn_TongTienDonBan** - Tính tổng tiền đơn bán
- 💵 **fn_TongTienDonMua** - Tính tổng tiền đơn mua
- 📦 **fn_KiemTraTonKho** - Kiểm tra số lượng tồn kho
- 📊 **fn_DoanhThuNgay** - Tính doanh thu theo ngày

## 📋 Yêu cầu hệ thống

- **.NET 8.0 SDK** trở lên
- **SQL Server** (LocalDB hoặc SQL Server Express)
- **Visual Studio Code** hoặc **Visual Studio 2022**

## 🛠️ Cài đặt

### 1. Tạo Database

Mở SQL Server Management Studio (SSMS) và chạy script SQL trong file `QUANLYTONKHO.sql` để:
- Tạo database `QUANLYTONKHO`
- Tạo các bảng
- Insert dữ liệu mẫu
- Tạo Stored Procedures, Functions, và Triggers

### 2. Cấu hình Connection String

Mở file `appsettings.json` và chỉnh sửa connection string phù hợp với SQL Server của bạn:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=QUANLYTONKHO;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

**Một số Connection String phổ biến:**

- **Windows Authentication (LocalDB):**
  ```
  Server=(localdb)\\mssqllocaldb;Database=QUANLYTONKHO;Trusted_Connection=True;
  ```

- **SQL Server Authentication:**
  ```
  Server=localhost;Database=QUANLYTONKHO;User Id=sa;Password=YourPassword;TrustServerCertificate=True;
  ```

- **SQL Server Express:**
  ```
  Server=localhost\\SQLEXPRESS;Database=QUANLYTONKHO;Trusted_Connection=True;TrustServerCertificate=True;
  ```

### 3. Restore Dependencies

```bash
cd WarehouseWeb
dotnet restore
```

### 4. Chạy ứng dụng

```bash
dotnet run
```

Hoặc sử dụng Visual Studio Code:
- Mở folder `WarehouseWeb`
- Nhấn `F5` để debug

Ứng dụng sẽ chạy tại: **https://localhost:5001** hoặc **http://localhost:5000**

## 📖 Hướng dẫn sử dụng

### Trang chủ
Chọn giữa **Stored Procedures** hoặc **Functions** để bắt đầu.

### Stored Procedures
1. Điền các thông tin bắt buộc vào form
2. Nhấn nút **▶ Thực Thi**
3. Xem kết quả hiển thị ở phía trên

**Ví dụ - sp_BanHang:**
- Mã Đơn Hàng: `S00011`
- Mã Khách Hàng: `KH001`
- Mã Kho: `WH0001`
- Mã Sản Phẩm: `SPX1000001`
- Số Lượng: `5`
- Giá Bán: `15000`

### Functions
1. Nhập tham số cần thiết
2. Nhấn **▶ Thực Thi**
3. Kết quả tính toán hiển thị ngay lập tức

**Ví dụ - fn_TongTienDonBan:**
- Mã Đơn Hàng: `S00001`
- Kết quả: `Tổng tiền đơn bán S00001: 120,000 VNĐ`

## 🗂️ Cấu trúc Project

```
WarehouseWeb/
├── Controllers/
│   ├── StoredProcedureController.cs   # Xử lý Stored Procedures
│   ├── FunctionController.cs           # Xử lý Functions
│   └── HomeController.cs               # Trang chủ
├── Models/
│   ├── StoredProcedureModels.cs        # Models cho SP
│   └── FunctionModels.cs               # Models cho Functions
├── Services/
│   └── DatabaseService.cs              # Service kết nối SQL Server
├── Views/
│   ├── StoredProcedure/
│   │   └── Index.cshtml                # Giao diện SP
│   ├── Function/
│   │   └── Index.cshtml                # Giao diện Functions
│   ├── Home/
│   │   └── Index.cshtml                # Trang chủ
│   └── Shared/
│       └── _Layout.cshtml              # Layout chung
├── wwwroot/                            # Static files
├── appsettings.json                    # Configuration
└── Program.cs                          # Entry point
```

## 🎨 Công nghệ sử dụng

- **Backend:** ASP.NET Core 8.0 MVC
- **Database:** SQL Server
- **ORM:** Dapper (Lightweight & Fast)
- **UI Framework:** Bootstrap 5
- **Icons:** Bootstrap Icons
- **Language:** C#, Razor Pages

## 🔧 Troubleshooting

### Lỗi kết nối SQL Server
- Kiểm tra SQL Server đã được start chưa
- Kiểm tra Connection String trong `appsettings.json`
- Đảm bảo database `QUANLYTONKHO` đã được tạo

### Lỗi "Cannot find stored procedure"
- Đảm bảo đã chạy đầy đủ script SQL
- Kiểm tra stored procedures đã được tạo: `SELECT * FROM sys.procedures`

### Port đã được sử dụng
- Thay đổi port trong `Properties/launchSettings.json`
- Hoặc dừng ứng dụng đang chạy trên port đó

## 👥 Thành viên nhóm

**NHÓM 11**
- Huỳnh Trần Đức Lập
- Hồ Thị Phương Nga
- [Thêm các thành viên khác]

## 📝 License

Project này được tạo cho mục đích học tập - IE103 Cuối Kỳ

---

**Chúc bạn sử dụng thành công! 🎉**
