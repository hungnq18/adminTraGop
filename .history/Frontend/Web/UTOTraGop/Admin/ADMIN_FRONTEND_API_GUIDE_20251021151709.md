Test-NetConnection -ComputerName localhost -Port 55359# 🎯 ADMIN FRONTEND - API INTEGRATION GUIDE

## 📌 Overview

This guide shows how to update the **Admin Frontend** controllers to call the Backend API instead of accessing the database directly.

---

## 🗂️ Current Admin Pages Structure

```
Admin/Admin/
├── Controllers/
│   ├── StatisticsController.cs    ← Dashboard & Statistics
│   ├── ProductsController.cs       ← Product Management
│   ├── OrdersController.cs         ← Order Management
│   ├── MembersController.cs        ← User/Member Management
│   ├── TransactionsController.cs   ← Transactions (Deposits, Withdrawals)
│   ├── DepositsController.cs       ← Deposit Management
│   ├── WithdrawalsController.cs    ← Withdrawal Management
│   ├── TransfersController.cs      ← Transfer Management
│   └── InstallmentsController.cs   ← Installment Records
│
└── Views/
    ├── Statistics/
    ├── Products/
    ├── Orders/
    ├── Members/
    └── ...
```

---

## 🔄 Migration Strategy

### Current Flow (❌ OLD):
```
Admin Controller → Direct Database Access → SQL Server
```

### New Flow (✅ NEW):
```
Admin Controller → AdminApiService → Backend API → Database
```

---

## 💻 Step-by-Step Implementation

### Step 1: Create API Service Class

Create: `Admin/Admin/Services/AdminApiService.cs`

