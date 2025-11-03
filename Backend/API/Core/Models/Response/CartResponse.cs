using System;
using System.Collections.Generic;

namespace Core.Models.Response
{
    /// <summary>
    /// Response cho item trong giỏ hàng
    /// </summary>
    public class CartItemResponse
    {
        public int CartId { get; set; }
        public string UserId { get; set; }
        public int ProductId { get; set; }
        
        // Thông tin sản phẩm (snapshot)
        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public string ProductImage { get; set; }
        public decimal Price { get; set; }
        
        // Số lượng
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        
        // Thuộc tính đã chọn
        public string SelectedAttributes { get; set; }
        
        // Loại giỏ hàng
        public int CartType { get; set; }
        public string CartTypeName { get; set; }
        
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }

    /// <summary>
    /// Response cho giỏ hàng (bao gồm danh sách items và tổng tiền)
    /// </summary>
    public class CartResponse
    {
        public List<CartItemResponse> Items { get; set; }
        public int CartType { get; set; }
        public string CartTypeName { get; set; }
        
        // Tổng kết
        public int TotalItems { get; set; }
        public decimal SubTotal { get; set; }
        public decimal ShippingFee { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalAmount { get; set; }

        public CartResponse()
        {
            Items = new List<CartItemResponse>();
        }
    }
}

