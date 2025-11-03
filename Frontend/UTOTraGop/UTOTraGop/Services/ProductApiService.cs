using System.Threading.Tasks;

namespace UTOTraGop.Services
{
    /// <summary>
    /// Product API Service
    /// All methods return dynamic objects from Backend API
    /// </summary>
    public class ProductApiService : ApiService
    {
        /// <summary>
        /// Get All Products
        /// Backend: GET /Product/GetAll
        /// </summary>
        public async Task<dynamic> GetAllAsync(
            int page = 1, 
            int pageSize = 20, 
            string sortBy = null,
            string sortOrder = null,
            bool? isActive = null)
        {
            var url = $"/Product/GetAll?page={page}&pageSize={pageSize}";
            if (!string.IsNullOrEmpty(sortBy)) url += $"&sortBy={sortBy}";
            if (!string.IsNullOrEmpty(sortOrder)) url += $"&sortOrder={sortOrder}";
            if (isActive.HasValue) url += $"&isActive={isActive.Value.ToString().ToLower()}";
            return await GetAsync(url);
        }

        /// <summary>
        /// Get Product by ID
        /// </summary>
        public async Task<dynamic> GetByIdAsync(int id)
        {
            return await GetAsync($"/Product/GetById/{id}");
        }

        /// <summary>
        /// Get Products by Category
        /// Backend: GET /Product/GetByCategory?categoryNode={node}
        /// </summary>
        public async Task<dynamic> GetByCategoryAsync(string categoryNode, int page = 1, int pageSize = 20, string sortBy = null, string sortOrder = null)
        {
            var url = $"/Product/GetByCategory?categoryNode={categoryNode}&page={page}&pageSize={pageSize}";
            if (!string.IsNullOrEmpty(sortBy)) url += $"&sortBy={sortBy}";
            if (!string.IsNullOrEmpty(sortOrder)) url += $"&sortOrder={sortOrder}";
            return await GetAsync(url);
        }

        /// <summary>
        /// Get Installment Products
        /// Backend: GET /Product/GetInstallment
        /// </summary>
        public async Task<dynamic> GetInstallmentAsync(
            int page = 1,
            int pageSize = 12,
            string sortBy = "date",
            string sortOrder = "DESC")
        {
            var url = $"/Product/GetInstallment?page={page}&pageSize={pageSize}&sortBy={sortBy}&sortOrder={sortOrder}";
            return await GetAsync(url);
        }

        /// <summary>
        /// Get Points Exchange Products
        /// Backend: GET /Product/GetPointsExchange
        /// </summary>
        public async Task<dynamic> GetPointsExchangeAsync(
            int page = 1,
            int pageSize = 12,
            string sortBy = "date",
            string sortOrder = "DESC")
        {
            var url = $"/Product/GetPointsExchange?page={page}&pageSize={pageSize}&sortBy={sortBy}&sortOrder={sortOrder}";
            return await GetAsync(url);
        }

        /// <summary>
        /// Get Wholesale Products
        /// Backend: GET /Product/GetWholesale
        /// </summary>
        public async Task<dynamic> GetWholesaleAsync(
            int page = 1,
            int pageSize = 12,
            string sortBy = "date",
            string sortOrder = "DESC")
        {
            var url = $"/Product/GetWholesale?page={page}&pageSize={pageSize}&sortBy={sortBy}&sortOrder={sortOrder}";
            return await GetAsync(url);
        }

        /// <summary>
        /// Get Featured Products
        /// </summary>
        public async Task<dynamic> GetFeaturedAsync(int limit = 10)
        {
            return await GetAsync($"/Product/GetFeatured?pageSize={limit}");
        }

        /// <summary>
        /// Get Hot Products
        /// </summary>
        public async Task<dynamic> GetHotAsync(int limit = 10)
        {
            return await GetAsync($"/Product/GetHot?pageSize={limit}");
        }

        /// <summary>
        /// Get New Products
        /// </summary>
        public async Task<dynamic> GetNewAsync(int limit = 10)
        {
            return await GetAsync($"/Product/GetNew?pageSize={limit}");
        }

        /// <summary>
        /// Search Products
        /// Backend: GET /Product/Search
        /// </summary>
        public async Task<dynamic> SearchAsync(
            string keyword,
            int page = 1,
            int pageSize = 20,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            string categoryNode = null,
            string sortBy = null,
            string sortOrder = null)
        {
            var url = $"/Product/Search?keyword={keyword}&page={page}&pageSize={pageSize}";
            if (minPrice.HasValue) url += $"&minPrice={minPrice.Value}";
            if (maxPrice.HasValue) url += $"&maxPrice={maxPrice.Value}";
            if (!string.IsNullOrEmpty(categoryNode)) url += $"&categoryNode={categoryNode}";
            if (!string.IsNullOrEmpty(sortBy)) url += $"&sortBy={sortBy}";
            if (!string.IsNullOrEmpty(sortOrder)) url += $"&sortOrder={sortOrder}";
            return await GetAsync(url);
        }

        /// <summary>
        /// Increase Product View Count
        /// Backend: POST /Product/IncreaseView/{id}
        /// </summary>
        public async Task<dynamic> IncreaseViewAsync(int id)
        {
            return await PostAsync($"/Product/IncreaseView/{id}", null);
        }

        /// <summary>
        /// Calculate Product Installment Options
        /// Backend: GET /Product/CalculateProductInstallment/{productId}
        /// Returns all installment options (40%, 50%, 60%) for the product
        /// </summary>
        public async Task<dynamic> CalculateProductInstallmentAsync(int productId)
        {
            return await GetAsync($"/Product/CalculateProductInstallment/{productId}");
        }
    }
}
