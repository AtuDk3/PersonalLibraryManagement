# Personal Library Management - Razor Pages Frontend

Đây là phần frontend của ứng dụng Personal Library Management, được xây dựng bằng ASP.NET Core Razor Pages.

## Tính năng

### 🏠 **Trang chủ (Home)**
- Giao diện chào mừng với thông tin tổng quan
- Quick actions để truy cập nhanh các chức năng
- Navigation dễ dàng đến các phần khác

### 📚 **Quản lý Books**
- **Danh sách Books**: Hiển thị tất cả sách với phân trang
- **Tìm kiếm & Lọc**: 
  - Tìm kiếm theo tên sách
  - Lọc theo tác giả
  - Lọc theo năm xuất bản
- **Thêm sách mới**: Form tạo sách với validation
- **Chi tiết sách**: Xem thông tin chi tiết của từng cuốn sách
- **Chỉnh sửa & Xóa**: Cập nhật và xóa sách

### ✍️ **Quản lý Authors**
- **Danh sách Authors**: Hiển thị tất cả tác giả với phân trang
- **Tìm kiếm**: Tìm kiếm tác giả theo tên
- **Thêm tác giả mới**: Form tạo tác giả
- **Chi tiết tác giả**: Xem thông tin và danh sách sách của tác giả
- **Chỉnh sửa & Xóa**: Cập nhật và xóa tác giả

## Công nghệ sử dụng

- **ASP.NET Core 8** - Razor Pages
- **Bootstrap 5** - UI Framework
- **Font Awesome** - Icons
- **jQuery** - JavaScript interactions
- **HttpClient** - Gọi API

## Cấu trúc Project

```
PersonalLibraryManagement.Web/
├── Pages/
│   ├── Books/
│   │   ├── Index.cshtml          # Danh sách sách
│   │   ├── Create.cshtml         # Tạo sách mới
│   │   └── Details.cshtml        # Chi tiết sách
│   ├── Authors/
│   │   ├── Index.cshtml          # Danh sách tác giả
│   │   └── Create.cshtml         # Tạo tác giả mới
│   ├── Shared/
│   │   └── _Layout.cshtml        # Layout chính
│   └── Index.cshtml              # Trang chủ
├── Models/
│   ├── BookViewModel.cs          # Models cho Books
│   ├── AuthorViewModel.cs        # Models cho Authors
│   └── ApiResponse.cs            # Models cho API responses
├── Services/
│   ├── IApiService.cs            # Interface cho API service
│   └── ApiService.cs             # Service gọi API
└── wwwroot/                      # Static files
```

## Cách chạy

### 1. Đảm bảo API đang chạy
Trước tiên, hãy chạy API project:
```bash
cd PersonalLibraryManagement.API
dotnet run
```

### 2. Chạy Razor Pages project
```bash
cd PersonalLibraryManagement.Web
dotnet run
```

### 3. Truy cập ứng dụng
Mở browser và truy cập: `https://localhost:7000` (hoặc port được hiển thị trong console)

## Cấu hình

### API URL
Cập nhật URL của API trong `appsettings.json`:
```json
{
  "ApiSettings": {
    "BaseUrl": "https://localhost:7175"
  }
}
```

### Authentication
Hiện tại ứng dụng sử dụng hardcoded admin credentials:
- Email: `admin@library.com`
- Password: `Admin123!`

Trong ứng dụng thực tế, bạn nên:
- Implement proper login/logout
- Sử dụng session hoặc cookies để lưu token
- Thêm middleware xử lý authentication

## Giao diện người dùng

### 🎨 **Design Features**
- **Responsive Design**: Hoạt động tốt trên mọi thiết bị
- **Modern UI**: Sử dụng Bootstrap 5 với custom styling
- **Icons**: Font Awesome icons cho trải nghiệm tốt hơn
- **Alerts**: Success/Error messages với auto-dismiss
- **Loading States**: Visual feedback khi tải dữ liệu

### 📱 **User Experience**
- **Intuitive Navigation**: Menu rõ ràng, dễ sử dụng
- **Search & Filter**: Tìm kiếm và lọc dữ liệu nhanh chóng
- **Pagination**: Phân trang cho danh sách dài
- **Form Validation**: Client-side và server-side validation
- **Confirmation Dialogs**: Xác nhận trước khi xóa

## API Integration

### Service Layer
- `ApiService` class xử lý tất cả API calls
- Automatic token management
- Error handling và logging
- Support cho pagination

### Data Models
- ViewModels cho UI binding
- ApiResponse wrappers cho consistent responses
- Validation attributes cho form validation

## Tính năng nâng cao

### 🔍 **Search & Filter**
- Real-time search với debouncing
- Multiple filter criteria
- Clear filters functionality
- URL-based filter state

### 📄 **Pagination**
- Configurable page size
- Navigation controls
- Page number display
- Total count information

### ⚡ **Performance**
- Lazy loading của dữ liệu
- Efficient API calls
- Client-side caching
- Optimized queries

## Mở rộng

### Thêm tính năng mới
1. Tạo ViewModel mới trong `Models/`
2. Thêm methods trong `ApiService`
3. Tạo Razor Pages mới
4. Update navigation menu

### Customization
- Thay đổi theme trong `wwwroot/css/site.css`
- Cập nhật layout trong `Pages/Shared/_Layout.cshtml`
- Thêm JavaScript trong `wwwroot/js/site.js`

## Troubleshooting

### Lỗi thường gặp
1. **API không kết nối được**: Kiểm tra API URL trong appsettings.json
2. **Authentication failed**: Đảm bảo API đang chạy và credentials đúng
3. **Build errors**: Kiểm tra .NET 8 SDK và dependencies

### Debug
- Enable detailed errors trong Development mode
- Check browser console cho JavaScript errors
- Review server logs cho API call issues

## License

Dự án này được tạo cho mục đích giáo dục như một phần của bài tập Personal Library Management.
