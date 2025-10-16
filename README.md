# 📚 Personal Library Management System

Hệ thống quản lý thư viện cá nhân hoàn chỉnh được xây dựng với ASP.NET Core 8, bao gồm cả Web API và Razor Pages frontend.

## 🎯 Tổng quan dự án

Đây là một ứng dụng web full-stack cho phép người dùng quản lý bộ sưu tập sách cá nhân của họ. Hệ thống bao gồm:

- **Backend API**: ASP.NET Core Web API với Entity Framework Core
- **Frontend**: Razor Pages với Bootstrap 5
- **Database**: SQL Server với relationships
- **Authentication**: JWT Bearer tokens
- **Documentation**: Swagger/OpenAPI

## 🏗️ Kiến trúc hệ thống

```
PersonalLibraryManagementWebApplication/
├── PersonalLibraryManagement.API/          # Web API Backend
│   ├── Controllers/                        # API Controllers
│   ├── Models/                            # Entity Models
│   ├── DTOs/                              # Data Transfer Objects
│   ├── Repositories/                      # Data Access Layer
│   ├── Services/                          # Business Logic
│   ├── Middleware/                        # Custom Middleware
│   └── Data/                              # DbContext
├── PersonalLibraryManagement.Web/          # Razor Pages Frontend
│   ├── Pages/                             # Razor Pages
│   ├── Models/                            # ViewModels
│   ├── Services/                          # API Integration
│   └── wwwroot/                           # Static Files
└── PersonalLibraryManagementWebApplication.sln
```

## ✨ Tính năng chính

### 🔐 Authentication & Authorization
- JWT Bearer token authentication
- ASP.NET Core Identity
- Protected endpoints
- Admin user management

### 📖 Book Management
- CRUD operations cho books
- Search và filter functionality
- Pagination support
- ISBN validation
- Author relationships

### ✍️ Author Management
- CRUD operations cho authors
- Search by name
- Book count tracking
- Unique name validation

### 🎨 User Interface
- Responsive design với Bootstrap 5
- Modern UI/UX
- Real-time search
- Form validation
- Success/Error notifications

### 📊 API Features
- RESTful API design
- Comprehensive error handling
- Request/Response logging
- Swagger documentation
- Pagination và filtering

## 🚀 Cách chạy dự án

### Yêu cầu hệ thống
- .NET 8.0 SDK
- SQL Server 2019+ (hoặc SQL Server Express)
- Visual Studio 2022 hoặc VS Code
- PowerShell 5.1+

### 1. Clone repository
```bash
git clone <repository-url>
cd PersonalLibraryManagementWebApplication
```

### 2. Thiết lập Database
```bash
# Chạy script tự động setup database
.\setup-database.ps1

# Hoặc sử dụng batch file
.\setup-database.bat
```

Script sẽ tự động:
- Tạo database SQL Server
- Cài đặt Entity Framework tools
- Tạo migration và cập nhật schema
- Seed dữ liệu mẫu

### 3. Chạy API Backend
```bash
cd PersonalLibraryManagement.API
dotnet restore
dotnet run
```
API sẽ chạy tại: `https://localhost:7001`

### 4. Chạy Frontend
```bash
cd PersonalLibraryManagement.Web
dotnet restore
dotnet run
```
Frontend sẽ chạy tại: `https://localhost:7002`

### 5. Truy cập ứng dụng
- **API Documentation**: `https://localhost:7001` (Swagger UI)
- **Web Application**: `https://localhost:7002`

### 6. Kiểm tra Database
```bash
# Test kết nối database
.\test-database-connection.ps1
```

## 🔑 Default Credentials

**Admin Account:**
- Email: `admin@library.com`
- Password: `Admin123!`

## 📋 API Endpoints

### Authentication
- `POST /api/v1/auth/register` - Đăng ký user mới
- `POST /api/v1/auth/login` - Đăng nhập và lấy JWT token

### Books
- `GET /api/v1/books` - Lấy danh sách sách (có phân trang)
- `GET /api/v1/books/{id}` - Lấy sách theo ID
- `POST /api/v1/books` - Tạo sách mới
- `PUT /api/v1/books/{id}` - Cập nhật sách
- `DELETE /api/v1/books/{id}` - Xóa sách
- `GET /api/v1/books/filter` - Lọc sách theo tiêu chí
- `GET /api/v1/books/search` - Tìm kiếm sách
- `GET /api/v1/books/by-author/{authorId}` - Lấy sách theo tác giả

