using System;
using System.Collections.Generic;

namespace Admin.Models.DTOs
{
    /// <summary>
    /// Transaction list with pagination
    /// </summary>
    public class TransactionListDto
    {
        public List<TransactionDto> Transactions { get; set; }
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    /// <summary>
    /// Transaction details
    /// </summary>
    public class TransactionDto
    {
        public int TransactionId { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public int Type { get; set; }
        public string TypeText { get; set; }
        public decimal Amount { get; set; }
        public int Status { get; set; }
        public string StatusText { get; set; }
        public DateTime TransactionDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public string Description { get; set; }
        public string BankName { get; set; }
        public string BankAccount { get; set; }
        public string BankAccountName { get; set; }
    }
}
