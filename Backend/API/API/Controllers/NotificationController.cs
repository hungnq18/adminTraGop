using Core;
using Core.Models.Response;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        // ═══════════════════════════════════════════════════════════════
        // GET ALL - Lấy danh sách thông báo
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy danh sách thông báo của user
        /// NOTE: Tạm thời return mock data vì chưa có bảng Notifications trong database
        /// TODO: Tạo bảng Notifications trong database
        /// </summary>
        [HttpGet("GetAll")]
        public DefaultResponse GetAll(
            [FromHeader] string Authorization,
            [FromQuery] bool? isRead = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return new DefaultResponse { Status = false, Message = "Token không được để trống." };

                var token = Authorization.Replace("Bearer ", "");
                using var db = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities();
                var userInfo = C_User.GetUserByToken(db, token);

                if (!userInfo.Status)
                    return new DefaultResponse { Status = false, Message = userInfo.Message };

                var user = userInfo.Result;

                // TODO: Replace with actual database query when Notifications table is created
                var mockNotifications = GenerateMockNotifications(user.Id);

                // Filter by isRead
                var filteredNotifications = isRead.HasValue
                    ? mockNotifications.Where(n => n.IsRead == isRead.Value).ToList()
                    : mockNotifications;

                var totalCount = filteredNotifications.Count;
                var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                var pagedNotifications = filteredNotifications
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var result = new NotificationListResponse
                {
                    Notifications = pagedNotifications,
                    TotalCount = totalCount,
                    UnreadCount = mockNotifications.Count(n => !n.IsRead),
                    Page = page,
                    PageSize = pageSize,
                    TotalPages = totalPages
                };

                return new DefaultResponse
                {
                    Status = true,
                    Message = "Lấy danh sách thông báo thành công",
                    Result = result
                };
            }
            catch (Exception ex)
            {
                return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // MARK AS READ - Đánh dấu đã đọc
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Đánh dấu thông báo là đã đọc
        /// NOTE: Tạm thời return success vì chưa có bảng Notifications
        /// </summary>
        [HttpPost("MarkAsRead/{id}")]
        public DefaultResponse MarkAsRead(
            [FromHeader] string Authorization,
            int id)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return new DefaultResponse { Status = false, Message = "Token không được để trống." };

                var token = Authorization.Replace("Bearer ", "");
                using var db = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities();
                var userInfo = C_User.GetUserByToken(db, token);

                if (!userInfo.Status)
                    return new DefaultResponse { Status = false, Message = userInfo.Message };

                var user = userInfo.Result;

                // TODO: Update Notifications table when created
                // var notification = db.Notifications.FirstOrDefault(n => 
                //     n.NotificationId == id && 
                //     n.UserId == user.Id);
                //     
                //     if (notification == null)
                //         return new DefaultResponse { Status = false, Message = "Không tìm thấy thông báo." };
                //     
                //     notification.IsRead = true;
                //     notification.ReadDate = DateTime.Now;
                //     db.SaveChanges();
                // }

                return new DefaultResponse
                {
                    Status = true,
                    Message = "Đánh dấu đã đọc thành công"
                };
            }
            catch (Exception ex)
            {
                return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // MARK ALL AS READ - Đánh dấu tất cả đã đọc
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Đánh dấu tất cả thông báo là đã đọc
        /// </summary>
        [HttpPost("MarkAllAsRead")]
        public DefaultResponse MarkAllAsRead([FromHeader] string Authorization)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return new DefaultResponse { Status = false, Message = "Token không được để trống." };

                var token = Authorization.Replace("Bearer ", "");
                using var db = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities();
                var userInfo = C_User.GetUserByToken(db, token);

                if (!userInfo.Status)
                    return new DefaultResponse { Status = false, Message = userInfo.Message };

                var user = userInfo.Result;

                // TODO: Update all notifications when table is created
                // var notifications = db.Notifications
                //     .Where(n => n.UserId == user.Id && !n.IsRead)
                //     .ToList();
                //     
                //     foreach (var notification in notifications)
                //     {
                //         notification.IsRead = true;
                //         notification.ReadDate = DateTime.Now;
                //     }
                //     
                //     db.SaveChanges();
                // }

                return new DefaultResponse
                {
                    Status = true,
                    Message = "Đánh dấu tất cả đã đọc thành công"
                };
            }
            catch (Exception ex)
            {
                return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET UNREAD COUNT - Lấy số lượng thông báo chưa đọc
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy số lượng thông báo chưa đọc
        /// </summary>
        [HttpGet("GetUnreadCount")]
        public DefaultResponse GetUnreadCount([FromHeader] string Authorization)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return new DefaultResponse { Status = false, Message = "Token không được để trống." };

                var token = Authorization.Replace("Bearer ", "");
                using var db = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities();
                var userInfo = C_User.GetUserByToken(db, token);

                if (!userInfo.Status)
                    return new DefaultResponse { Status = false, Message = userInfo.Message };

                var user = userInfo.Result;

                // TODO: Count from database when table is created
                var mockNotifications = GenerateMockNotifications(user.Id);
                var unreadCount = mockNotifications.Count(n => !n.IsRead);

                return new DefaultResponse
                {
                    Status = true,
                    Message = "Lấy số lượng thông báo chưa đọc thành công",
                    Result = new { UnreadCount = unreadCount }
                };
            }
            catch (Exception ex)
            {
                return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // HELPER METHODS
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Generate mock notifications (temporary until database table is created)
        /// </summary>
        private List<NotificationResponse> GenerateMockNotifications(string userId)
        {
            var now = DateTime.Now;

            return new List<NotificationResponse>
            {
                new NotificationResponse
                {
                    NotificationId = 1,
                    Title = "Đơn hàng đã được xác nhận",
                    Message = "Đơn hàng #INV20251008001 đã được xác nhận và đang được chuẩn bị.",
                    Type = "Success",
                    Icon = "fas fa-check-circle",
                    IsRead = false,
                    CreatedDate = now.AddMinutes(-30),
                    TimeAgo = "30 phút trước"
                },
                new NotificationResponse
                {
                    NotificationId = 2,
                    Title = "Kỳ trả góp sắp đến hạn",
                    Message = "Kỳ 3/12 của đơn hàng iPhone 15 Pro Max sẽ đến hạn vào 15/10/2025.",
                    Type = "Warning",
                    Icon = "fas fa-exclamation-triangle",
                    IsRead = false,
                    CreatedDate = now.AddHours(-2),
                    TimeAgo = "2 giờ trước"
                },
                new NotificationResponse
                {
                    NotificationId = 3,
                    Title = "Nạp tiền thành công",
                    Message = "Bạn đã nạp thành công 5,000,000đ vào ví.",
                    Type = "Success",
                    Icon = "fas fa-wallet",
                    IsRead = true,
                    CreatedDate = now.AddDays(-1),
                    TimeAgo = "1 ngày trước"
                },
                new NotificationResponse
                {
                    NotificationId = 4,
                    Title = "KYC đã được xác minh",
                    Message = "Hồ sơ xác minh của bạn đã được phê duyệt.",
                    Type = "Success",
                    Icon = "fas fa-user-check",
                    IsRead = true,
                    CreatedDate = now.AddDays(-3),
                    TimeAgo = "3 ngày trước"
                },
                new NotificationResponse
                {
                    NotificationId = 5,
                    Title = "Chương trình khuyến mãi mới",
                    Message = "Giảm giá 20% cho tất cả sản phẩm điện thoại trong tuần này!",
                    Type = "Info",
                    Icon = "fas fa-gift",
                    IsRead = true,
                    CreatedDate = now.AddDays(-5),
                    TimeAgo = "5 ngày trước"
                }
            };
        }
    }
}

