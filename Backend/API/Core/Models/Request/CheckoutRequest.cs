namespace Core.Models.Request
{
    /// <summary>
    /// Request để tạo đơn hàng từ giỏ
    /// </summary>
    public class CreateOrderRequest
    {
        public string CartType { get; set; }            // tragop, doidiem, giasi
        
        // Thông tin khách hàng
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerEmail { get; set; }
        public string ShippingAddress { get; set; }
        public string Ward { get; set; }
        public string District { get; set; }
        public string City { get; set; }
        
        // Thông tin trả góp (nếu là tragop)
        public int? InstallmentMonths { get; set; }     // 6, 12, 24, 36...
        public decimal? DownPaymentPercent { get; set; } // 40, 50, 60 (%)
        
        // Thanh toán
        public int PaymentMethod { get; set; }       // COD, Banking, Wallet... // bắt buộc dùng Enum, sủa lại
        public int? WalletType { get; set; }         // 0: Ví tiền mặt, 1: Ví mua hàng, 2: Ví điểm (nếu chọn Wallet)

        // Ghi chú
        public string CustomerNote { get; set; }
    }

    /// <summary>
    /// Request để tính toán kỳ trả góp
    /// </summary>
    public class CalculateInstallmentRequest
    {
        public decimal TotalAmount { get; set; }
        public int InstallmentMonths { get; set; }
        public decimal DownPaymentPercent { get; set; }
    }

    /// <summary>
    /// Request để tính phí ship
    /// </summary>
    public class CalculateShippingRequest
    {
        public string City { get; set; }
        public string District { get; set; }
        public decimal TotalAmount { get; set; }
    }
}

