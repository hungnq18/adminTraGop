using System;
using System.Collections.Generic;

namespace Core.Models.Response
{
    /// <summary>
    /// Response cho tính toán trả góp
    /// </summary>
    public class InstallmentCalculationResponse
    {
        public decimal TotalAmount { get; set; }
        public int InstallmentMonths { get; set; }
        public decimal DownPaymentPercent { get; set; }
        public decimal DownPayment { get; set; }
        public decimal RemainingAmount { get; set; }
        public decimal MonthlyPayment { get; set; }
        public List<InstallmentPeriod> Periods { get; set; }

        public InstallmentCalculationResponse()
        {
            Periods = new List<InstallmentPeriod>();
        }
    }

    public class InstallmentPeriod
    {
        public int PeriodNumber { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        public string DueDateText { get; set; }
    }

    /// <summary>
    /// Response cho validate cart trước khi checkout
    /// </summary>
    public class CartValidationResponse
    {
        public bool IsValid { get; set; }
        public List<string> Errors { get; set; }
        public List<string> Warnings { get; set; }
        public decimal SubTotal { get; set; }
        public decimal ShippingFee { get; set; }
        public decimal TotalAmount { get; set; }

        public CartValidationResponse()
        {
            Errors = new List<string>();
            Warnings = new List<string>();
        }
    }

    /// <summary>
    /// Response cho phí ship
    /// </summary>
    public class ShippingFeeResponse
    {
        public decimal Fee { get; set; }
        public string EstimatedDelivery { get; set; }
        public string ShippingProvider { get; set; }
    }
}

