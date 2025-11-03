using System;
using System.Collections.Generic;

namespace Core.Models.Response
{
    /// <summary>
    /// Response cho Invoice (Hóa đơn)
    /// </summary>
    public class InvoiceResponse
    {
        public int InvoiceId { get; set; }
        public string InvoiceCode { get; set; }
        public string UserId { get; set; }
        
        // Loại đơn hàng: tragop, doidiem, giasi
        public string InvoiceType { get; set; }
        public string InvoiceTypeName { get; set; }
        
        // Thông tin khách hàng
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerEmail { get; set; }
        public string ShippingAddress { get; set; }
        public string Ward { get; set; }
        public string District { get; set; }
        public string City { get; set; }
        public string FullAddress { get; set; }  // Helper
        
        // Giá tiền
        public decimal SubTotal { get; set; }
        public decimal ShippingFee { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalAmount { get; set; }
        
        // Trả góp (nếu là tragop)
        public int? InstallmentMonths { get; set; }
        public decimal? MonthlyPayment { get; set; }
        public decimal? DownPayment { get; set; }
        
        // Điểm (nếu là doidiem)
        public int? PointsUsed { get; set; }
        
        // Thanh toán
        public string PaymentMethod { get; set; }
        public string PaymentStatus { get; set; }
        public string PaymentStatusText { get; set; }
        public decimal PaidAmount { get; set; }
        
        // Trạng thái đơn hàng
        public string OrderStatus { get; set; }
        public string OrderStatusText { get; set; }
        
        // Giao hàng
        public string ShippingProvider { get; set; }
        public string TrackingNumber { get; set; }
        public DateTime? ShippedDate { get; set; }
        public DateTime? DeliveredDate { get; set; }
        
        // Ghi chú
        public string CustomerNote { get; set; }
        public string AdminNote { get; set; }
        
        // Audit
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        
        // Products (danh sách sản phẩm)
        public List<InvoiceProductResponse> Products { get; set; }
        
        public InvoiceResponse()
        {
            Products = new List<InvoiceProductResponse>();
        }
    }

    /// <summary>
    /// Response cho sản phẩm trong hóa đơn
    /// </summary>
    public class InvoiceProductResponse
    {
        public int InvoiceProductId { get; set; }
        public int InvoiceId { get; set; }
        public int ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public string SelectedAttributes { get; set; }
        public int? PointsUsed { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    /// <summary>
    /// Response cho danh sách Invoice
    /// </summary>
    public class InvoiceListResponse
    {
        public List<InvoiceResponse> Invoices { get; set; }
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        
        // Filter info
        public string InvoiceType { get; set; }
        public string OrderStatus { get; set; }
        public string PaymentStatus { get; set; }

        public InvoiceListResponse()
        {
            Invoices = new List<InvoiceResponse>();
        }
    }
}

