using System;
using System.Collections.Generic;

namespace Core.Models.Response
{
    /// <summary>
    /// Response cho giao dịch
    /// </summary>
    public class TransactionResponse
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public string UserIdIncurred { get; set; }     // Người gửi/nhận
        public string UserNameIncurred { get; set; }   // Tên người gửi/nhận
        public int? TransactionType { get; set; }
        public string TransactionTypeName { get; set; }
        public int? WalletType { get; set; }
        public string WalletTypeName { get; set; }
        public int? CommissionType { get; set; }
        public decimal? Amount { get; set; }
        public decimal? Fee { get; set; }
        public decimal? NetPay { get; set; }
        public string Code { get; set; }
        public bool? Status { get; set; }
        public string StatusText { get; set; }
        public bool? IsConfirm { get; set; }
        public DateTime? DateCreate { get; set; }
    }

    public class TransactionListResponse
    {
        public List<TransactionResponse> Transactions { get; set; }
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }

        public TransactionListResponse()
        {
            Transactions = new List<TransactionResponse>();
        }
    }
}

