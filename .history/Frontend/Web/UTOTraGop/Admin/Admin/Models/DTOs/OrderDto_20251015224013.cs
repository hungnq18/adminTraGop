using System;
using System.Collections.Generic;

namespace Admin.Models.DTOs
{
    /// <summary>
    /// Order list with pagination
    /// </summary>
    public class OrderListDto
    {
        public List<OrderDto> Orders { get; set; }
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    /// <summary>
    /// Order summary
    /// </summary>
    public class OrderDto
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public decimal TotalAmount { get; set; }
        public int Status { get; set; }
        public string StatusText { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public string ShippingAddress { get; set; }
        public string Phone { get; set; }
    }

    /// <summary>
    /// Order details with items
    /// </summary>
    public class OrderDetailDto
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public decimal TotalAmount { get; set; }
        public int Status { get; set; }
        public string StatusText { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public string ShippingAddress { get; set; }
        public string Note { get; set; }
        public List<OrderItemDto> Items { get; set; }
    }

    public class OrderItemDto
    {
        public int OrderItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal { get; set; }
    }
}
