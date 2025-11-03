# 🔌 ADMIN PANEL - API INTEGRATION PLAN

## 📋 Tổng Quan

Tài liệu này mô tả cách tích hợp Admin Panel (Frontend) với Backend API để thay thế việc truy cập database trực tiếp.

### Kiến Trúc Hiện Tại vs Kiến Trúc Mới

**Hiện Tại (Cũ):**
```
Admin Frontend → Direct Database Access → SQL Server
```

**Mới (API-First):**
```
Admin Frontend → HTTP Request → Backend API → Database → Response → Admin Frontend
```

---

## 🏗️ Cấu Trúc Backend API

### Vị Trí
```
Backend/
  └── API/
      └── API/
          ├── Controllers/          # API Controllers
          │   ├── UserController.cs
          │   ├── ProductController.cs
          │   ├── CartController.cs
          │   ├── FinanceController.cs
          │   ├── InvoiceController.cs
          │   ├── ReferralController.cs
          │   ├── NotificationController.cs
          │   └── BannerController.cs
          └── Core/                 # Business Logic
              ├── Models/
              ├── C_User.cs
              ├── C_Commission.cs
              └── DataEntities.cs   # EF Database Context
```

### API Controllers Có Sẵn

| Controller | Endpoints | Mục Đích |
|-----------|-----------|----------|
| **UserController** | Login, Register, GetProfile, GetBalance | User authentication & management |
| **ProductController** | GetAll, GetHot, GetById, Search | Product catalog |
| **CartController** | GetCart, AddToCart, UpdateCart, Remove | Shopping cart |
| **FinanceController** | Withdraw, Deposit, Transfer, GetHistory | Financial transactions |
| **InvoiceController** | GetOrders, GetById, UpdateStatus | Order management |
| **ReferralController** | GetReferralInfo, GetDownline | Referral system |
| **NotificationController** | GetAll, MarkAsRead | Notifications |
| **BannerController** | GetAll, GetByPosition, GetById | Banner management |

---

## 🎯 Admin Panel Cần Tích Hợp

### 1. Statistics (Thống Kê)
**File:** `Admin/Admin/Controllers/StatisticsController.cs`

**Cần API:**
- `GET /api/Admin/GetDashboardStats` - Tổng quan thống kê
- `GET /api/Admin/GetRevenueStats?period=month` - Doanh thu theo thời gian
- `GET /api/Admin/GetUserGrowth?period=month` - Tăng trưởng người dùng
- `GET /api/Admin/GetTopProducts?limit=10` - Sản phẩm bán chạy
- `GET /api/Admin/GetOrderStats` - Thống kê đơn hàng

### 2. Products (Quản Lý Sản Phẩm)
**File:** `Admin/Admin/Controllers/ProductsController.cs`

**Cần API:**
- `GET /api/Admin/Products/GetAll` - Danh sách sản phẩm (có phân trang)
- `GET /api/Admin/Products/GetById/{id}` - Chi tiết sản phẩm
- `POST /api/Admin/Products/Create` - Tạo sản phẩm mới
- `PUT /api/Admin/Products/Update/{id}` - Cập nhật sản phẩm
- `DELETE /api/Admin/Products/Delete/{id}` - Xóa sản phẩm
- `POST /api/Admin/Products/UploadImage` - Upload ảnh sản phẩm

### 3. Orders (Quản Lý Đơn Hàng)
**File:** `Admin/Admin/Controllers/OrdersController.cs`

**Cần API:**
- `GET /api/Admin/Orders/GetAll` - Danh sách đơn hàng
- `GET /api/Admin/Orders/GetById/{id}` - Chi tiết đơn hàng
- `PUT /api/Admin/Orders/UpdateStatus` - Cập nhật trạng thái
- `GET /api/Admin/Orders/GetByStatus?status=pending` - Lọc theo trạng thái

### 4. Members (Quản Lý Thành Viên)
**File:** `Admin/Admin/Controllers/MembersController.cs`

**Cần API:**
- `GET /api/Admin/Members/GetAll` - Danh sách thành viên
- `GET /api/Admin/Members/GetById/{id}` - Chi tiết thành viên
- `PUT /api/Admin/Members/UpdateStatus` - Cập nhật trạng thái
- `PUT /api/Admin/Members/UpdateKYC` - Phê duyệt KYC
- `GET /api/Admin/Members/GetReferralTree/{id}` - Cây giới thiệu

