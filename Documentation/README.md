# 🎛️ UTOTraGop Admin Panel

## 📋 Tổng quan

Admin Panel của hệ thống UTOTraGop được xây dựng bằng ASP.NET MVC, cung cấp giao diện quản trị toàn diện cho hệ thống trả góp.

## 🏗️ Cấu trúc Project

### 📁 Controllers/
- **AccountController.cs** - Xử lý đăng nhập/đăng xuất admin
- **HomeController.cs** - Dashboard chính
- **ProductsController.cs** - Quản lý sản phẩm
- **OrdersController.cs** - Quản lý đơn hàng
- **MembersController.cs** - Quản lý thành viên
- **TransactionsController.cs** - Quản lý giao dịch
- **StatisticsController.cs** - Thống kê và báo cáo
- **NotificationController.cs** - Quản lý thông báo

### 📁 Views/
- **Dashboard/** - Giao diện dashboard và thống kê
- **Products/** - Giao diện quản lý sản phẩm
- **Orders/** - Giao diện quản lý đơn hàng
- **Members/** - Giao diện quản lý thành viên
- **Transactions/** - Giao diện quản lý giao dịch
- **Notifications/** - Giao diện quản lý thông báo
- **Shared/** - Layout và components chung

### 📁 Models/
- **ViewModels/** - Models cho Views
- **DTOs/** - Data Transfer Objects
- **Enums/** - Các enum định nghĩa

### 📁 Services/
- **AdminApiService.cs** - Service giao tiếp với Backend API

### 📁 Assets/
- **CSS/** - Stylesheets
- **JS/** - JavaScript files
- **Images/** - Hình ảnh và icons
- **Libraries/** - Thư viện bên thứ 3

## 🔧 Cấu hình

### API Connection
```xml
<appSettings>
  <add key="BackendApiUrl" value="https://52.206.202.113:2222/api" />
</appSettings>
```

### Database Connection
```xml
<connectionStrings>
  <add name="DefaultConnection" 
       connectionString="Server=52.206.202.113,2222;Database=UTOTraGop;User Id=sa;Password=07122005Ab;MultipleActiveResultSets=true;TrustServerCertificate=true;Encrypt=true;Connection Timeout=30" 
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

## 🚀 Chạy Project

1. **Mở Visual Studio**
2. **Load solution:** `Admin.sln`
3. **Set startup project:** `Admin`
4. **Build solution:** Ctrl+Shift+B
5. **Run:** F5 hoặc Ctrl+F5

## 📱 Tính năng chính

### 🏠 Dashboard
- Tổng quan hệ thống
- Thống kê doanh thu
- Biểu đồ trực quan
- Thông báo quan trọng

### 📦 Quản lý sản phẩm
- Thêm/sửa/xóa sản phẩm
- Quản lý danh mục
- Cấu hình trả góp
- Upload hình ảnh

### 🛒 Quản lý đơn hàng
- Xem danh sách đơn hàng
- Chi tiết đơn hàng
- Quản lý trả góp
- Cập nhật trạng thái

### 👥 Quản lý thành viên
- Danh sách thành viên
- Thông tin chi tiết
- Xác thực KYC
- Quản lý ví

### 💰 Quản lý giao dịch
- Lịch sử giao dịch
- Chi tiết thanh toán
- Hoàn tiền
- Báo cáo tài chính

### 📢 Quản lý thông báo
- Tạo thông báo
- Gửi đến thành viên
- Lịch sử gửi
- Template thông báo

## 🔐 Bảo mật

- **Authentication:** JWT Token
- **Authorization:** Role-based access
- **HTTPS:** Bắt buộc trong production
- **Input Validation:** Tất cả input được validate
- **SQL Injection:** Sử dụng Entity Framework

## 📊 Monitoring & Logging

- **Logs:** Lưu trong `App_Data/Logs/`
- **Errors:** Tự động log lỗi
- **Performance:** Monitor response time
- **Audit:** Track admin actions

## 🛠️ Development

### Thêm Controller mới:
```csharp
public class NewController : Controller
{
    private readonly AdminApiService _apiService;
    
    public NewController()
    {
        _apiService = new AdminApiService();
    }
    
    public async Task<ActionResult> Index()
    {
        // Implementation
    }
}
```

### Thêm View mới:
1. Tạo file `.cshtml` trong thư mục Views tương ứng
2. Sử dụng layout `_Layout.cshtml`
3. Implement responsive design

### Thêm Service mới:
```csharp
public class NewService
{
    private readonly AdminApiService _apiService;
    
    public NewService()
    {
        _apiService = new AdminApiService();
    }
    
    public async Task<dynamic> GetData()
    {
        return await _apiService.GetAsync("/endpoint");
    }
}
```

## 📞 Hỗ trợ

- **Documentation:** Xem thêm trong thư mục `Documentation/`
- **API Guide:** `ADMIN_API_INTEGRATION_PLAN.md`
- **Issues:** Tạo issue trên repository
- **Contact:** Liên hệ team development
