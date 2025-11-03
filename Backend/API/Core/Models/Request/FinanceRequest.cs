namespace Core.Models.Request
{
    /// <summary>
    /// Request cho nạp tiền
    /// </summary>
    public class DepositRequest
    {
        public decimal Amount { get; set; }
        public string BankName { get; set; }
        public string BankAccount { get; set; }
        public string TransactionRef { get; set; }  // Mã giao dịch ngân hàng
        public string Note { get; set; }
    }

    /// <summary>
    /// Request cho rút tiền
    /// </summary>
    public class WithdrawRequest
    {
        public decimal Amount { get; set; }
        public int WalletType { get; set; }  // Cash or Shopping
        public string BankName { get; set; }
        public string BankAccount { get; set; }
        public string BankAccountName { get; set; }
        public string Note { get; set; }
    }

    /// <summary>
    /// Request cho chuyển đổi điểm
    /// </summary>
    public class TransferPointsRequest
    {
        public decimal Amount { get; set; }
        public string Note { get; set; }
    }
}

