using System;
using System.Collections.Generic;

namespace Core.Models.Response
{
    /// <summary>
    /// Response cho thông báo
    /// (Tạm thời dùng mock data vì chưa có bảng Notifications trong database)
    /// </summary>
    public class NotificationResponse
    {
        public int NotificationId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string Type { get; set; }  // Info, Success, Warning, Error
        public string Icon { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedDate { get; set; }
        public string TimeAgo { get; set; }  // "5 phút trước", "2 giờ trước"
    }

    /// <summary>
    /// Response cho danh sách thông báo
    /// </summary>
    public class NotificationListResponse
    {
        public List<NotificationResponse> Notifications { get; set; }
        public int TotalCount { get; set; }
        public int UnreadCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }

        public NotificationListResponse()
        {
            Notifications = new List<NotificationResponse>();
        }
    }
}