```csharp
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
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
            // Get API URL from Web.config
            _baseUrl = System.Configuration.ConfigurationManager.AppSettings["BackendApiUrl"] 
                       ?? "https://localhost:5001/api";
        }

        /// <summary>
        /// Get admin token from session
        /// </summary>
        private string GetAdminToken()
        {
            return HttpContext.Current.Session["AdminToken"]?.ToString();
        }

        /// <summary>
        /// Set authorization header
        /// </summary>
        private void SetAuthHeader()
        {
            var token = GetAdminToken();
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = 
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // STATISTICS ENDPOINTS
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Get dashboard statistics
        /// </summary>
        public async Task<ApiResponse<DashboardStatsDto>> GetDashboardStatsAsync()
        {
            SetAuthHeader();
            var response = await _httpClient.GetAsync($"{_baseUrl}/Admin/GetDashboardStats");
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ApiResponse<DashboardStatsDto>>(content);
        }

        /// <summary>
        /// Get financial data for date range
        /// </summary>
        public async Task<ApiResponse<FinancialDataDto>> GetFinancialDataAsync(DateTime fromDate, DateTime toDate)
        {
            SetAuthHeader();
            var url = $"{_baseUrl}/Admin/GetFinancialData?fromDate={fromDate:yyyy-MM-dd}&toDate={toDate:yyyy-MM-dd}";
            var response = await _httpClient.GetAsync(url);
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ApiResponse<FinancialDataDto>>(content);
        }

        /// <summary>
        /// Get order statistics
        /// </summary>
        public async Task<ApiResponse<OrderStatsDto>> GetOrderStatsAsync(DateTime fromDate, DateTime toDate)
        {
            SetAuthHeader();
            var url = $"{_baseUrl}/Admin/GetOrderStats?fromDate={fromDate:yyyy-MM-dd}&toDate={toDate:yyyy-MM-dd}";
            var response = await _httpClient.GetAsync(url);
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ApiResponse<OrderStatsDto>>(content);
        }

        // ═══════════════════════════════════════════════════════════════
        // PRODUCTS ENDPOINTS
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Get all products with pagination
        /// </summary>
        public async Task<ApiResponse<ProductListDto>> GetProductsAsync(
            int page = 1,
            int pageSize = 20,
            string search = "",
            int? categoryId = null,
            bool? isActive = null)
        {
            SetAuthHeader();
            var query = $"page={page}&pageSize={pageSize}";
            if (!string.IsNullOrEmpty(search)) query += $"&search={Uri.EscapeDataString(search)}";
            if (categoryId.HasValue) query += $"&categoryId={categoryId}";
            if (isActive.HasValue) query += $"&isActive={isActive}";

            var response = await _httpClient.GetAsync($"{_baseUrl}/Admin/Products/GetAll?{query}");
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ApiResponse<ProductListDto>>(content);
        }

        /// <summary>
        /// Get product by ID
        /// </summary>
        public async Task<ApiResponse<ProductDto>> GetProductByIdAsync(int id)
        {
            SetAuthHeader();
            var response = await _httpClient.GetAsync($"{_baseUrl}/Admin/Products/GetById/{id}");
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ApiResponse<ProductDto>>(content);
        }

        /// <summary>
        /// Create new product
        /// </summary>
        public async Task<ApiResponse<object>> CreateProductAsync(ProductCreateDto product)
        {
            SetAuthHeader();
            var json = JsonConvert.SerializeObject(product);
            var httpContent = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_baseUrl}/Admin/Products/Create", httpContent);
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ApiResponse<object>>(content);
        }

        /// <summary>
        /// Update product
        /// </summary>
        public async Task<ApiResponse<object>> UpdateProductAsync(int id, ProductUpdateDto product)
        {
            SetAuthHeader();
            var json = JsonConvert.SerializeObject(product);
            var httpContent = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{_baseUrl}/Admin/Products/Update/{id}", httpContent);
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ApiResponse<object>>(content);
        }

        /// <summary>
        /// Delete product
        /// </summary>
        public async Task<ApiResponse<object>> DeleteProductAsync(int id)
        {
            SetAuthHeader();
            var response = await _httpClient.DeleteAsync($"{_baseUrl}/Admin/Products/Delete/{id}");
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ApiResponse<object>>(content);
        }

        // ═══════════════════════════════════════════════════════════════
        // ORDERS ENDPOINTS
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Get all orders with pagination
        /// </summary>
        public async Task<ApiResponse<OrderListDto>> GetOrdersAsync(
            int page = 1,
            int pageSize = 20,
            int? status = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            SetAuthHeader();
            var query = $"page={page}&pageSize={pageSize}";
            if (status.HasValue) query += $"&status={status}";
            if (fromDate.HasValue) query += $"&fromDate={fromDate:yyyy-MM-dd}";
            if (toDate.HasValue) query += $"&toDate={toDate:yyyy-MM-dd}";

            var response = await _httpClient.GetAsync($"{_baseUrl}/Admin/Orders/GetAll?{query}");
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ApiResponse<OrderListDto>>(content);
        }

        /// <summary>
        /// Get order details
        /// </summary>
        public async Task<ApiResponse<OrderDetailDto>> GetOrderDetailsAsync(int orderId)
        {
            SetAuthHeader();
            var response = await _httpClient.GetAsync($"{_baseUrl}/Admin/Orders/GetById/{orderId}");
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ApiResponse<OrderDetailDto>>(content);
        }

        /// <summary>
        /// Update order status
        /// </summary>
        public async Task<ApiResponse<object>> UpdateOrderStatusAsync(int orderId, int newStatus)
        {
            SetAuthHeader();
            var data = new { OrderId = orderId, Status = newStatus };
            var json = JsonConvert.SerializeObject(data);
            var httpContent = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{_baseUrl}/Admin/Orders/UpdateStatus", httpContent);
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ApiResponse<object>>(content);
        }

        // ═══════════════════════════════════════════════════════════════
        // MEMBERS ENDPOINTS
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Get all members with pagination
        /// </summary>
        public async Task<ApiResponse<MemberListDto>> GetMembersAsync(
            int page = 1,
            int pageSize = 20,
            string search = "",
            bool? isActive = null)
        {
            SetAuthHeader();
            var query = $"page={page}&pageSize={pageSize}";
            if (!string.IsNullOrEmpty(search)) query += $"&search={Uri.EscapeDataString(search)}";
            if (isActive.HasValue) query += $"&isActive={isActive}";

            var response = await _httpClient.GetAsync($"{_baseUrl}/Admin/Members/GetAll?{query}");
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ApiResponse<MemberListDto>>(content);
        }

        /// <summary>
        /// Get member details
        /// </summary>
        public async Task<ApiResponse<MemberDetailDto>> GetMemberDetailsAsync(string userId)
        {
            SetAuthHeader();
            var response = await _httpClient.GetAsync($"{_baseUrl}/Admin/Members/GetById/{userId}");
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ApiResponse<MemberDetailDto>>(content);
        }

        /// <summary>
        /// Update member status
        /// </summary>
        public async Task<ApiResponse<object>> UpdateMemberStatusAsync(string userId, bool isActive)
        {
            SetAuthHeader();
            var data = new { UserId = userId, IsActive = isActive };
            var json = JsonConvert.SerializeObject(data);
            var httpContent = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{_baseUrl}/Admin/Members/UpdateStatus", httpContent);
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ApiResponse<object>>(content);
        }

        // ═══════════════════════════════════════════════════════════════
        // TRANSACTIONS ENDPOINTS
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Get all transactions
        /// </summary>
        public async Task<ApiResponse<TransactionListDto>> GetTransactionsAsync(
            int page = 1,
            int pageSize = 20,
            int? type = null,
            int? status = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            SetAuthHeader();
            var query = $"page={page}&pageSize={pageSize}";
            if (type.HasValue) query += $"&type={type}";
            if (status.HasValue) query += $"&status={status}";
            if (fromDate.HasValue) query += $"&fromDate={fromDate:yyyy-MM-dd}";
            if (toDate.HasValue) query += $"&toDate={toDate:yyyy-MM-dd}";

            var response = await _httpClient.GetAsync($"{_baseUrl}/Admin/Transactions/GetAll?{query}");
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ApiResponse<TransactionListDto>>(content);
        }

        /// <summary>
        /// Approve withdrawal
        /// </summary>
        public async Task<ApiResponse<object>> ApproveWithdrawalAsync(int transactionId, string note)
        {
            SetAuthHeader();
            var data = new { TransactionId = transactionId, Note = note };
            var json = JsonConvert.SerializeObject(data);
            var httpContent = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_baseUrl}/Admin/Transactions/ApproveWithdrawal", httpContent);
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ApiResponse<object>>(content);
        }

        /// <summary>
        /// Reject withdrawal
        /// </summary>
        public async Task<ApiResponse<object>> RejectWithdrawalAsync(int transactionId, string reason)
        {
            SetAuthHeader();
            var data = new { TransactionId = transactionId, Reason = reason };
            var json = JsonConvert.SerializeObject(data);
            var httpContent = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_baseUrl}/Admin/Transactions/RejectWithdrawal", httpContent);
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ApiResponse<object>>(content);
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

    // Statistics DTOs
    public class DashboardStatsDto
    {
        public int TotalUsers { get; set; }
        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int NewUsersToday { get; set; }
        public int OrdersToday { get; set; }
    }

    public class FinancialDataDto
    {
        public decimal TotalDeposit { get; set; }
        public decimal TotalWithdraw { get; set; }
        public decimal PendingWithdraw { get; set; }
        public decimal ConsumerWallet { get; set; }
        public decimal RewardWallet { get; set; }
        public decimal Tax { get; set; }
    }

    public class OrderStatsDto
    {
        public decimal TotalSales { get; set; }
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public int DeliveredOrders { get; set; }
    }

    // Product DTOs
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
        public int Stock { get; set; }
        public bool IsActive { get; set; }
        public DateTime Created { get; set; }
    }

    public class ProductCreateDto
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public int Stock { get; set; }
    }

    public class ProductUpdateDto : ProductCreateDto
    {
        public bool IsActive { get; set; }
    }

    // Order DTOs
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

    public class OrderDetailDto
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string UserName { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public decimal Total { get; set; }
        public int Status { get; set; }
        public List<OrderItemDto> Items { get; set; }
    }

    public class OrderItemDto
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Total { get; set; }
    }

    // Member DTOs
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

    public class MemberDetailDto : MemberDto
    {
        public string Address { get; set; }
        public decimal Balance { get; set; }
        public int TotalOrders { get; set; }
        public int TotalReferrals { get; set; }
    }

    // Transaction DTOs
    public class TransactionListDto
    {
        public List<TransactionDto> Transactions { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
    }

    public class TransactionDto
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string UserName { get; set; }
        public decimal Amount { get; set; }
        public int Type { get; set; }
        public string TypeName { get; set; }
        public int Status { get; set; }
        public string StatusName { get; set; }
        public DateTime Created { get; set; }
    }
}
```

