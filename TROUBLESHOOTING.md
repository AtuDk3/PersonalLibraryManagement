# 🔧 Troubleshooting Guide

Hướng dẫn khắc phục các lỗi thường gặp khi chạy Personal Library Management System.

## 🚨 Lỗi JSON Deserialization

### Lỗi: "The JSON value could not be converted to System.Collections.Generic.List`1[System.String]"

**Nguyên nhân:** API trả về `null` cho trường `errors` nhưng client expect `List<string>`.

**Giải pháp:** ✅ Đã được fix trong code
- Sử dụng `SafeDeserialize` method để xử lý JSON deserialization an toàn
- Thêm try-catch cho JsonException
- Sử dụng `DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull`

## 🔌 Lỗi Kết nối API

### Lỗi: "Failed to connect to localhost port 7175"

**Nguyên nhân:** API không chạy hoặc chạy trên port khác.

**Giải pháp:**
1. Kiểm tra API có đang chạy không:
   ```bash
   cd PersonalLibraryManagement.API
   dotnet run
   ```

2. Kiểm tra port trong `launchSettings.json`:
   ```json
   "applicationUrl": "https://localhost:7175;http://localhost:5024"
   ```

3. Cập nhật API URL trong Web app `appsettings.json`:
   ```json
   "ApiSettings": {
     "BaseUrl": "https://localhost:7175"
   }
   ```

## 🔐 Lỗi Authentication

### Lỗi: "Authentication required. Please login."

**Nguyên nhân:** JWT token không hợp lệ hoặc hết hạn.

**Giải pháp:**
1. Sử dụng default admin credentials:
   - Email: `admin@library.com`
   - Password: `Admin123!`

2. Kiểm tra JWT settings trong API `appsettings.json`:
   ```json
   "JwtSettings": {
     "SecretKey": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
     "ExpiryInMinutes": 60
   }
   ```

## 🗄️ Lỗi Database

### Lỗi: "Cannot open database" hoặc "Login failed"

**Nguyên nhân:** SQL Server không chạy hoặc connection string sai.

**Giải pháp:**
1. Kiểm tra SQL Server LocalDB:
   ```bash
   sqllocaldb info
   sqllocaldb start MSSQLLOCALDB
   ```

2. Cập nhật connection string trong `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PersonalLibraryManagementDb;Trusted_Connection=true;MultipleActiveResultSets=true"
   }
   ```

3. Tạo database mới:
   ```bash
   cd PersonalLibraryManagement.API
   dotnet ef database update
   ```

## 🌐 Lỗi CORS

### Lỗi: "Access to fetch at 'https://localhost:7175' from origin 'https://localhost:7000' has been blocked by CORS policy"

**Nguyên nhân:** CORS không được cấu hình đúng.

**Giải pháp:** ✅ Đã được cấu hình trong API
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
```

## 📱 Lỗi Frontend

### Lỗi: "Failed to load resource" hoặc 404 errors

**Nguyên nhân:** Static files không được serve đúng cách.

**Giải pháp:**
1. Kiểm tra `wwwroot` folder có tồn tại không
2. Đảm bảo `app.UseStaticFiles()` được gọi trong `Program.cs`
3. Kiểm tra file paths trong HTML

### Lỗi: "ModelState is invalid"

**Nguyên nhân:** Form validation failed.

**Giải pháp:**
1. Kiểm tra validation attributes trong ViewModels
2. Đảm bảo form data được bind đúng cách
3. Kiểm tra client-side validation

## 🔄 Lỗi Build

### Lỗi: "Could not copy file... because it is being used by another process"

**Nguyên nhân:** Application đang chạy và lock file.

**Giải pháp:**
1. Stop tất cả running applications
2. Kill processes:
   ```bash
   taskkill /f /im PersonalLibraryManagement.API.exe
   taskkill /f /im PersonalLibraryManagement.Web.exe
   ```
3. Build lại:
   ```bash
   dotnet build
   ```

### Lỗi: "Package restore failed"

**Nguyên nhân:** NuGet packages bị corrupt hoặc network issues.

**Giải pháp:**
1. Clear NuGet cache:
   ```bash
   dotnet nuget locals all --clear
   ```
2. Restore packages:
   ```bash
   dotnet restore
   ```

## 🐛 Debug Tips

### 1. Enable Detailed Errors
Trong `Program.cs`, thêm:
```csharp
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
```

### 2. Check Logs
- API logs: Console output khi chạy `dotnet run`
- Web logs: Browser Developer Tools (F12)

### 3. Test API Directly
Sử dụng Swagger UI tại `https://localhost:7175` để test API endpoints.

### 4. Check Network Tab
Trong Browser Developer Tools, kiểm tra Network tab để xem API calls.

## 📋 Common Commands

### Start Applications
```bash
# Option 1: Use scripts
start-applications.bat
# hoặc
.\start-applications.ps1

# Option 2: Manual
# Terminal 1
cd PersonalLibraryManagement.API
dotnet run

# Terminal 2  
cd PersonalLibraryManagement.Web
dotnet run
```

### Test Applications
```bash
.\test-application.ps1
```

### Clean and Rebuild
```bash
dotnet clean
dotnet build
```

### Database Operations
```bash
# Create migration
dotnet ef migrations add InitialCreate

# Update database
dotnet ef database update

# Remove database
dotnet ef database drop
```

## 🆘 Still Having Issues?

1. **Check .NET Version:**
   ```bash
   dotnet --version
   ```
   Cần .NET 8.0 hoặc cao hơn.

2. **Check Ports:**
   ```bash
   netstat -an | findstr :7175
   netstat -an | findstr :7000
   ```

3. **Check Firewall:** Đảm bảo Windows Firewall không block ports.

4. **Restart Everything:**
   - Stop all applications
   - Restart Visual Studio/VS Code
   - Restart computer if needed

5. **Check Dependencies:**
   ```bash
   dotnet list package
   ```

## 📞 Support

Nếu vẫn gặp vấn đề, hãy:
1. Check error logs
2. Verify all prerequisites
3. Try clean rebuild
4. Check network connectivity
5. Verify file permissions

---

**Happy Debugging! 🐛➡️✅**