### 5. Transactions (Giao Dịch)
**File:** `Admin/Admin/Controllers/TransactionsController.cs`

**Cần API:**
- `GET /api/Admin/Transactions/GetAll` - Tất cả giao dịch
- `GET /api/Admin/Transactions/GetDeposits` - Nạp tiền
- `GET /api/Admin/Transactions/GetWithdrawals` - Rút tiền
- `GET /api/Admin/Transactions/GetTransfers` - Chuyển tiền
- `PUT /api/Admin/Transactions/ApproveWithdrawal` - Duyệt rút tiền

### 6. Installments (Trả Góp)
**File:** `Admin/Admin/Controllers/InstallmentsController.cs`

**Cần API:**
- `GET /api/Admin/Installments/GetAll` - Danh sách trả góp
- `GET /api/Admin/Installments/GetById/{id}` - Chi tiết
- `PUT /api/Admin/Installments/UpdatePayment` - Cập nhật thanh toán

---

## 💻 Cách Tích Hợp

### Bước 1: Tạo Admin API Controller (Backend)

Tạo file mới: `Backend/API/API/Controllers/AdminController.cs`

```csharp
using Core;
using Core.Models.Response;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        // ═══════════════════════════════════════════════════════════════
        // STATISTICS - Thống Kê
        // ═══════════════════════════════════════════════════════════════
        
        /// <summary>
        /// Lấy thống kê tổng quan cho dashboard
        /// </summary>
        [HttpGet("GetDashboardStats")]
        public IActionResult GetDashboardStats([FromHeader] string Authorization)
        {
            try
            {
                // Validate admin token
                if (string.IsNullOrEmpty(Authorization))
                    return Unauthorized(new { Message = "Token required" });

                var token = Authorization.Replace("Bearer ", "");
                using var db = !HttpContext.IsLocal() 
                    ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) 
                    : new DataEntities();

                // Verify admin
                var adminInfo = C_User.GetUserByToken(db, token);
                if (!adminInfo.Status || !IsAdmin(adminInfo.Result))
                    return Unauthorized(new { Message = "Admin access required" });

                // Get statistics
                var totalUsers = db.AspNetUsers.Count();
                var totalProducts = db.Products.Count();
                var totalOrders = db.Invoices.Count();
                var totalRevenue = db.Invoices
                    .Where(i => i.Status == (int)Enum_InvoiceStatus.Completed)
                    .Sum(i => i.Total) ?? 0;

                var today = DateTime.Today;
                var newUsersToday = db.AspNetUsers
                    .Count(u => u.Created >= today);
                var ordersToday = db.Invoices
                    .Count(i => i.Created >= today);

                return Ok(new
                {
                    Status = true,
                    Result = new
                    {
                        TotalUsers = totalUsers,
                        TotalProducts = totalProducts,
                        TotalOrders = totalOrders,
                        TotalRevenue = totalRevenue,
                        NewUsersToday = newUsersToday,
                        OrdersToday = ordersToday
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = false, Message = ex.Message });
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // PRODUCTS - Quản Lý Sản Phẩm
        // ═══════════════════════════════════════════════════════════════
        
        /// <summary>
        /// Lấy danh sách sản phẩm (có phân trang, lọc)
        /// </summary>
        [HttpGet("Products/GetAll")]
        public IActionResult GetAllProducts(
            [FromHeader] string Authorization,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string search = "",
            [FromQuery] int? categoryId = null,
            [FromQuery] bool? isActive = null)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return Unauthorized(new { Message = "Token required" });

                var token = Authorization.Replace("Bearer ", "");
                using var db = !HttpContext.IsLocal() 
                    ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) 
                    : new DataEntities();

                var adminInfo = C_User.GetUserByToken(db, token);
                if (!adminInfo.Status || !IsAdmin(adminInfo.Result))
                    return Unauthorized(new { Message = "Admin access required" });

                // Build query
                var query = db.Products.AsQueryable();

                if (!string.IsNullOrEmpty(search))
                    query = query.Where(p => p.Name.Contains(search) || p.Code.Contains(search));

                if (categoryId.HasValue)
                    query = query.Where(p => p.CategoryId == categoryId.Value);

                if (isActive.HasValue)
                    query = query.Where(p => p.IsActive == isActive.Value);

                var totalCount = query.Count();
                var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                var products = query
                    .OrderByDescending(p => p.Created)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return Ok(new
                {
                    Status = true,
                    Result = new
                    {
                        Products = products,
                        TotalCount = totalCount,
                        TotalPages = totalPages,
                        CurrentPage = page,
                        PageSize = pageSize
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = false, Message = ex.Message });
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // ORDERS - Quản Lý Đơn Hàng
        // ═══════════════════════════════════════════════════════════════
        
        /// <summary>
        /// Lấy danh sách đơn hàng
        /// </summary>
        [HttpGet("Orders/GetAll")]
        public IActionResult GetAllOrders(
            [FromHeader] string Authorization,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] int? status = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return Unauthorized(new { Message = "Token required" });

                var token = Authorization.Replace("Bearer ", "");
                using var db = !HttpContext.IsLocal() 
                    ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) 
                    : new DataEntities();

                var adminInfo = C_User.GetUserByToken(db, token);
                if (!adminInfo.Status || !IsAdmin(adminInfo.Result))
                    return Unauthorized(new { Message = "Admin access required" });

                var query = db.Invoices.AsQueryable();

                if (status.HasValue)
                    query = query.Where(o => o.Status == status.Value);

                if (fromDate.HasValue)
                    query = query.Where(o => o.Created >= fromDate.Value);

                if (toDate.HasValue)
                    query = query.Where(o => o.Created <= toDate.Value);

                var totalCount = query.Count();
                var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                var orders = query
                    .OrderByDescending(o => o.Created)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(o => new
                    {
                        o.Id,
                        o.Code,
                        o.UserId,
                        UserName = o.AspNetUser.UserName,
                        o.Total,
                        o.Status,
                        StatusName = Enum_InvoiceStatus.Label[o.Status ?? 0],
                        o.Created,
                        o.Updated
                    })
                    .ToList();

                return Ok(new
                {
                    Status = true,
                    Result = new
                    {
                        Orders = orders,
                        TotalCount = totalCount,
                        TotalPages = totalPages,
                        CurrentPage = page,
                        PageSize = pageSize
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = false, Message = ex.Message });
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // MEMBERS - Quản Lý Thành Viên
        // ═══════════════════════════════════════════════════════════════
        
        /// <summary>
        /// Lấy danh sách thành viên
        /// </summary>
        [HttpGet("Members/GetAll")]
        public IActionResult GetAllMembers(
            [FromHeader] string Authorization,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string search = "",
            [FromQuery] bool? isActive = null)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return Unauthorized(new { Message = "Token required" });

                var token = Authorization.Replace("Bearer ", "");
                using var db = !HttpContext.IsLocal() 
                    ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) 
                    : new DataEntities();

                var adminInfo = C_User.GetUserByToken(db, token);
                if (!adminInfo.Status || !IsAdmin(adminInfo.Result))
                    return Unauthorized(new { Message = "Admin access required" });

                var query = db.AspNetUsers.AsQueryable();

                if (!string.IsNullOrEmpty(search))
                    query = query.Where(u => u.UserName.Contains(search) || 
                                           u.Email.Contains(search) || 
                                           u.PhoneNumber.Contains(search));

                if (isActive.HasValue)
                    query = query.Where(u => u.IsActive == isActive.Value);

                var totalCount = query.Count();
                var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                var members = query
                    .OrderByDescending(u => u.Created)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(u => new
                    {
                        u.Id,
                        u.UserName,
                        u.Email,
                        u.PhoneNumber,
                        u.FullName,
                        u.IsActive,
                        u.IsKYC,
                        u.Created,
                        u.LastLogin
                    })
                    .ToList();

                return Ok(new
                {
                    Status = true,
                    Result = new
                    {
                        Members = members,
                        TotalCount = totalCount,
                        TotalPages = totalPages,
                        CurrentPage = page,
                        PageSize = pageSize
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = false, Message = ex.Message });
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // HELPER METHODS
        // ═══════════════════════════════════════════════════════════════
        
        private bool IsAdmin(AspNetUser user)
        {
            // Check if user is admin
            // TODO: Implement proper role checking
            return user.Email.Contains("admin") || user.UserName.Contains("admin");
        }
    }
}
```

