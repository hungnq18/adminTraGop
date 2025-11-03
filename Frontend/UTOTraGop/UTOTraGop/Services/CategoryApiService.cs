using System.Threading.Tasks;

namespace UTOTraGop.Services
{
    /// <summary>
    /// Category API Service
    /// All methods return dynamic objects from Backend API
    /// </summary>
    public class CategoryApiService : ApiService
    {
        /// <summary>
        /// Get All Categories
        /// Backend: GET /ProductCategory/GetAll
        /// </summary>
        public async Task<dynamic> GetAllAsync()
        {
            return await GetAsync("/ProductCategory/GetAll");
        }

        /// <summary>
        /// Get Category Tree
        /// Backend: GET /ProductCategory/GetTree
        /// </summary>
        public async Task<dynamic> GetTreeAsync()
        {
            return await GetAsync("/ProductCategory/GetTree");
        }

        /// <summary>
        /// Get Root Categories
        /// Backend: GET /ProductCategory/GetRoot
        /// </summary>
        public async Task<dynamic> GetRootAsync()
        {
            return await GetAsync("/ProductCategory/GetRoot");
        }

        /// <summary>
        /// Get Category by ID
        /// Backend: GET /ProductCategory/GetById/{id}
        /// </summary>
        public async Task<dynamic> GetByIdAsync(int id)
        {
            return await GetAsync($"/ProductCategory/GetById/{id}");
        }

        /// <summary>
        /// Get Categories by Node
        /// Backend: GET /ProductCategory/GetByNode?categoryNode={node}
        /// </summary>
        public async Task<dynamic> GetByNodeAsync(string categoryNode, bool includeParent = false, bool? isActive = true)
        {
            var url = $"/ProductCategory/GetByNode?categoryNode={categoryNode}&includeParent={includeParent.ToString().ToLower()}";
            if (isActive.HasValue) url += $"&isActive={isActive.Value.ToString().ToLower()}";
            return await GetAsync(url);
        }
    }
}
