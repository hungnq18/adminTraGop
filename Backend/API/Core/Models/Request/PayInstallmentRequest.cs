namespace Core.Models.Request
{
    /// <summary>
    /// Request để thanh toán kỳ trả góp
    /// </summary>
    public class PayInstallmentRequest
    {
        public int InstallmentId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }  // Banking, Wallet, Cash...
        public string Note { get; set; }
    }
}

