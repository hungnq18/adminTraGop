using System.Collections.Generic;

namespace Core.Models.Response
{
    /// <summary>
    /// Response cho số dư ví
    /// </summary>
    public class BalanceResponse
    {
        public bool Status { get; set; }              // Tiền mặt
        public string Message { get; set; }    // Điểm mua sắm
        public List<BalanceResult> Result { get; set; }
    }
    public class BalanceResult
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Balance { get; set; }
    }
}