### Bước 2: Tạo API Service (Admin Frontend)

Tạo file: `Admin/Admin/Services/AdminApiService.cs`

```csharp
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Admin.Services
{
    public class AdminApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public AdminApiService()
        {
            _httpClient = new HttpClient();
            _baseUrl = System.Configuration.ConfigurationManager.AppSettings["ApiBaseUrl"] 
                       ?? "https://localhost:5001/api";
        }

        private void SetAuthToken(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization = 
                new AuthenticationHeaderValue("Bearer", token);
        }

        // ═══════════════════════════════════════════════════════════════
        // STATISTICS
        // ═══════════════════════════════════════════════════════════════
        
        public async Task<ApiResponse<DashboardStatsDto>> GetDashboardStatsAsync(string token)
        {
            SetAuthToken(token);
            var response = await _httpClient.GetAsync($"{_baseUrl}/Admin/GetDashboardStats");
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ApiResponse<DashboardStatsDto>>(content);
        }

        // ═══════════════════════════════════════════════════════════════
        // PRODUCTS
        // ═══════════════════════════════════════════════════════════════
        
        public async Task<ApiResponse<ProductListDto>> GetAllProductsAsync(
            string token, 
            int page = 1, 
            int pageSize = 20,
            string search = "",
            int? categoryId = null,
            bool? isActive = null)
        {
            SetAuthToken(token);
            var query = $"page={page}&pageSize={pageSize}";
            if (!string.IsNullOrEmpty(search)) query += $"&search={search}";
            if (categoryId.HasValue) query += $"&categoryId={categoryId}";
            if (isActive.HasValue) query += $"&isActive={isActive}";

            var response = await _httpClient.GetAsync($"{_baseUrl}/Admin/Products/GetAll?{query}");
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ApiResponse<ProductListDto>>(content);
        }

        // ═══════════════════════════════════════════════════════════════
        // ORDERS
        // ═══════════════════════════════════════════════════════════════
        
        public async Task<ApiResponse<OrderListDto>> GetAllOrdersAsync(
            string token,
            int page = 1,
            int pageSize = 20,
            int? status = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            SetAuthToken(token);
            var query = $"page={page}&pageSize={pageSize}";
            if (status.HasValue) query += $"&status={status}";
            if (fromDate.HasValue) query += $"&fromDate={fromDate:yyyy-MM-dd}";
            if (toDate.HasValue) query += $"&toDate={toDate:yyyy-MM-dd}";

            var response = await _httpClient.GetAsync($"{_baseUrl}/Admin/Orders/GetAll?{query}");
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ApiResponse<OrderListDto>>(content);
        }

        // ═══════════════════════════════════════════════════════════════
        // MEMBERS
        // ═══════════════════════════════════════════════════════════════
        
        public async Task<ApiResponse<MemberListDto>> GetAllMembersAsync(
            string token,
            int page = 1,
            int pageSize = 20,
            string search = "",
            bool? isActive = null)
        {
            SetAuthToken(token);
            var query = $"page={page}&pageSize={pageSize}";
            if (!string.IsNullOrEmpty(search)) query += $"&search={search}";
            if (isActive.HasValue) query += $"&isActive={isActive}";

            var response = await _httpClient.GetAsync($"{_baseUrl}/Admin/Members/GetAll?{query}");
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ApiResponse<MemberListDto>>(content);
        }
    }

    // ═══════════════════════════════════════════════════════════════
    // DTOs (Data Transfer Objects)
    // ═══════════════════════════════════════════════════════════════
    
    public class ApiResponse<T>
    {
        public bool Status { get; set; }
        public string Message { get; set; }
        public T Result { get; set; }
    }

    public class DashboardStatsDto
    {
        public int TotalUsers { get; set; }
        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int NewUsersToday { get; set; }
        public int OrdersToday { get; set; }
    }

    public class ProductListDto
    {
        public List<ProductDto> Products { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
    }

    public class ProductDto
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        public DateTime Created { get; set; }
    }

    public class OrderListDto
    {
        public List<OrderDto> Orders { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
    }

    public class OrderDto
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public decimal Total { get; set; }
        public int Status { get; set; }
        public string StatusName { get; set; }
        public DateTime Created { get; set; }
    }

    public class MemberListDto
    {
        public List<MemberDto> Members { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
    }

    public class MemberDto
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string FullName { get; set; }
        public bool IsActive { get; set; }
        public bool IsKYC { get; set; }
        public DateTime Created { get; set; }
    }
}
```

