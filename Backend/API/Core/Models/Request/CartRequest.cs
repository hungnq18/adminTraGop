namespace Core.Models.Request
{
    /// <summary>
    /// Request để thêm sản phẩm vào giỏ hàng
    /// </summary>
    public class AddToCartRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public string SelectedAttributes { get; set; }  // JSON: {"color":"Đỏ", "size":"M"}
        public int CartType { get; set; }            // tragop, doidiem, giasi
    }

    /// <summary>
    /// Request để cập nhật số lượng
    /// </summary>
    public class UpdateCartItemRequest
    {
        public int CartId { get; set; }
        public int Quantity { get; set; }
    }
}

