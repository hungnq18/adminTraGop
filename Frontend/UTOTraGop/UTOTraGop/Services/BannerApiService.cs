using System.Threading.Tasks;

namespace UTOTraGop.Services
{
    /// <summary>
    /// Banner API Service
    /// All methods return dynamic objects from Backend API
    /// </summary>
    public class BannerApiService : ApiService
    {
        /// <summary>
        /// Get Active Banners
        /// Backend: GET /Banner/GetActive
        /// </summary>
        public async Task<dynamic> GetActiveAsync()
        {
            return await GetAsync("/Banner/GetActive");
        }

        /// <summary>
        /// Get Banners by Position
        /// Backend: GET /Banner/GetByPosition?position={position}
        /// </summary>
        public async Task<dynamic> GetByPositionAsync(string position)
        {
            return await GetAsync($"/Banner/GetByPosition?position={position}");
        }

        /// <summary>
        /// Get All Banners
        /// Backend: GET /Banner/GetAll
        /// </summary>
        public async Task<dynamic> GetAllAsync(bool? isActive = null)
        {
            var url = "/Banner/GetAll";
            if (isActive.HasValue) url += $"?isActive={isActive.Value.ToString().ToLower()}";
            return await GetAsync(url);
        }

        /// <summary>
        /// Get Banner by ID
        /// Backend: GET /Banner/GetById/{id}
        /// </summary>
        public async Task<dynamic> GetByIdAsync(int id)
        {
            return await GetAsync($"/Banner/GetById/{id}");
        }

        /// <summary>
        /// Increase Banner View Count
        /// Backend: POST /Banner/IncreaseView/{id}
        /// </summary>
        public async Task<dynamic> IncreaseViewAsync(int id)
        {
            return await PostAsync($"/Banner/IncreaseView/{id}", null);
        }

        /// <summary>
        /// Increase Banner Click Count
        /// Backend: POST /Banner/IncreaseClick/{id}
        /// </summary>
        public async Task<dynamic> IncreaseClickAsync(int id)
        {
            return await PostAsync($"/Banner/IncreaseClick/{id}", null);
        }
    }
}