### Bước 3: Cập Nhật Controller (Admin Frontend)

Update: `Admin/Admin/Controllers/StatisticsController.cs`

```csharp
using Admin.Services;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Admin.Controllers
{
    [Authorize]
    public class StatisticsController : Controller
    {
        private readonly AdminApiService _apiService;

        public StatisticsController()
        {
            _apiService = new AdminApiService();
        }

        public async Task<ActionResult> Index()
        {
            try
            {
                // Get admin token from session/cookie
                var token = Session["AdminToken"]?.ToString();
                
                if (string.IsNullOrEmpty(token))
                {
                    return RedirectToAction("Login", "Account");
                }

                // Call API to get dashboard stats
                var response = await _apiService.GetDashboardStatsAsync(token);

                if (response.Status)
                {
                    ViewBag.Stats = response.Result;
                }
                else
                {
                    ViewBag.ErrorMessage = response.Message;
                }

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Lỗi: {ex.Message}";
                return View();
            }
        }
    }
}
```

---

## 🔐 Authentication Flow

### Admin Login & Token

```csharp
// Admin/Controllers/AccountController.cs
[HttpPost]
public async Task<ActionResult> Login(LoginModel model)
{
    // 1. Call Backend API to login
    var loginResponse = await _apiService.LoginAsync(model.Username, model.Password);
    
    if (loginResponse.Status)
    {
        // 2. Store token in session
        Session["AdminToken"] = loginResponse.Result.Token;
        Session["AdminInfo"] = loginResponse.Result.User;
        
        // 3. Redirect to dashboard
        return RedirectToAction("Index", "Statistics");
    }
    
    ModelState.AddModelError("", loginResponse.Message);
    return View(model);
}
```

