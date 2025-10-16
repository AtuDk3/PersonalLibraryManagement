# Database Setup Guide

Hướng dẫn thiết lập cơ sở dữ liệu SQL Server cho ứng dụng Personal Library Management.

## Yêu cầu hệ thống

- SQL Server 2019 hoặc mới hơn (hoặc SQL Server Express)
- .NET 8.0 SDK
- PowerShell 5.1 hoặc mới hơn

## Cấu hình Connection String

Ứng dụng sử dụng hai database:
- **Production**: `PersonalLibraryManagementDb`
- **Development**: `PersonalLibraryManagementDb_Dev`

Connection strings được cấu hình trong:
- `PersonalLibraryManagement.API/appsettings.json` (Production)
- `PersonalLibraryManagement.API/appsettings.Development.json` (Development)

## Thiết lập Database

### Phương pháp 1: Sử dụng Script Tự động (Khuyến nghị)

1. **Chạy script setup database:**
   ```bash
   # Sử dụng PowerShell
   .\setup-database.ps1
   
   # Hoặc sử dụng Batch file
   .\setup-database.bat
   ```

2. **Script sẽ tự động:**
   - Kiểm tra kết nối SQL Server
   - Tạo database nếu chưa tồn tại
   - Cài đặt Entity Framework tools
   - Tạo migration đầu tiên
   - Cập nhật database schema

### Phương pháp 2: Thiết lập Thủ công

1. **Tạo database trong SQL Server:**
   ```sql
   CREATE DATABASE PersonalLibraryManagementDb;
   CREATE DATABASE PersonalLibraryManagementDb_Dev;
   ```

2. **Cài đặt Entity Framework tools:**
   ```bash
   dotnet tool install --global dotnet-ef --version 8.0.0
   ```

3. **Di chuyển đến thư mục API:**
   ```bash
   cd PersonalLibraryManagement.API
   ```

4. **Tạo migration:**
   ```bash
   dotnet ef migrations add InitialCreate
   ```

5. **Cập nhật database:**
   ```bash
   dotnet ef database update
   ```

## Seed Data

Khi ứng dụng khởi động lần đầu, database sẽ được tự động seed với dữ liệu mẫu:

### Authors (15 tác giả)
- J.K. Rowling
- George Orwell
- Harper Lee
- F. Scott Fitzgerald
- Jane Austen
- Mark Twain
- Charles Dickens
- Ernest Hemingway
- Virginia Woolf
- Toni Morrison
- Gabriel García Márquez
- Maya Angelou
- Chimamanda Ngozi Adichie
- Kazuo Ishiguro
- Margaret Atwood

### Books (35+ cuốn sách)
Mỗi tác giả có 2-3 cuốn sách nổi tiếng với thông tin đầy đủ (ISBN, năm xuất bản).

### Admin User
- **Email**: admin@library.com
- **Password**: Admin123!

## Reset Database

Nếu cần reset database về trạng thái ban đầu:

```bash
# Sử dụng PowerShell
.\reset-database.ps1

# Hoặc với force flag (không hỏi xác nhận)
.\reset-database.ps1 -Force
```

## Troubleshooting

### Lỗi kết nối SQL Server
- Đảm bảo SQL Server đang chạy
- Kiểm tra SQL Server Browser service
- Xác nhận Windows Authentication được bật

### Lỗi Entity Framework
- Kiểm tra .NET 8.0 SDK đã được cài đặt
- Chạy `dotnet restore` trong thư mục API
- Đảm bảo Entity Framework tools được cài đặt globally

### Lỗi Migration
- Xóa thư mục `Migrations` và tạo lại
- Kiểm tra connection string trong appsettings
- Đảm bảo database tồn tại và có quyền truy cập

## Cấu trúc Database

### Tables
- **AspNetUsers**: Users (Identity)
- **AspNetRoles**: Roles (Identity)
- **AspNetUserRoles**: User-Role mapping (Identity)
- **Authors**: Thông tin tác giả
- **Books**: Thông tin sách

### Relationships
- Books → Authors (Many-to-One)
- Users → Roles (Many-to-Many)

## Chạy Ứng dụng

Sau khi setup database thành công:

1. **Chạy API:**
   ```bash
   dotnet run --project PersonalLibraryManagement.API
   ```

2. **Chạy Web App:**
   ```bash
   dotnet run --project PersonalLibraryManagement.Web
   ```

3. **Truy cập:**
   - API: https://localhost:7001 (Swagger UI)
   - Web App: https://localhost:7002

Database sẽ được tự động seed khi API khởi động lần đầu.
