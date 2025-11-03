using Core;
using Core.Models.Request;
using Core.Models.Response;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        // ═══════════════════════════════════════════════════════════════
        // GET BY USER - Lấy giỏ hàng của user
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy giỏ hàng của user theo loại (tragop, doidiem, giasi)
        /// </summary>
        [HttpGet("GetByUser")]
        public DefaultResponse GetByUser(
            [FromHeader] string Authorization,
            [FromQuery] int cartType) // tragop, doidiem, giasi
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return new DefaultResponse { Status = false, Message = "Token không được để trống." };

                var token = Authorization.Replace("Bearer ", "");
                using var de = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities(); // chú ý false, false để tắt lazy loading, tránh ghi đè
                var userInfo = C_User.GetUserByToken(de, token);

                if (!userInfo.Status)
                    return new DefaultResponse { Status = false, Message = userInfo.Message };
                var user = userInfo.Result;
                if (cartType < 0)
                    return new DefaultResponse { Status = false, Message = "CartType không được để trống." };

                // Validate cart type
                if (cartType >= Enum_CartType.Label.Count)
                    return new DefaultResponse { Status = false, Message = "CartType chỉ được là: tragop, doidiem, giasi" };

                {
                    var cartItems = de.Cart
                        .Where(c => c.UserId == user.Id && c.CartType == cartType)
                        .OrderByDescending(c => c.CreatedDate)
                        .ToList();

                    var cartItemResponses = cartItems.Select(c => new CartItemResponse
                    {
                        CartId = c.CartId,
                        UserId = c.UserId,
                        ProductId = c.ProductId,
                        ProductName = c.ProductName,
                        ProductCode = c.ProductCode,
                        ProductImage = c.ProductImage,
                        Price = c.Price,
                        Quantity = c.Quantity,
                        TotalPrice = c.TotalPrice,
                        SelectedAttributes = c.SelectedAttributes,
                        CartType = c.CartType,
                        CartTypeName = Enum_CartType.Label[c.CartType],
                        CreatedDate = c.CreatedDate ?? DateTime.Now,
                        UpdatedDate = c.UpdatedDate ?? DateTime.Now
                    }).ToList();

                    var response = new CartResponse
                    {
                        Items = cartItemResponses,
                        CartType = cartType,
                        CartTypeName = Enum_CartType.Label[cartType],
                        TotalItems = cartItemResponses.Count,
                        SubTotal = cartItemResponses.Sum(i => i.TotalPrice),
                        ShippingFee = 0, // TODO: Calculate shipping fee
                        Discount = 0,    // TODO: Calculate discount
                        TotalAmount = cartItemResponses.Sum(i => i.TotalPrice)
                    };

                    return new DefaultResponse
                    {
                        Status = true,
                        Message = "Lấy giỏ hàng thành công",
                        Result = response
                    };
                }
            }
            catch (Exception ex)
            {
                return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // ADD ITEM - Thêm sản phẩm vào giỏ hàng
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Thêm sản phẩm vào giỏ hàng
        /// </summary>
        [HttpPost("AddItem")]
        public DefaultResponse AddItem(
            [FromHeader] string Authorization,
            [FromForm] AddToCartRequest model)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return new DefaultResponse { Status = false, Message = "Token không được để trống." };

                var token = Authorization.Replace("Bearer ", "");
                using var de = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main) : new DataEntities(); // chú ý false, false bỏ để add item
                var userInfo = C_User.GetUserByToken(de, token);

                if (!userInfo.Status)
                    return new DefaultResponse { Status = false, Message = userInfo.Message };
                // Validation
                if (model.ProductId <= 0)
                    return new DefaultResponse { Status = false, Message = "ProductId không hợp lệ." };

                if (model.Quantity <= 0)
                    return new DefaultResponse { Status = false, Message = "Số lượng phải lớn hơn 0." };

                if (model.CartType < 0)
                    return new DefaultResponse { Status = false, Message = "CartType không được để trống." };

                // Validate cart type
                if (model.CartType >= Enum_CartType.Label.Count)
                    return new DefaultResponse { Status = false, Message = "CartType chỉ được là: tragop, doidiem, giasi" };

                {
                    // Get product info
                    var product = de.Products.FirstOrDefault(p => p.ProductId == model.ProductId && p.IsActive == true);
                    if (product == null)
                        return new DefaultResponse { Status = false, Message = "Không tìm thấy sản phẩm hoặc sản phẩm không còn bán." };

                    // Check stock
                    if (product.StockQty < model.Quantity)
                        return new DefaultResponse { Status = false, Message = $"Sản phẩm chỉ còn {product.StockQty} {product.Unit}." };

                    // Check if product supports this cart type
                    if (model.CartType == Enum_CartType.TraGop && product.IsInstallment != true)
                        return new DefaultResponse { Status = false, Message = "Sản phẩm này không hỗ trợ trả góp." };

                    if (model.CartType == Enum_CartType.DoiDiem && product.IsPointsExchange != true)
                        return new DefaultResponse { Status = false, Message = "Sản phẩm này không hỗ trợ đổi điểm." };

                    if (model.CartType == Enum_CartType.GiaSi && product.IsWholesale != true)
                        return new DefaultResponse { Status = false, Message = "Sản phẩm này không bán sỉ." };

                    // Check wholesale minimum quantity
                    if (model.CartType == Enum_CartType.GiaSi && product.MinWholesaleQty.HasValue && model.Quantity < product.MinWholesaleQty.Value)
                        return new DefaultResponse { Status = false, Message = $"Số lượng mua sỉ tối thiểu là {product.MinWholesaleQty.Value} {product.Unit}." };

                    // Determine price based on cart type
                    decimal price = product.SalePrice ?? product.Price;
                    if (model.CartType == Enum_CartType.TraGop && product.InstallmentPrice.HasValue)
                        price = product.InstallmentPrice.Value;
                    else if (model.CartType == Enum_CartType.DoiDiem && product.PointsPrice.HasValue)
                        price = product.PointsPrice.Value;
                    else if (model.CartType == Enum_CartType.GiaSi && product.WholesalePrice.HasValue)
                        price = product.WholesalePrice.Value;

                    var user = userInfo.Result;
                    // Check if item already exists in cart with same attributes
                    var existingItem = de.Cart.FirstOrDefault(c => 
                        c.UserId == user.Id && 
                        c.ProductId == model.ProductId && 
                        c.CartType == model.CartType &&
                        c.SelectedAttributes == model.SelectedAttributes);

                    if (existingItem != null)
                    {
                        // Update quantity
                        existingItem.Quantity += model.Quantity;
                        existingItem.TotalPrice = existingItem.Quantity * existingItem.Price;
                        existingItem.UpdatedDate = DateTime.Now;
                    }
                    else
                    {
                        // Add new item
                        var cartItem = new Cart
                        {
                            UserId = user.Id,
                            ProductId = model.ProductId,
                            ProductName = product.ProductName,
                            ProductCode = product.ProductCode,
                            ProductImage = product.MainImage,
                            Price = price,
                            Quantity = model.Quantity,
                            TotalPrice = price * model.Quantity,
                            SelectedAttributes = model.SelectedAttributes,
                            CartType = model.CartType,
                            CreatedDate = DateTime.Now,
                            UpdatedDate = DateTime.Now
                        };

                        de.Cart.Add(cartItem);
                    }

                    de.SaveChanges();

                    // Get cart count
                    var cartCount = de.Cart.Where(c => c.UserId == user.Id && c.CartType == model.CartType).Sum(c => c.Quantity);

                    return new DefaultResponse
                    {
                        Status = true,
                        Message = "Thêm vào giỏ hàng thành công",
                        Result = new { CartCount = cartCount }
                    };
                }
            }
            catch (Exception ex)
            {
                return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // UPDATE QUANTITY - Cập nhật số lượng
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Cập nhật số lượng sản phẩm trong giỏ hàng
        /// </summary>
        [HttpPut("UpdateQuantity")]
        public DefaultResponse UpdateQuantity(
            [FromHeader] string Authorization,
            [FromForm] UpdateCartItemRequest model)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return new DefaultResponse { Status = false, Message = "Token không được để trống." };

                var token = Authorization.Replace("Bearer ", "");
                using var de = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main) : new DataEntities(); // chú ý false, false bỏ để add item
                var userInfo = C_User.GetUserByToken(de, token);

                if (!userInfo.Status)
                    return new DefaultResponse { Status = false, Message = userInfo.Message };

                if (model.Quantity <= 0)
                    return new DefaultResponse { Status = false, Message = "Số lượng phải lớn hơn 0." };

                {
                    var user = userInfo.Result;
                    var cartItem = de.Cart.FirstOrDefault(c => c.CartId == model.CartId && c.UserId == user.Id);
                    if (cartItem == null)
                        return new DefaultResponse { Status = false, Message = "Không tìm thấy sản phẩm trong giỏ hàng." };

                    // Check stock
                    var product = de.Products.FirstOrDefault(p => p.ProductId == cartItem.ProductId);
                    if (product != null && product.StockQty < model.Quantity)
                        return new DefaultResponse { Status = false, Message = $"Sản phẩm chỉ còn {product.StockQty} {product.Unit}." };

                    cartItem.Quantity = model.Quantity;
                    cartItem.TotalPrice = cartItem.Price * model.Quantity;
                    cartItem.UpdatedDate = DateTime.Now;

                    de.SaveChanges();

                    return new DefaultResponse
                    {
                        Status = true,
                        Message = "Cập nhật số lượng thành công",
                        Result = new
                        {
                            cartItem.CartId,
                            cartItem.Quantity,
                            cartItem.TotalPrice
                        }
                    };
                }
            }
            catch (Exception ex)
            {
                return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // REMOVE ITEM - Xóa sản phẩm khỏi giỏ hàng
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Xóa sản phẩm khỏi giỏ hàng
        /// </summary>
        [HttpDelete("RemoveItem/{cartId}")]
        public DefaultResponse RemoveItem(
            [FromHeader] string Authorization,
            int cartId)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return new DefaultResponse { Status = false, Message = "Token không được để trống." };

                var token = Authorization.Replace("Bearer ", "");
                using var de = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main) : new DataEntities(); // chú ý false, false bỏ để add item
                var userInfo = C_User.GetUserByToken(de, token);

                if (!userInfo.Status)
                    return new DefaultResponse { Status = false, Message = userInfo.Message };

                {
                    var user = userInfo.Result;
                    var cartItem = de.Cart.FirstOrDefault(c => c.CartId == cartId && c.UserId == user.Id);
                    if (cartItem == null)
                        return new DefaultResponse { Status = false, Message = "Không tìm thấy sản phẩm trong giỏ hàng." };

                    de.Cart.Remove(cartItem);
                    de.SaveChanges();

                    return new DefaultResponse
                    {
                        Status = true,
                        Message = "Xóa sản phẩm khỏi giỏ hàng thành công"
                    };
                }
            }
            catch (Exception ex)
            {
                return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // CLEAR - Xóa toàn bộ giỏ hàng
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Xóa toàn bộ giỏ hàng theo loại
        /// </summary>
        [HttpDelete("Clear")]
        public DefaultResponse Clear(
            [FromHeader] string Authorization,
            [FromQuery] int cartType)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return new DefaultResponse { Status = false, Message = "Token không được để trống." };

                var token = Authorization.Replace("Bearer ", "");
                using var de = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main) : new DataEntities(); // chú ý false, false bỏ để add item
                var userInfo = C_User.GetUserByToken(de, token);

                if (!userInfo.Status)
                    return new DefaultResponse { Status = false, Message = userInfo.Message };

                if (cartType < 0 || cartType >= Enum_WalletType.Label.Count)
                    return new DefaultResponse { Status = false, Message = "CartType không được để trống." };

                {
                    var user = userInfo.Result;
                    var cartItems = de.Cart.Where(c => c.UserId == user.Id && c.CartType == cartType).ToList();
                    
                    if (cartItems.Any())
                    {
                        de.Cart.RemoveRange(cartItems);
                        de.SaveChanges();
                    }

                    return new DefaultResponse
                    {
                        Status = true,
                        Message = "Xóa giỏ hàng thành công"
                    };
                }
            }
            catch (Exception ex)
            {
                return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET CART COUNT - Lấy số lượng sản phẩm trong giỏ
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy số lượng sản phẩm trong giỏ hàng
        /// </summary>
        [HttpGet("GetCount")]
        public DefaultResponse GetCount(
            [FromHeader] string Authorization,
            [FromQuery] int cartType)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return new DefaultResponse { Status = false, Message = "Token không được để trống." };

                var token = Authorization.Replace("Bearer ", "");
                using var de = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main,false,false) : new DataEntities(); // chú ý false, false bỏ để add item
                var userInfo = C_User.GetUserByToken(de, token);

                if (!userInfo.Status)
                    return new DefaultResponse { Status = false, Message = userInfo.Message };

                if (cartType < 0 || cartType >= Enum_WalletType.Label.Count)
                    return new DefaultResponse { Status = false, Message = "CartType không được để trống." };

                {
                    var user = userInfo.Result;
                    var count = de.Cart
                        .Where(c => c.UserId == user.Id && c.CartType == cartType)
                        .Sum(c => (int?)c.Quantity) ?? 0;

                    return new DefaultResponse
                    {
                        Status = true,
                        Message = "Lấy số lượng giỏ hàng thành công",
                        Result = new { CartCount = count }
                    };
                }
            }
            catch (Exception ex)
            {
                return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // HELPER METHODS
        // ═══════════════════════════════════════════════════════════════

        private string GetCartTypeName(int type)
        {
            return Enum_CartType.Label[type];
        }
    }
}