---

### Step 2: Update Controllers to Use API Service

#### Example 1: StatisticsController.cs

```csharp
using Admin.Services;
using System;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Admin.Controllers
{
    [Authorize] // Ensure user is logged in
    public class StatisticsController : Controller
    {
        private readonly AdminApiService _apiService;

        public StatisticsController()
        {
            _apiService = new AdminApiService();
        }

        // GET: Statistics
        public async Task<ActionResult> Index()
        {
            ViewBag.Title = "Thống kê tài chính";
            
            try
            {
                // Call API to get dashboard stats
                var response = await _apiService.GetDashboardStatsAsync();
                
                if (response.Status)
                {
                    ViewBag.Stats = response.Result;
                }
                else
                {
                    ViewBag.ErrorMessage = response.Message;
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Lỗi khi tải dữ liệu: {ex.Message}";
            }
            
            return View();
        }

        // POST: Statistics/GetFinancialData
        [HttpPost]
        public async Task<JsonResult> GetFinancialData(DateTime fromDate, DateTime toDate)
        {
            try
            {
                var response = await _apiService.GetFinancialDataAsync(fromDate, toDate);
                
                if (response.Status)
                {
                    return Json(new { 
                        success = true, 
                        data = response.Result 
                    });
                }
                else
                {
                    return Json(new { 
                        success = false, 
                        message = response.Message 
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = "Có lỗi xảy ra: " + ex.Message 
                });
            }
        }

        // POST: Statistics/GetOrderData
        [HttpPost]
        public async Task<JsonResult> GetOrderData(DateTime fromDate, DateTime toDate)
        {
            try
            {
                var response = await _apiService.GetOrderStatsAsync(fromDate, toDate);
                
                if (response.Status)
                {
                    return Json(new { 
                        success = true, 
                        data = response.Result 
                    });
                }
                else
                {
                    return Json(new { 
                        success = false, 
                        message = response.Message 
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = "Có lỗi xảy ra: " + ex.Message 
                });
            }
        }
    }
}
```

