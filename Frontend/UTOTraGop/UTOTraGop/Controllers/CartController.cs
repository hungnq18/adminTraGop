using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using UTOTraGop.Services;

namespace UTOTraGop.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly CartApiService _cartApiService = new CartApiService();
        private readonly ProductApiService _productApiService = new ProductApiService();

        // ═══════════════════════════════════════════════════════════════
        // HELPER METHOD - Safe API Response Check
        // ═══════════════════════════════════════════════════════════════
        private bool IsValidApiResponse(dynamic response)
        {
            if (response == null)
                return false;

            try
            {
                // Safely convert JValue to bool
                bool status = response.status is Newtonsoft.Json.Linq.JValue jValue
                    ? (bool)jValue.Value
                    : (bool)response.status;

                return status && response.result != null;
            }
            catch
            {
                return false;
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Cart/Index - CART CHỈ HỖ TRỢ ĐỔI ĐIỂM
        // ═══════════════════════════════════════════════════════════════
        public async Task<ActionResult> Index()
        {
            ViewBag.Title = "Giỏ hàng";

            try
            {
                var allItems = new List<dynamic>();
                
                // CART CHỈ HỖ TRỢ ĐỔI ĐIỂM
                var cartTypes = new[] { "doidiem" };

                // Lấy sản phẩm từ cart đổi điểm
                foreach (var type in cartTypes)
                {
            try
            {
                var response = await _cartApiService.GetCartAsync(type);

                        if (IsValidApiResponse(response))
                        {
                            try
                            {
                                var items = response.result.items as System.Collections.IEnumerable;
                                if (items != null)
                                {
                                    var itemsList = ((IEnumerable<dynamic>)items).ToList();
                                    allItems.AddRange(itemsList);
                                }
                            }
                            catch { }
                        }
                    }
                    catch { }
                }

                if (allItems.Any())
                {
                    ViewBag.CartItems = allItems;
                    ViewBag.IsEmpty = false;
                    ViewBag.TotalQuantity = allItems.Sum(x => (int)(x.quantity ?? 0));
                    
                    // Tách tổng tiền và tổng điểm
                    decimal totalAmountCash = 0;
                    decimal totalAmountPoints = 0;
                    
                    // TẤT CẢ items trong cart đều là đổi điểm → tính bằng Points
                    foreach (var item in allItems)
                    {
                        decimal totalPrice = item.totalPrice ?? 0;
                        totalAmountPoints += totalPrice;
                    }
                    
                    ViewBag.TotalAmountCash = totalAmountCash;
                    ViewBag.TotalAmountPoints = totalAmountPoints;
                }
                else
                {
                    ViewBag.CartItems = new List<dynamic>();
                    ViewBag.IsEmpty = true;
                    ViewBag.TotalQuantity = 0;
                    ViewBag.TotalAmountCash = 0;
                    ViewBag.TotalAmountPoints = 0;
                }
            }
            catch (Exception ex)
            {
                ViewBag.CartItems = new List<dynamic>();
                ViewBag.IsEmpty = true;
                ViewBag.TotalQuantity = 0;
                ViewBag.TotalAmountCash = 0;
                ViewBag.TotalAmountPoints = 0;
                ViewBag.ErrorMessage = $"Lỗi: {ex.Message}";
            }

            return View();
        }

        // ═══════════════════════════════════════════════════════════════
        // POST: Cart/AddToCart - AJAX
        // ═══════════════════════════════════════════════════════════════
        [HttpPost]
        public async Task<JsonResult> AddToCart(int productId, int quantity, string type)
        {
            try
            {
                var response = await _cartApiService.AddToCartAsync(productId, quantity, type);

                if (IsValidApiResponse(response))
                {
                    // Get updated cart count
                    var countResponse = await _cartApiService.GetCartCountAsync(type);
                    int cartCount = 0;
                    
                    try
                    {
                        if (IsValidApiResponse(countResponse))
                        {
                            cartCount = (int)(countResponse.result.cartCount ?? 0);
                        }
                    }
                    catch { }
                    
                    return Json(new
                    {
                        success = true,
                        message = GetAddToCartMessage(type),
                        cartCount = cartCount
                    });
                }
                else
                {
                    string errorMessage = "Không thể thêm vào giỏ hàng";
                    try
                    {
                        if (response?.message != null)
                            errorMessage = response.message.ToString();
                    }
                    catch { }

                    return Json(new
                    {
                        success = false,
                        message = errorMessage
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Lỗi: {ex.Message}"
                });
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // POST: Cart/UpdateQuantity - AJAX
        // ═══════════════════════════════════════════════════════════════
        [HttpPost]
        public async Task<JsonResult> UpdateQuantity(int productId, int quantity, string cartType)
        {
            try
            {
                var response = await _cartApiService.UpdateCartAsync(productId, quantity, cartType);

                if (IsValidApiResponse(response))
                {
                    return Json(new
                    {
                        success = true,
                        message = "Đã cập nhật số lượng"
                    });
                }
                else
                {
                    string errorMessage = "Không thể cập nhật số lượng";
                    try
                    {
                        if (response?.message != null)
                            errorMessage = response.message.ToString();
                    }
                    catch { }

                    return Json(new
                    {
                        success = false,
                        message = errorMessage
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Lỗi: {ex.Message}"
                });
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // POST: Cart/RemoveItem - AJAX
        // ═══════════════════════════════════════════════════════════════
        [HttpPost]
        public async Task<JsonResult> RemoveItem(int productId, string cartType)
        {
            try
            {
                var response = await _cartApiService.RemoveFromCartAsync(productId, cartType);

                if (IsValidApiResponse(response))
                {
                    return Json(new
                    {
                        success = true,
                        message = "Đã xóa sản phẩm khỏi giỏ hàng"
                    });
                }
                else
                {
                    string errorMessage = "Không thể xóa sản phẩm";
                    try
                    {
                        if (response?.message != null)
                            errorMessage = response.message.ToString();
                    }
                    catch { }

                    return Json(new
                    {
                        success = false,
                        message = errorMessage
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Lỗi: {ex.Message}"
                });
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // POST: Cart/ClearCart - AJAX
        // ═══════════════════════════════════════════════════════════════
        [HttpPost]
        public async Task<JsonResult> ClearCart(string type)
        {
            try
            {
                var response = await _cartApiService.ClearCartAsync(type);

                if (IsValidApiResponse(response))
                {
                    return Json(new
                    {
                        success = true,
                        message = "Đã xóa tất cả sản phẩm"
                    });
                }
                else
                {
                    string errorMessage = "Không thể xóa giỏ hàng";
                    try
                    {
                        if (response?.message != null)
                            errorMessage = response.message.ToString();
                    }
                    catch { }

                    return Json(new
                    {
                        success = false,
                        message = errorMessage
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Lỗi: {ex.Message}"
                });
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Cart/GetCount - AJAX
        // ═══════════════════════════════════════════════════════════════
        [HttpGet]
        public async Task<JsonResult> GetCount(string type)
        {
            try
            {
                var response = await _cartApiService.GetCartCountAsync(type);

                return Json(new
                {
                    success = response?.Status ?? false,
                    count = response?.Result ?? 0,
                    type = type
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    count = 0,
                    type = type,
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Cart/GetCartData - For Header Cart Display
        // ═══════════════════════════════════════════════════════════════
        [HttpGet]
        [AllowAnonymous] // Allow non-authenticated users to get empty cart
        public async Task<JsonResult> GetCartData()
        {
            try
            {
                if (!User.Identity.IsAuthenticated)
                {
                    return Json(new
                    {
                        items = new List<object>(),
                        totalAmount = 0,
                        totalQuantity = 0
                    }, JsonRequestBehavior.AllowGet);
                }

                // CART CHỈ HỖ TRỢ ĐỔI ĐIỂM
                var cartTypes = new[] { "doidiem" };
                var allItems = new List<dynamic>();
                decimal totalAmount = 0;
                int totalQuantity = 0;

                foreach (var type in cartTypes)
        {
            try
            {
                var response = await _cartApiService.GetCartAsync(type);

                        if (IsValidApiResponse(response))
                        {
                            try
                            {
                                // Extract items array (lowercase 'items')
                                var items = response.result.items as System.Collections.IEnumerable;
                                if (items != null)
                                {
                                    var itemsList = ((IEnumerable<dynamic>)items).ToList();
                                    allItems.AddRange(itemsList);
                                    
                                    // Use camelCase to match Backend API response
                                    totalQuantity += itemsList.Sum(x => (int)(x.quantity ?? 0));
                                    totalAmount += itemsList.Sum(x => (decimal)(x.totalPrice ?? 0));
                                }
                            }
                            catch
                            {
                                // Skip if items extraction fails
                            }
                        }
                    }
                    catch
                    {
                        // Skip if cart type fails
                        continue;
                    }
                }

                // Format items for frontend - Use camelCase to match Backend API
                var formattedItems = allItems.Select(item => new
                {
                    productId = (int)(item.productId ?? 0),
                    productName = (string)(item.productName ?? "Sản phẩm"),
                    quantity = (int)(item.quantity ?? 1),
                    price = (decimal)(item.price ?? 0),
                    image = (string)(item.productImage ?? "/Content/images/no-image.png"),  // Backend: productImage
                    cartType = (int)(item.cartType ?? 0)
                }).ToList();

                return Json(new
                {
                    items = formattedItems,
                    totalAmount = totalAmount,
                    totalQuantity = totalQuantity
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    items = new List<object>(),
                    totalAmount = 0,
                    totalQuantity = 0,
                    error = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Cart/Checkout - Kiểm tra và chuyển đến trang checkout
        // ═══════════════════════════════════════════════════════════════
        public async Task<ActionResult> Checkout()
        {
            try
            {
                var allItems = new List<dynamic>();
                
                // CART CHỈ HỖ TRỢ ĐỔI ĐIỂM
                var cartTypes = new[] { "doidiem" };

                // Lấy sản phẩm từ cart đổi điểm
                foreach (var type in cartTypes)
                {
                    try
                    {
                        var response = await _cartApiService.GetCartAsync(type);

                        if (IsValidApiResponse(response))
                        {
                            try
                            {
                                var items = response.result.items as System.Collections.IEnumerable;
                                if (items != null)
                                {
                                    var itemsList = ((IEnumerable<dynamic>)items).ToList();
                                    allItems.AddRange(itemsList);
                                }
                            }
                            catch { }
                        }
                    }
                    catch { }
                }

                if (!allItems.Any())
                {
                    TempData["ErrorMessage"] = "Giỏ hàng trống. Vui lòng thêm sản phẩm trước khi thanh toán.";
                    return RedirectToAction("Index");
                }

                return RedirectToAction("Checkout", "Order");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // Helper Methods
        // ═══════════════════════════════════════════════════════════════
        private string GetCartTitle(string type)
        {
            // CART CHỈ HỖ TRỢ ĐỔI ĐIỂM
            return "Giỏ đổi điểm";
        }

        private string GetAddToCartMessage(string type)
        {
            // CART CHỈ HỖ TRỢ ĐỔI ĐIỂM
            return "Đã thêm vào giỏ đổi điểm";
        }
    }
}
