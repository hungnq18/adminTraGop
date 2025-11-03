using System;
using System.Collections.Generic;

namespace Core.Models.Response
{
    /// <summary>
    /// Response cho kỳ trả góp
    /// </summary>
    public class InstallmentResponse
    {
        public int InstallmentId { get; set; }
        public int InvoiceId { get; set; }
        public string InvoiceCode { get; set; }  // From JOIN
        public string UserId { get; set; }
        
        // Kỳ trả góp
        public int InstallmentNumber { get; set; }
        public int TotalInstallments { get; set; }
        public string InstallmentText { get; set; }  // "Kỳ 3/12"
        
        // Số tiền
        public decimal Amount { get; set; }
        public decimal LateFee { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount { get; set; }  // Amount + LateFee - PaidAmount
        
        // Ngày hạn
        public DateTime DueDate { get; set; }
        public DateTime? PaidDate { get; set; }
        public int DaysOverdue { get; set; }  // Số ngày quá hạn (nếu > 0)
        
        // Trạng thái
        public string Status { get; set; }
        public string StatusText { get; set; }
        
        // Thanh toán
        public string PaymentMethod { get; set; }
        public string TransactionRef { get; set; }
        
        // Ghi chú
        public string Note { get; set; }
        
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

    /// <summary>
    /// Response cho danh sách Installment
    /// </summary>
    public class InstallmentListResponse
    {
        public List<InstallmentResponse> Installments { get; set; }
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        
        // Summary
        public decimal TotalAmount { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalRemaining { get; set; }
        public int PendingCount { get; set; }
        public int PaidCount { get; set; }
        public int OverdueCount { get; set; }

        public InstallmentListResponse()
        {
            Installments = new List<InstallmentResponse>();
        }
    }
}

