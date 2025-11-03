using System.Threading.Tasks;

namespace UTOTraGop.Services
{
    /// <summary>
    /// Notification API Service
    /// All methods return dynamic objects from Backend API
    /// </summary>
    public class NotificationApiService : ApiService
    {
        /// <summary>
        /// Get All Notifications
        /// Backend: GET /Notification/GetAll
        /// </summary>
        public async Task<dynamic> GetAllAsync(
            int page = 1,
            int pageSize = 20,
            bool? isRead = null,
            string type = null)
        {
            var url = $"/Notification/GetAll?page={page}&pageSize={pageSize}";
            if (isRead.HasValue) url += $"&isRead={isRead.Value.ToString().ToLower()}";
            if (!string.IsNullOrEmpty(type)) url += $"&type={type}";
            return await GetAsync(url);
        }

        /// <summary>
        /// Mark Notification as Read
        /// Backend: POST /Notification/MarkAsRead/{id}
        /// </summary>
        public async Task<dynamic> MarkAsReadAsync(int notificationId)
        {
            return await PostAsync($"/Notification/MarkAsRead/{notificationId}", null);
        }

        /// <summary>
        /// Mark All Notifications as Read
        /// Backend: POST /Notification/MarkAllAsRead
        /// </summary>
        public async Task<dynamic> MarkAllAsReadAsync()
        {
            return await PostAsync("/Notification/MarkAllAsRead", null);
        }

        /// <summary>
        /// Get Unread Count
        /// Backend: GET /Notification/GetUnreadCount
        /// </summary>
        public async Task<dynamic> GetUnreadCountAsync()
        {
            return await GetAsync("/Notification/GetUnreadCount");
        }
    }
}
