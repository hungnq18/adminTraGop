using System;

namespace Admin.Models.DTOs
{
    /// <summary>
    /// Generic API Response wrapper
    /// </summary>
    public class ApiResponse<T>
    {
        public bool Status { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
    }

    /// <summary>
    /// Login result
    /// </summary>
    public class LoginResultDto
    {
        public string Token { get; set; }
        public UserInfoDto UserInfo { get; set; }
    }

    public class UserInfoDto
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public bool IsAdmin { get; set; }
    }

    /// <summary>
    /// Dashboard statistics
    /// </summary>
    public class DashboardStatsDto
    {
        public int TotalUsers { get; set; }
        public int TotalOrders { get; set; }
        public int TotalProducts { get; set; }
        public decimal TotalRevenue { get; set; }
        public int PendingOrders { get; set; }
        public int PendingWithdrawals { get; set; }
        public decimal TodayRevenue { get; set; }
        public int TodayOrders { get; set; }
    }

    /// <summary>
    /// Financial data
    /// </summary>
    public class FinancialDataDto
    {
        public decimal TotalDeposit { get; set; }
        public decimal TotalWithdraw { get; set; }
        public decimal TotalTransfer { get; set; }
        public decimal PendingWithdraw { get; set; }
        public decimal NetProfit { get; set; }
        public decimal[] DailyRevenue { get; set; }
        public string[] DailyLabels { get; set; }
    }

    /// <summary>
    /// Order statistics
    /// </summary>
    public class OrderStatsDto
    {
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public int ProcessingOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int CancelledOrders { get; set; }
        public decimal TotalOrderValue { get; set; }
        public decimal AverageOrderValue { get; set; }
        public int[] DailyOrderCount { get; set; }
        public string[] DailyLabels { get; set; }
    }
}