#### Example 2: ProductsController.cs

```csharp
using Admin.Services;
using System;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Admin.Controllers
{
    [Authorize]
    public class ProductsController : Controller
    {
        private readonly AdminApiService _apiService;

        public ProductsController()
        {
            _apiService = new AdminApiService();
        }

        // GET: Products
        public async Task<ActionResult> Index(int page = 1, string search = "")
        {
            try
            {
                var response = await _apiService.GetProductsAsync(
                    page: page,
                    pageSize: 20,
                    search: search
                );
                
                if (response.Status)
                {
                    ViewBag.Products = response.Result.Products;
                    ViewBag.TotalPages = response.Result.TotalPages;
                    ViewBag.CurrentPage = response.Result.CurrentPage;
                }
                else
                {
                    ViewBag.ErrorMessage = response.Message;
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Lỗi: {ex.Message}";
            }
            
            return View();
        }

        // GET: Products/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(ProductCreateDto model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var response = await _apiService.CreateProductAsync(model);
                    
                    if (response.Status)
                    {
                        TempData["SuccessMessage"] = "Sản phẩm đã được thêm thành công";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError("", response.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Lỗi: {ex.Message}");
            }
            
            return View(model);
        }

        // POST: Products/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> Delete(int id)
        {
            try
            {
                var response = await _apiService.DeleteProductAsync(id);
                
                return Json(new { 
                    success = response.Status, 
                    message = response.Message 
                });
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = $"Lỗi: {ex.Message}" 
                });
            }
        }
    }
}
```

#### Example 3: OrdersController.cs

```csharp
using Admin.Services;
using System;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Admin.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly AdminApiService _apiService;

        public OrdersController()
        {
            _apiService = new AdminApiService();
        }

        // GET: Orders
        public async Task<ActionResult> Index(int page = 1)
        {
            ViewBag.Title = "Quản lý đơn hàng";
            
            try
            {
                var response = await _apiService.GetOrdersAsync(page: page, pageSize: 20);
                
                if (response.Status)
                {
                    ViewBag.Orders = response.Result.Orders;
                    ViewBag.TotalPages = response.Result.TotalPages;
                    ViewBag.CurrentPage = response.Result.CurrentPage;
                }
                else
                {
                    ViewBag.ErrorMessage = response.Message;
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Lỗi: {ex.Message}";
            }
            
            return View();
        }

        // GET: Orders/GetOrders (AJAX)
        [HttpGet]
        public async Task<JsonResult> GetOrders(
            int page = 1,
            int? status = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            try
            {
                var response = await _apiService.GetOrdersAsync(
                    page: page,
                    pageSize: 20,
                    status: status,
                    fromDate: fromDate,
                    toDate: toDate
                );
                
                if (response.Status)
                {
                    return Json(new { 
                        success = true, 
                        data = response.Result.Orders,
                        totalPages = response.Result.TotalPages
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { 
                        success = false, 
                        message = response.Message 
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = $"Lỗi: {ex.Message}" 
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET: Orders/GetOrderDetails (AJAX)
        [HttpGet]
        public async Task<JsonResult> GetOrderDetails(int orderId)
        {
            try
            {
                var response = await _apiService.GetOrderDetailsAsync(orderId);
                
                if (response.Status)
                {
                    return Json(new { 
                        success = true, 
                        data = response.Result 
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { 
                        success = false, 
                        message = response.Message 
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = $"Lỗi: {ex.Message}" 
                }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}
```