### Authors
- `GET /api/v1/authors` - Lấy danh sách tác giả (có phân trang)
- `GET /api/v1/authors/{id}` - Lấy tác giả theo ID
- `POST /api/v1/authors` - Tạo tác giả mới
- `PUT /api/v1/authors/{id}` - Cập nhật tác giả
- `DELETE /api/v1/authors/{id}` - Xóa tác giả
- `GET /api/v1/authors/search` - Tìm kiếm tác giả

## 🗄️ Database Schema

### Authors Table
- `Id` (int, PK) - Primary key
- `Name` (string, required, unique) - Tên tác giả
- `CreatedAt` (DateTime) - Ngày tạo
- `UpdatedAt` (DateTime) - Ngày cập nhật

### Books Table
- `Id` (int, PK) - Primary key
- `Title` (string, required) - Tên sách
- `ISBN` (string, optional, unique) - Mã ISBN
- `PublicationYear` (int, optional) - Năm xuất bản
- `AuthorId` (int, FK) - Foreign key đến Authors
- `CreatedAt` (DateTime) - Ngày tạo
- `UpdatedAt` (DateTime) - Ngày cập nhật

### Relationships
- **Many-to-One**: Books → Authors (Một tác giả có thể viết nhiều sách)

## 🛠️ Công nghệ sử dụng

### Backend
- **ASP.NET Core 8** - Web API framework
- **Entity Framework Core** - ORM
- **SQL Server** - Database
- **ASP.NET Core Identity** - Authentication
- **JWT Bearer** - Token authentication
- **Swagger/OpenAPI** - API documentation

### Frontend
- **ASP.NET Core Razor Pages** - Web framework
- **Bootstrap 5** - CSS framework
- **Font Awesome** - Icons
- **jQuery** - JavaScript library
- **HttpClient** - API communication

### Development Tools
- **Visual Studio 2022** - IDE
- **Postman** - API testing
- **SQL Server Management Studio** - Database management

## 📊 Sample Data

Hệ thống tự động seed dữ liệu mẫu phong phú:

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

## 🔧 Configuration

### API Settings (appsettings.json)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=PersonalLibraryManagementDb;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
  },
  "JwtSettings": {
    "SecretKey": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
    "Issuer": "PersonalLibraryManagementAPI",
    "Audience": "PersonalLibraryManagementAPIUsers",
    "ExpiryInMinutes": 60
  }
}
```

### Database Setup Scripts
- `setup-database.ps1` - Tự động setup database và migration
- `setup-database.bat` - Batch file cho Windows
- `reset-database.ps1` - Reset database về trạng thái ban đầu
- `test-database-connection.ps1` - Test kết nối database
- `test-filter-endpoint.ps1` - Test filter endpoint và serialization
- `run-and-test.ps1` - Chạy API và test tự động

### Web Settings (appsettings.json)
```json
{
  "ApiSettings": {
    "BaseUrl": "https://localhost:7175"
  }
}
```

## 🧪 Testing

### API Testing
1. Sử dụng Swagger UI tại `https://localhost:7175`
2. Đăng nhập với admin credentials
3. Test các endpoints với "Authorize" button

### Frontend Testing
1. Truy cập `https://localhost:7000`
2. Navigate qua các trang
3. Test CRUD operations
4. Test search và filter functionality

## 📈 Performance Features

- **Pagination** - Xử lý danh sách lớn hiệu quả
- **Caching** - Session-based caching
- **Async/Await** - Non-blocking operations
- **Connection Pooling** - Database optimization
- **Lazy Loading** - Entity Framework optimization

## 🔒 Security Features

- **JWT Authentication** - Secure token-based auth
- **Password Hashing** - ASP.NET Core Identity
- **HTTPS** - Encrypted communication
- **Input Validation** - Data validation
- **SQL Injection Protection** - Entity Framework
- **CORS Configuration** - Cross-origin security

## 🚀 Deployment

### Development
- Sử dụng LocalDB cho development
- Hot reload enabled
- Detailed error pages

### Production Considerations
- Thay đổi JWT SecretKey
- Sử dụng production database
- Enable HTTPS
- Configure proper CORS policies
- Set up logging
- Implement health checks

## 📝 Documentation

- **API Documentation**: Swagger UI
- **Code Documentation**: XML comments
- **README Files**: Detailed setup instructions
- **Inline Comments**: Code documentation

## 🤝 Contributing

1. Fork the repository
2. Create feature branch
3. Commit changes
4. Push to branch
5. Create Pull Request

## 📄 License

Dự án này được tạo cho mục đích giáo dục như một phần của bài tập Personal Library Management.

## 🎓 Learning Objectives

Dự án này giúp học:
- ASP.NET Core Web API development
- Entity Framework Core
- Authentication & Authorization
- Razor Pages
- Database relationships
- RESTful API design
- Frontend-Backend integration
- Modern web development practices

---

**Happy Coding! 🚀**
