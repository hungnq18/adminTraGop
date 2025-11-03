using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Collections.Generic;
using Newtonsoft.Json;
using Admin.Models.DTOs;

namespace Admin.Services
{
    /// <summary>
    /// Service to call Backend API from Admin Frontend
    /// </summary>
    public class AdminApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public AdminApiService()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
            
            // Get API URL from Web.config
            _baseUrl = System.Configuration.ConfigurationManager.AppSettings["BackendApiUrl"] 
                       ?? "https://localhost:5001/api";
        }

        /// <summary>
        /// Get admin token from session
        /// </summary>
        private string GetAdminToken()
        {
            return HttpContext.Current?.Session?["AdminToken"]?.ToString();
        }

        /// <summary>
        /// Set authorization header with Bearer token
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
        // AUTHENTICATION
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Admin login
        /// </summary>
        public async Task<ApiResponse<LoginResultDto>> LoginAdminAsync(string username, string password)
        {
            try
            {
                var loginData = new { Username = username, Password = password };
                var json = JsonConvert.SerializeObject(loginData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync($"{_baseUrl}/User/Login", content);
                var responseContent = await response.Content.ReadAsStringAsync();
                
                return JsonConvert.DeserializeObject<ApiResponse<LoginResultDto>>(responseContent);
            }
            catch (Exception ex)
            {
                return new ApiResponse<LoginResultDto>
                {
                    Status = false,
                    Message = $"Lỗi kết nối API: {ex.Message}"
                };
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
            try
            {
                SetAuthHeader();
                var response = await _httpClient.GetAsync($"{_baseUrl}/Admin/GetDashboardStats");
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ApiResponse<DashboardStatsDto>>(content);
            }
            catch (Exception ex)
            {
                return new ApiResponse<DashboardStatsDto>
                {
                    Status = false,
                    Message = $"Lỗi: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Get financial data for date range
        /// </summary>
        public async Task<ApiResponse<FinancialDataDto>> GetFinancialDataAsync(DateTime fromDate, DateTime toDate)
        {
            try
            {
                SetAuthHeader();
                var url = $"{_baseUrl}/Admin/GetFinancialData?fromDate={fromDate:yyyy-MM-dd}&toDate={toDate:yyyy-MM-dd}";
                var response = await _httpClient.GetAsync(url);
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ApiResponse<FinancialDataDto>>(content);
            }
            catch (Exception ex)
            {
                return new ApiResponse<FinancialDataDto>
                {
                    Status = false,
                    Message = $"Lỗi: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Get order statistics
        /// </summary>
        public async Task<ApiResponse<OrderStatsDto>> GetOrderStatsAsync(DateTime fromDate, DateTime toDate)
        {
            try
            {
                SetAuthHeader();
                var url = $"{_baseUrl}/Admin/GetOrderStats?fromDate={fromDate:yyyy-MM-dd}&toDate={toDate:yyyy-MM-dd}";
                var response = await _httpClient.GetAsync(url);
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ApiResponse<OrderStatsDto>>(content);
            }
            catch (Exception ex)
            {
                return new ApiResponse<OrderStatsDto>
                {
                    Status = false,
                    Message = $"Lỗi: {ex.Message}"
                };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // PRODUCTS ENDPOINTS
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Get products list
        /// </summary>
        public async Task<ApiResponse<List<ProductDto>>> GetProductsAsync(
            string keyword = null,
            string category = null,
            string status = null)
        {
            try
            {
                SetAuthHeader();
                var query = $"page={page}&pageSize={pageSize}";
                if (!string.IsNullOrEmpty(search)) query += $"&search={Uri.EscapeDataString(search)}";
                if (categoryId.HasValue) query += $"&categoryId={categoryId}";
                if (isActive.HasValue) query += $"&isActive={isActive}";

                var response = await _httpClient.GetAsync($"{_baseUrl}/Admin/Products/GetAll?{query}");
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ApiResponse<List<ProductDto>>>(content);
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<ProductDto>>
                {
                    Status = false,
                    Message = $"Lỗi: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Get product by ID
        /// </summary>
        public async Task<ApiResponse<ProductDto>> GetProductByIdAsync(int id)
        {
            try
            {
                SetAuthHeader();
                var response = await _httpClient.GetAsync($"{_baseUrl}/Admin/Products/GetById/{id}");
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ApiResponse<ProductDto>>(content);
            }
            catch (Exception ex)
            {
                return new ApiResponse<ProductDto>
                {
                    Status = false,
                    Message = $"Lỗi: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Create new product
        /// </summary>
        public async Task<ApiResponse<object>> CreateProductAsync(ProductDto product)
        {
            try
            {
                SetAuthHeader();
                var json = JsonConvert.SerializeObject(product);
                var httpContent = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_baseUrl}/Admin/Products/Create", httpContent);
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ApiResponse<object>>(content);
            }
            catch (Exception ex)
            {
                return new ApiResponse<object>
                {
                    Status = false,
                    Message = $"Lỗi: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Delete product
        /// </summary>
        public async Task<ApiResponse<object>> DeleteProductAsync(int id)
        {
            try
            {
                SetAuthHeader();
                var response = await _httpClient.DeleteAsync($"{_baseUrl}/Admin/Products/Delete/{id}");
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ApiResponse<object>>(content);
            }
            catch (Exception ex)
            {
                return new ApiResponse<object>
                {
                    Status = false,
                    Message = $"Lỗi: {ex.Message}"
                };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // ORDERS ENDPOINTS
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Get all orders with pagination
        /// </summary>
        public async Task<ApiResponse<List<OrderDto>>> GetOrdersAsync(
            int page = 1,
            int pageSize = 20,
            int? status = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            try
            {
                SetAuthHeader();
                var query = $"page={page}&pageSize={pageSize}";
                if (status.HasValue) query += $"&status={status}";
                if (fromDate.HasValue) query += $"&fromDate={fromDate:yyyy-MM-dd}";
                if (toDate.HasValue) query += $"&toDate={toDate:yyyy-MM-dd}";

                var response = await _httpClient.GetAsync($"{_baseUrl}/Admin/Orders/GetAll?{query}");
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ApiResponse<List<OrderDto>>>(content);
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<OrderDto>>
                {
                    Status = false,
                    Message = $"Lỗi: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Get order details
        /// </summary>
        public async Task<ApiResponse<OrderDto>> GetOrderDetailsAsync(int orderId)
        {
            try
            {
                SetAuthHeader();
                var response = await _httpClient.GetAsync($"{_baseUrl}/Admin/Orders/GetById/{orderId}");
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ApiResponse<OrderDto>>(content);
            }
            catch (Exception ex)
            {
                return new ApiResponse<OrderDto>
                {
                    Status = false,
                    Message = $"Lỗi: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Get order details
        /// </summary>
        public async Task<ApiResponse<OrderDetailDto>> GetOrderDetailsAsync(int orderId)
        {
            try
            {
                SetAuthHeader();
                var response = await _httpClient.GetAsync($"{_baseUrl}/Admin/Orders/GetById/{orderId}");
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ApiResponse<OrderDetailDto>>(content);
            }
            catch (Exception ex)
            {
                return new ApiResponse<OrderDetailDto>
                {
                    Status = false,
                    Message = $"Lỗi: {ex.Message}"
                };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // MEMBERS ENDPOINTS
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Get all members with pagination
        /// </summary>
        public async Task<ApiResponse<List<MemberDto>>> GetMembersAsync(
            int page = 1,
            int pageSize = 20,
            string search = "",
            bool? isActive = null)
        {
            try
            {
                SetAuthHeader();
                var query = $"page={page}&pageSize={pageSize}";
                if (!string.IsNullOrEmpty(search)) query += $"&search={Uri.EscapeDataString(search)}";
                if (isActive.HasValue) query += $"&isActive={isActive}";

                var response = await _httpClient.GetAsync($"{_baseUrl}/Admin/Members/GetAll?{query}");
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ApiResponse<List<MemberDto>>>(content);
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<MemberDto>>
                {
                    Status = false,
                    Message = $"Lỗi: {ex.Message}"
                };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // TRANSACTIONS ENDPOINTS
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Get all transactions
        /// </summary>
        public async Task<ApiResponse<List<TransactionDto>>> GetTransactionsAsync(
            int page = 1,
            int pageSize = 20,
            int? type = null,
            int? status = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            try
            {
                SetAuthHeader();
                var query = $"page={page}&pageSize={pageSize}";
                if (type.HasValue) query += $"&type={type}";
                if (status.HasValue) query += $"&status={status}";
                if (fromDate.HasValue) query += $"&fromDate={fromDate:yyyy-MM-dd}";
                if (toDate.HasValue) query += $"&toDate={toDate:yyyy-MM-dd}";

                var response = await _httpClient.GetAsync($"{_baseUrl}/Admin/Transactions/GetAll?{query}");
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ApiResponse<List<TransactionDto>>>(content);
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<TransactionDto>>
                {
                    Status = false,
                    Message = $"Lỗi: {ex.Message}"
                };
            }
        }
    }
}