---

### Step 3: Configure Web.config

Add API URL to `Web.config`:

```xml
<configuration>
  <appSettings>
    <!-- Backend API URL -->
    <add key="BackendApiUrl" value="https://localhost:5001/api" />
    <!-- Or production URL -->
    <!-- <add key="BackendApiUrl" value="https://api.utotragop.com/api" /> -->
  </appSettings>
</configuration>
```

---

### Step 4: Update Authentication (Login)

Update `AccountController.cs` to handle admin login:

```csharp
using Admin.Services;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Admin.Controllers
{
    public class AccountController : Controller
    {
        private readonly AdminApiService _apiService;

        public AccountController()
        {
            _apiService = new AdminApiService();
        }

        // GET: Account/Login
        [AllowAnonymous]
        public ActionResult Login()
        {
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(string username, string password)
        {
            try
            {
                // Call Backend API to login
                var loginResponse = await _apiService.LoginAdminAsync(username, password);
                
                if (loginResponse.Status)
                {
                    // Store token in session
                    Session["AdminToken"] = loginResponse.Result.Token;
                    Session["AdminInfo"] = loginResponse.Result.User;
                    
                    // Redirect to dashboard
                    return RedirectToAction("Index", "Statistics");
                }
                else
                {
                    ViewBag.ErrorMessage = loginResponse.Message;
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Lỗi đăng nhập: {ex.Message}";
            }
            
            return View();
        }

        // GET: Account/Logout
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
```

---

## 📝 Controllers Update Checklist

Update these controllers to use `AdminApiService`:

- [x] **AccountController.cs** - Admin login/logout
- [ ] **StatisticsController.cs** - Dashboard & statistics
- [ ] **ProductsController.cs** - Product management (CRUD)
- [ ] **OrdersController.cs** - Order management
- [ ] **MembersController.cs** - Member/User management
- [ ] **TransactionsController.cs** - All transactions
- [ ] **DepositsController.cs** - Deposit transactions
- [ ] **WithdrawalsController.cs** - Withdrawal approval
- [ ] **TransfersController.cs** - Transfer transactions
- [ ] **InstallmentsController.cs** - Installment records
- [ ] **AdminInfoController.cs** - Admin profile

---

## 🔒 Security Notes

1. **Always check authentication:**
   ```csharp
   [Authorize] // Add to all admin controllers
   ```

2. **Validate admin token in session:**
   ```csharp
   if (Session["AdminToken"] == null)
   {
       return RedirectToAction("Login", "Account");
   }
   ```

3. **Handle API errors gracefully:**
   ```csharp
   try {
       var response = await _apiService.GetData();
       if (!response.Status) {
           // Handle error
       }
   }
   catch (Exception ex) {
       // Log error and show user-friendly message
   }
   ```

---

## 🚀 Implementation Order

### Week 1: Foundation
1. ✅ Create `AdminApiService.cs`
2. ✅ Update `AccountController` (Login/Logout)
3. ✅ Test authentication flow

### Week 2: Core Pages
4. ✅ Update `StatisticsController` (Dashboard)
5. ✅ Update `ProductsController` (Products CRUD)
6. ✅ Update `OrdersController` (Orders management)

### Week 3: Advanced Pages
7. ✅ Update `MembersController` (User management)
8. ✅ Update `TransactionsController` (All transactions)
9. ✅ Update `WithdrawalsController` (Withdrawal approval)

### Week 4: Testing
10. ✅ Integration testing all pages
11. ✅ Error handling & logging
12. ✅ Performance optimization

---

## 📚 Resources

- Backend API exists at: `Backend/API/API/Controllers/`
- API will be called via HTTP (not direct DB)
- Use `async/await` pattern for all API calls
- Handle errors gracefully with try-catch

---

**Focus:** Admin Frontend pages calling Backend API

**Created:** October 15, 2025
**Version:** 1.0 - Admin Frontend Focused