---

## 📝 Checklist Tích Hợp

### Backend API (Cần Tạo)

- [ ] **AdminController.cs** - Main admin API controller
  - [ ] Statistics endpoints
  - [ ] Products CRUD endpoints
  - [ ] Orders management endpoints
  - [ ] Members management endpoints
  - [ ] Transactions endpoints
  - [ ] Installments endpoints

- [ ] **Admin Authorization** - Admin role checking
  - [ ] IsAdmin() helper method
  - [ ] Admin token validation
  - [ ] Role-based access control

### Frontend Admin (Cần Cập Nhật)

- [ ] **Services/**
  - [ ] AdminApiService.cs - API service layer
  
- [ ] **Controllers/**
  - [ ] StatisticsController.cs - Use API
  - [ ] ProductsController.cs - Use API
  - [ ] OrdersController.cs - Use API
  - [ ] MembersController.cs - Use API
  - [ ] TransactionsController.cs - Use API
  - [ ] InstallmentsController.cs - Use API

- [ ] **Views/** - Update to display API data
  - [ ] Add loading states
  - [ ] Add error handling
  - [ ] Add pagination controls

### Configuration

- [ ] **Web.config** - Add API URL
```xml
<appSettings>
  <add key="ApiBaseUrl" value="https://localhost:5001/api" />
</appSettings>
```

---

## 🚀 Thứ Tự Triển Khai

### Phase 1: Foundation (Week 1)
1. ✅ Tạo AdminController.cs với Statistics endpoints
2. ✅ Tạo AdminApiService.cs
3. ✅ Update StatisticsController để sử dụng API
4. ✅ Test statistics page

### Phase 2: Core Features (Week 2)
5. ✅ Products API & Frontend integration
6. ✅ Orders API & Frontend integration
7. ✅ Members API & Frontend integration

### Phase 3: Advanced Features (Week 3)
8. ✅ Transactions API & Frontend integration
9. ✅ Installments API & Frontend integration
10. ✅ Admin authorization & security

### Phase 4: Testing & Optimization (Week 4)
11. ✅ Integration testing
12. ✅ Performance optimization
13. ✅ Error handling & logging
14. ✅ Documentation

---

## 📚 Tài Liệu Tham Khảo

- **Backend API Documentation:** `Backend/API/API_DOCUMENTATION.md`
- **System Logic:** `Backend/API/SYSTEM_LOGIC.md`
- **Frontend Example:** `Frontend/Web/UTOTraGop/UTOTraGop/Controllers/AccountController_API.cs`
- **Database Schema:** `Backend/API/database/DATABASE_ASCII.txt`

---

**Created:** October 15, 2025
**Last Updated:** October 15, 2025
**Version:** 1.0
