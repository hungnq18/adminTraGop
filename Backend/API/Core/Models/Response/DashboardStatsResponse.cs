namespace Core.Models.Response
{
    /// <summary>
    /// Response cho thống kê dashboard
    /// </summary>
    public class DashboardStatsResponse
    {
        public decimal Cash { get; set; }
        public decimal ShoppingPoints { get; set; }
        public decimal Commission { get; set; }
        public decimal TotalRevenue { get; set; }
        public int ReferralCount { get; set; }         // Số người giới thiệu
        public string ReferralLink { get; set; }       // Link giới thiệu
        public string QRCodeData { get; set; }         // Data QR code
    }
}

