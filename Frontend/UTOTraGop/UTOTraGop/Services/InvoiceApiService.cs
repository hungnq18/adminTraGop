using System.Threading.Tasks;

namespace UTOTraGop.Services
{
    /// <summary>
    /// Invoice API Service
    /// All methods return dynamic objects from Backend API
    /// </summary>
    public class InvoiceApiService : ApiService
    {
        /// <summary>
        /// Get Invoices by User
        /// Backend: GET /Invoice/GetByUser
        /// </summary>
        public async Task<dynamic> GetByUserAsync(
            int page = 1,
            int pageSize = 20,
            string invoiceType = null,
            string orderStatus = null,
            string paymentStatus = null)
        {
            var url = $"/Invoice/GetByUser?page={page}&pageSize={pageSize}";
            if (!string.IsNullOrEmpty(invoiceType)) url += $"&invoiceType={invoiceType}";
            if (!string.IsNullOrEmpty(orderStatus)) url += $"&orderStatus={orderStatus}";
            if (!string.IsNullOrEmpty(paymentStatus)) url += $"&paymentStatus={paymentStatus}";
            return await GetAsync(url);
        }

        /// <summary>
        /// Get Invoice by ID
        /// Backend: GET /Invoice/GetById/{id}
        /// </summary>
        public async Task<dynamic> GetByIdAsync(int id)
        {
            return await GetAsync($"/Invoice/GetById/{id}");
        }

        /// <summary>
        /// Get All Invoices (Admin)
        /// Backend: GET /Invoice/GetAll
        /// </summary>
        public async Task<dynamic> GetAllAsync(
            int page = 1,
            int pageSize = 20,
            string invoiceType = null,
            string orderStatus = null,
            string paymentStatus = null)
        {
            var url = $"/Invoice/GetAll?page={page}&pageSize={pageSize}";
            if (!string.IsNullOrEmpty(invoiceType)) url += $"&invoiceType={invoiceType}";
            if (!string.IsNullOrEmpty(orderStatus)) url += $"&orderStatus={orderStatus}";
            if (!string.IsNullOrEmpty(paymentStatus)) url += $"&paymentStatus={paymentStatus}";
            return await GetAsync(url);
        }
    }
}
