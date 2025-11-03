using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using UTOTraGop.Services;

namespace UTOTraGop.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly InvoiceApiService _invoiceApiService = new InvoiceApiService();
        private readonly InstallmentApiService _installmentApiService = new InstallmentApiService();
        private readonly ProductApiService _productApiService = new ProductApiService();
        private readonly UserApiService _userApiService = new UserApiService();
        private readonly CheckoutApiService _checkoutApiService = new CheckoutApiService();
        private readonly CartApiService _cartApiService = new CartApiService();

        // ═══════════════════════════════════════════════════════════════
        // GET: Order/Index - Danh sách đơn hàng
        // ═══════════════════════════════════════════════════════════════
        public async Task<ActionResult> Index(string status = null, int page = 1)
        {
            ViewBag.Title = "Quản lý đơn hàng";
            ViewBag.CurrentStatus = status;
            ViewBag.CurrentPage = page;

            try
            {
                var response = await _invoiceApiService.GetByUserAsync(page, 20, status);

                if (IsValidApiResponse(response))
                {
                    ViewBag.Orders = response.result;
                    ViewBag.TotalOrders = response.result.Count;
                }
                else
                {
                    ViewBag.Orders = new System.Collections.Generic.List<dynamic>();
                    ViewBag.ErrorMessage = response?.Message ?? "Không thể tải danh sách đơn hàng";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Orders = new System.Collections.Generic.List<dynamic>();
                ViewBag.ErrorMessage = $"Lỗi: {ex.Message}";
            }

            return View();
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Order/Details/{id} - Chi tiết đơn hàng
        // ═══════════════════════════════════════════════════════════════
        public async Task<ActionResult> Details(int id)
        {
            ViewBag.Title = "Chi tiết đơn hàng";
            ViewBag.OrderId = id;

            try
            {
                var response = await _invoiceApiService.GetByIdAsync(id);

                if (IsValidApiResponse(response))
                {
                    ViewBag.Order = response.result;

                    // If installment order, get installment schedule
                    if (response.result.InvoiceType == "tragop")
                    {
                        var installmentsResponse = await _installmentApiService.GetByInvoiceAsync(id);
                        if (installmentsResponse != null && installmentsResponse.Status && installmentsResponse.Result != null)
                        {
                            ViewBag.Installments = installmentsResponse.Result;
                        }
                    }
                }
                else
                {
                    ViewBag.ErrorMessage = response?.Message ?? "Không tìm thấy đơn hàng";
                    return View("Error");
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Lỗi: {ex.Message}";
                return View("Error");
            }

            return View();
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Order/Installments - Danh sách kỳ trả góp
        // ═══════════════════════════════════════════════════════════════
        public async Task<ActionResult> Installments(string status = null, int page = 1)
        {
            ViewBag.Title = "Lịch trả góp";
            ViewBag.CurrentStatus = status;
            ViewBag.CurrentPage = page;

            try
            {
                var response = await _installmentApiService.GetByUserAsync(page, 20, status);

                if (IsValidApiResponse(response))
                {
                    ViewBag.Installments = response.result;
                    ViewBag.TotalInstallments = response.result.Count;
                }
                else
                {
                    ViewBag.Installments = new System.Collections.Generic.List<dynamic>();
                    ViewBag.ErrorMessage = response?.Message ?? "Không thể tải lịch trả góp";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Installments = new System.Collections.Generic.List<dynamic>();
                ViewBag.ErrorMessage = $"Lỗi: {ex.Message}";
            }

            return View();
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Order/Overdue - Các kỳ trả góp quá hạn
        // ═══════════════════════════════════════════════════════════════
        public async Task<ActionResult> Overdue(int page = 1)
        {
            ViewBag.Title = "Kỳ trả góp quá hạn";
            ViewBag.CurrentPage = page;

            try
            {
                var response = await _installmentApiService.GetOverdueAsync(page, 20);

                if (IsValidApiResponse(response))
                {
                    ViewBag.OverdueInstallments = response.result;
                    ViewBag.TotalOverdue = response.result.Count;
                }
                else
                {
                    ViewBag.OverdueInstallments = new System.Collections.Generic.List<dynamic>();
                    ViewBag.ErrorMessage = response?.Message ?? "Không thể tải danh sách quá hạn";
                }
            }
            catch (Exception ex)
            {
                ViewBag.OverdueInstallments = new System.Collections.Generic.List<dynamic>();
                ViewBag.ErrorMessage = $"Lỗi: {ex.Message}";
            }

            return View();
        }

        // ═══════════════════════════════════════════════════════════════
        // POST: Order/PayInstallment - Thanh toán kỳ trả góp
        // ═══════════════════════════════════════════════════════════════
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> PayInstallment(int installmentId, string paymentMethod, decimal amount)
        {
            try
            {
                var response = await _installmentApiService.PayAsync(installmentId, paymentMethod, amount);

                bool isSuccess = false;
                try
                {
                    isSuccess = response != null && (bool)response.status;
                }
                catch
                {
                    isSuccess = response?.status?.ToString()?.ToLower() == "true";
                }

                if (isSuccess)
                {
                    TempData["SuccessMessage"] = "Thanh toán kỳ trả góp thành công!";
                    return RedirectToAction("Installments");
                }
                else
                {
                    TempData["ErrorMessage"] = response?.Message ?? "Không thể thanh toán";
                    return RedirectToAction("Installments");
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
                return RedirectToAction("Installments");
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // POST: Order/PayInstallmentAjax - AJAX payment
        // ═══════════════════════════════════════════════════════════════
        [HttpPost]
        public async Task<JsonResult> PayInstallmentAjax(int installmentId, string paymentMethod, decimal amount)
        {
            try
            {
                var response = await _installmentApiService.PayAsync(installmentId, paymentMethod, amount);

                bool isSuccess = false;
                try
                {
                    isSuccess = response != null && (bool)response.status;
                }
                catch
                {
                    isSuccess = response?.status?.ToString()?.ToLower() == "true";
                }

                if (isSuccess)
                {
                    return Json(new
                    {
                        success = true,
                        message = "Thanh toán thành công"
                    });
                }
                else
                {
                    return Json(new
                    {
                        success = false,
                        message = response?.Message ?? "Không thể thanh toán"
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
        // GET: Order/History - Lịch sử đơn hàng (alias cho Index)
        // ═══════════════════════════════════════════════════════════════
        public ActionResult History(string type = "all")
        {
            return RedirectToAction("Index", new { status = type });
        }

        // ═══════════════════════════════════════════════════════════════
        // HELPER METHODS
        // ═══════════════════════════════════════════════════════════════
        
        /// <summary>
        /// Safely check if API response is valid
        /// </summary>
        private bool IsValidApiResponse(dynamic response)
        {
            if (response == null) return false;
            
            try
            {
                // Safely convert JValue to bool
                bool statusOk = false;
                try
                {
                    statusOk = (bool)response.status;
                }
                catch
                {
                    statusOk = response.status?.ToString()?.ToLower() == "true";
                }
                
                bool hasResult = response.result != null;
                return statusOk && hasResult;
            }
            catch
            {
                return false;
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Order/Checkout - Trang thanh toán sản phẩm
        // ═══════════════════════════════════════════════════════════════
        public async Task<ActionResult> Checkout(string type = "tragop", int? productId = null, int? downPaymentPercent = null)
        {
            ViewBag.CheckoutType = type?.ToLower() ?? "tragop";
            ViewBag.Title = "Thanh toán";

            try
            {
                // Cleanup: Xóa sản phẩm checkout cũ nếu có (khác với productId hiện tại)
                var oldCheckoutProductId = Session["CheckoutProductId"] as int?;
                var oldCheckoutType = Session["CheckoutType"] as string;
                
                if (oldCheckoutProductId.HasValue && oldCheckoutType != null)
                {
                    // Nếu khác sản phẩm/type hiện tại, xóa sản phẩm cũ khỏi cart
                    if (oldCheckoutProductId != productId || oldCheckoutType != type)
                    {
                        try
                        {
                            await _cartApiService.RemoveFromCartAsync(oldCheckoutProductId.Value, oldCheckoutType);
                        }
                        catch { /* Ignore error - product might not exist in cart */ }
                        
                        // Clear session
                        Session.Remove("CheckoutProductId");
                        Session.Remove("CheckoutType");
                    }
                }
                
                // Load user balance
                var balanceResponse = await _userApiService.GetBalanceAsync();
                if (IsValidApiResponse(balanceResponse))
                {
                    ViewBag.Balance = balanceResponse.result;
                }
                else
                {
                    ViewBag.Balance = new System.Collections.Generic.List<dynamic>();
                }

                // ✅ LOGIC LOAD DỮ LIỆU:
                // - Nếu có productId → Load single product (cho tragop - từ Product Details)
                // - Nếu KHÔNG có productId → Load toàn bộ cart (cho doidiem - từ Cart)
                // HỆ THỐNG KHÔNG CÓ GIÁ SỈ
                
                if (productId.HasValue && productId.Value > 0)
                {
                    // ═══ SINGLE PRODUCT CHECKOUT (tragop) ═══
                    // Add product to cart first (required by Backend API)
                    // Skip if product is already in session (already added)
                    bool needToAddToCart = true;
                    
                    if (Session["CheckoutProductId"] is int existingProductId && 
                        Session["CheckoutType"] is string existingType &&
                        existingProductId == productId.Value && 
                        existingType == type)
                    {
                        // Product already in cart from previous checkout attempt
                        needToAddToCart = false;
                    }
                    
                    if (needToAddToCart)
                    {
                        try
                        {
                            var addToCartResponse = await _cartApiService.AddToCartAsync(
                                productId: productId.Value,
                                quantity: 1,
                                cartType: type,
                                selectedAttributes: "{}" // Empty JSON
                            );
                            
                            // Only fail if error is NOT "product already exists"
                            if (addToCartResponse != null)
                            {
                                bool isSuccess = false;
                                try
                                {
                                    isSuccess = (bool)addToCartResponse.status;
                                }
                                catch
                                {
                                    isSuccess = addToCartResponse.status?.ToString()?.ToLower() == "true";
                                }
                                
                                if (!isSuccess)
                                {
                                    string errorMsg = addToCartResponse.message?.ToString() ?? "";
                                    
                                    // Ignore "already exists" errors
                                    if (!errorMsg.Contains("đã có") && !errorMsg.Contains("already") && !errorMsg.Contains("tồn tại"))
                                    {
                                        TempData["ErrorMessage"] = errorMsg;
                                        return RedirectToAction("Details", "Product", new { id = productId, type });
                                    }
                                }
                            }
                            
                            // Save to session for cleanup later
                            Session["CheckoutProductId"] = productId.Value;
                            Session["CheckoutType"] = type;
                        }
                        catch (Exception ex)
                        {
                            // Log error but continue (product might already be in cart)
                            System.Diagnostics.Debug.WriteLine($"Add to cart warning: {ex.Message}");
                        }
                    }
                    
                    var productResponse = await _productApiService.GetByIdAsync(productId.Value);
                    
                    if (IsValidApiResponse(productResponse))
                    {
                        ViewBag.Product = productResponse.result;
                        ViewBag.ProductId = productId.Value;
                        
                        // For installment type, load installment options
                        if (type == "tragop")
                        {
                            try
                            {
                                var installmentResponse = await _productApiService.CalculateProductInstallmentAsync(productId.Value);
                                if (IsValidApiResponse(installmentResponse))
                                {
                                    ViewBag.InstallmentOptions = installmentResponse.result;
                                    
                                    // If downPaymentPercent specified, find the selected option
                                    if (downPaymentPercent.HasValue)
                                    {
                                        ViewBag.SelectedDownPaymentPercent = downPaymentPercent.Value;
                                        
                                        // Find the specific option for this downPaymentPercent
                                        var options = installmentResponse.result.options as System.Collections.Generic.IEnumerable<dynamic>;
                                        if (options != null)
                                        {
                                            foreach (var opt in options)
                                            {
                                                if (opt.downPaymentPercent == downPaymentPercent.Value)
                                                {
                                                    ViewBag.SelectedOption = opt;
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            catch
                            {
                                ViewBag.InstallmentOptions = null;
                            }
                        }
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Không tìm thấy sản phẩm";
                        return RedirectToAction("Index", "Product", new { type });
                    }
                }
                else
                {
                    // ═══ CART CHECKOUT (doidiem) ═══
                    // Load toàn bộ cart từ API
                    try
                    {
                        var cartResponse = await _cartApiService.GetCartAsync(type);
                        
                        if (IsValidApiResponse(cartResponse))
                        {
                            var items = cartResponse.result.items as System.Collections.IEnumerable;
                            if (items != null)
                            {
                                var itemsList = ((System.Collections.Generic.IEnumerable<dynamic>)items).ToList();
                                
                                if (itemsList.Any())
                                {
                                    ViewBag.CartItems = itemsList;
                                    ViewBag.TotalQuantity = itemsList.Sum(x => (int)(x.quantity ?? 0));
                                    ViewBag.SubTotal = itemsList.Sum(x => (decimal)(x.totalPrice ?? 0));
                                    ViewBag.ShippingFee = cartResponse.result.shippingFee ?? 0;
                                    ViewBag.Discount = cartResponse.result.discount ?? 0;
                                    ViewBag.TotalAmount = cartResponse.result.totalAmount ?? 0;
                                }
                                else
                                {
                                    TempData["ErrorMessage"] = "Giỏ hàng trống. Vui lòng thêm sản phẩm trước khi thanh toán.";
                                    return RedirectToAction("Index", "Cart");
                                }
                            }
                            else
                            {
                                TempData["ErrorMessage"] = "Giỏ hàng trống. Vui lòng thêm sản phẩm trước khi thanh toán.";
                                return RedirectToAction("Index", "Cart");
                            }
                        }
                        else
                        {
                            TempData["ErrorMessage"] = "Không thể tải giỏ hàng. Vui lòng thử lại.";
                            return RedirectToAction("Index", "Cart");
                        }
                    }
                    catch (Exception ex)
                    {
                        TempData["ErrorMessage"] = $"Lỗi khi tải giỏ hàng: {ex.Message}";
                        return RedirectToAction("Index", "Cart");
                    }
                }

                // Load user info from session
                ViewBag.UserName = Session["UserName"]?.ToString();
                ViewBag.FullName = Session["FullName"]?.ToString();
                ViewBag.Email = Session["Email"]?.ToString();
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Lỗi: {ex.Message}";
            }

            return View();
        }

        // ═══════════════════════════════════════════════════════════════
        // POST: Order/ProcessCheckout - Xử lý đơn hàng trả góp
        // ═══════════════════════════════════════════════════════════════
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ProcessCheckout(FormCollection form, System.Web.HttpPostedFileBase FrontImage, System.Web.HttpPostedFileBase FrontImageCamera, System.Web.HttpPostedFileBase BackImage, System.Web.HttpPostedFileBase BackImageCamera, System.Web.HttpPostedFileBase PortraitImage, System.Web.HttpPostedFileBase PortraitImageCamera)
        {
            try
            {
                // Get form data
                string checkoutType = form["CheckoutType"] ?? "tragop";
                int productId = int.Parse(form["ProductId"] ?? "0");
                int downPaymentPercent = int.Parse(form["DownPaymentPercent"] ?? "0");
                
                // Validate required fields
                string fullName = form["FullName"];
                string address = form["Address"];
                string phoneNumber = form["PhoneNumber"];
                string email = form["Email"];
                string identityNumber = form["IdentityNumber"];
                
                if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(phoneNumber))
                {
                    TempData["ErrorMessage"] = "Vui lòng điền đầy đủ thông tin bắt buộc!";
                    return RedirectToAction("Checkout", new { type = checkoutType, productId, downPaymentPercent });
                }
                
                // Only check AgreeTerms for tragop (installment)
                if (checkoutType == "tragop")
                {
                    bool agreeTerms = form["AgreeTerms"] == "on";
                    if (!agreeTerms)
                    {
                        TempData["ErrorMessage"] = "Vui lòng đồng ý với điều khoản hợp đồng!";
                        return RedirectToAction("Checkout", new { type = checkoutType, productId, downPaymentPercent });
                    }
                }
                
                // Handle image uploads
                string frontImagePath = null;
                string backImagePath = null;
                string portraitImagePath = null;
                
                try
                {
                    // Front Image (priority: FrontImage > FrontImageCamera)
                    var frontFile = FrontImage ?? FrontImageCamera;
                    if (frontFile != null && frontFile.ContentLength > 0)
                    {
                        frontImagePath = SaveUploadedImage(frontFile, "card");
                    }
                    
                    // Back Image (priority: BackImage > BackImageCamera)
                    var backFile = BackImage ?? BackImageCamera;
                    if (backFile != null && backFile.ContentLength > 0)
                    {
                        backImagePath = SaveUploadedImage(backFile, "card");
                    }
                    
                    // Portrait Image (priority: PortraitImage > PortraitImageCamera)
                    var portraitFile = PortraitImage ?? PortraitImageCamera;
                    if (portraitFile != null && portraitFile.ContentLength > 0)
                    {
                        portraitImagePath = SaveUploadedImage(portraitFile, "avatar");
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Lỗi tải ảnh: {ex.Message}";
                    return RedirectToAction("Checkout", new { type = checkoutType, productId, downPaymentPercent });
                }
                
                // Get product details
                var productResponse = await _productApiService.GetByIdAsync(productId);
                
                if (!IsValidApiResponse(productResponse))
                {
                    TempData["ErrorMessage"] = "Không tìm thấy sản phẩm!";
                    return RedirectToAction("Checkout", new { type = checkoutType, productId, downPaymentPercent });
                }
                
                var product = productResponse.result;
                decimal productPrice = 0;
                try
                {
                    var salePriceValue = product?.salePrice;
                    var priceValue = product?.price;
                    
                    if (salePriceValue != null)
                    {
                        productPrice = Convert.ToDecimal(salePriceValue);
                    }
                    else if (priceValue != null)
                    {
                        productPrice = Convert.ToDecimal(priceValue);
                    }
                }
                catch { }
                
                // Calculate installment details
                var installmentResponse = await _productApiService.CalculateProductInstallmentAsync(productId);
                dynamic selectedOption = null;
                
                if (IsValidApiResponse(installmentResponse))
                {
                    var options = installmentResponse.result.options as System.Collections.Generic.IEnumerable<dynamic>;
                    if (options != null)
                    {
                        foreach (var opt in options)
                        {
                            try
                            {
                                int optDownPaymentPercent = Convert.ToInt32(opt.downPaymentPercent);
                                if (optDownPaymentPercent == downPaymentPercent)
                                {
                                    selectedOption = opt;
                                    break;
                                }
                            }
                            catch { continue; }
                        }
                    }
                }
                
                if (selectedOption == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy gói trả góp!";
                    return RedirectToAction("Checkout", new { type = checkoutType, productId, downPaymentPercent });
                }
                
                // Get address fields from form
                string city = form["City"];
                string district = form["District"];
                string ward = form["Ward"];
                string shippingAddress = form["Address"];
                string customerNote = form["Note"];
                
                // Validate address fields
                if (string.IsNullOrEmpty(city) || string.IsNullOrEmpty(district) || string.IsNullOrEmpty(ward) || string.IsNullOrEmpty(shippingAddress))
                {
                    TempData["ErrorMessage"] = "Vui lòng điền đầy đủ thông tin địa chỉ!";
                    return RedirectToAction("Checkout", new { type = checkoutType, productId, downPaymentPercent });
                }
                
                // Get installment details
                int installmentMonths = 0;
                try
                {
                    installmentMonths = Convert.ToInt32(installmentResponse.result.installmentMonths);
                }
                catch
                {
                    TempData["ErrorMessage"] = "Không thể lấy thông tin kỳ trả góp!";
                    return RedirectToAction("Checkout", new { type = checkoutType, productId, downPaymentPercent });
                }
                decimal downPaymentPercentDecimal = Convert.ToDecimal(downPaymentPercent);
                
                // Call API to create order
                var createOrderResponse = await _checkoutApiService.CreateOrderAsync(
                    cartType: checkoutType,
                    customerName: fullName,
                    customerPhone: phoneNumber,
                    customerEmail: email ?? "",
                    shippingAddress: shippingAddress,
                    ward: ward,
                    district: district,
                    city: city,
                    paymentMethod: 0, // 0 = COD (default for tragop)
                    walletType: null, // Not using wallet for tragop
                    installmentMonths: installmentMonths,
                    downPaymentPercent: downPaymentPercentDecimal,
                    customerNote: customerNote
                );
                
                // Check API response
                bool orderCreated = false;
                try
                {
                    orderCreated = createOrderResponse != null && (bool)createOrderResponse.status;
                }
                catch
                {
                    orderCreated = createOrderResponse?.status?.ToString()?.ToLower() == "true";
                }
                
                if (orderCreated)
                {
                    // ✅ Order created successfully - Backend API đã tự xóa cart
                    
                    // Clear session tracking (không cần xóa cart vì Backend đã xóa rồi)
                    Session.Remove("CheckoutProductId");
                    Session.Remove("CheckoutType");
                    
                    TempData["OrderSuccess"] = true;
                    TempData["ProductName"] = product?.productName?.ToString();
                    TempData["ProductPrice"] = productPrice;
                    
                    // Safe convert for selectedOption values
                    decimal downPaymentAmount = 0;
                    decimal monthlyPaymentAmount = 0;
                    try
                    {
                        if (selectedOption.downPayment != null)
                            downPaymentAmount = Convert.ToDecimal(selectedOption.downPayment);
                        if (selectedOption.monthlyPayment != null)
                            monthlyPaymentAmount = Convert.ToDecimal(selectedOption.monthlyPayment);
                    }
                    catch { }
                    
                    TempData["DownPayment"] = downPaymentAmount;
                    TempData["MonthlyPayment"] = monthlyPaymentAmount;
                    TempData["InstallmentMonths"] = installmentMonths;
                    TempData["CustomerName"] = fullName;
                    TempData["CustomerPhone"] = phoneNumber;
                    TempData["DownPaymentPercent"] = downPaymentPercent;
                    
                    // Save order info from API response
                    if (createOrderResponse.result != null)
                    {
                        TempData["InvoiceId"] = createOrderResponse.result.InvoiceId;
                        TempData["InvoiceCode"] = createOrderResponse.result.InvoiceCode;
                    }
                    
                    // Save uploaded image paths
                    if (!string.IsNullOrEmpty(frontImagePath))
                        TempData["FrontImagePath"] = frontImagePath;
                    if (!string.IsNullOrEmpty(backImagePath))
                        TempData["BackImagePath"] = backImagePath;
                    if (!string.IsNullOrEmpty(portraitImagePath))
                        TempData["PortraitImagePath"] = portraitImagePath;
                    
                    return RedirectToAction("Success", new { type = checkoutType });
                }
                else
                {
                    // ❌ API error - Xóa sản phẩm khỏi cart
                    try
                    {
                        await _cartApiService.RemoveFromCartAsync(productId, checkoutType);
                    }
                    catch { /* Ignore cleanup error */ }
                    
                    // Clear session
                    Session.Remove("CheckoutProductId");
                    Session.Remove("CheckoutType");
                    
                    TempData["ErrorMessage"] = createOrderResponse?.message ?? "Không thể tạo đơn hàng. Vui lòng thử lại!";
                    return RedirectToAction("Checkout", new { type = checkoutType, productId, downPaymentPercent });
                }
            }
            catch (Exception ex)
            {
                // ❌ Exception - Xóa sản phẩm khỏi cart
                string checkoutType = form["CheckoutType"] ?? "tragop";
                int productId = 0;
                int.TryParse(form["ProductId"], out productId);
                
                if (productId > 0)
                {
                    try
                    {
                        await _cartApiService.RemoveFromCartAsync(productId, checkoutType);
                    }
                    catch { /* Ignore cleanup error */ }
                }
                
                // Clear session
                Session.Remove("CheckoutProductId");
                Session.Remove("CheckoutType");
                
                TempData["ErrorMessage"] = $"Đã xảy ra lỗi: {ex.Message}";
                return RedirectToAction("Checkout", new { 
                    type = form["CheckoutType"], 
                    productId = form["ProductId"], 
                    downPaymentPercent = form["DownPaymentPercent"] 
                });
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // Backward compatibility routes
        // ═══════════════════════════════════════════════════════════════
        public ActionResult Cart(string type = "tragop")
        {
            return RedirectToAction("Index", "Cart", new { type });
        }
        
        // ═══════════════════════════════════════════════════════════════
        // POST: Order/ProcessCheckoutDoiDiem - Xử lý đơn hàng đổi điểm
        // ═══════════════════════════════════════════════════════════════
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> ProcessCheckoutDoiDiem(FormCollection form)
        {
            try
            {
                // Get form data
                string firstName = form["FirstName"];
                string lastName = form["LastName"];
                string address = form["Address"];
                string ward = form["Ward"];
                string city = form["City"];
                string phoneNumber = form["PhoneNumber"];
                string note = form["Note"];
                int deliveryMethod = int.Parse(form["DeliveryMethod"] ?? "0");
                
                // Validate required fields
                if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) || 
                    string.IsNullOrEmpty(address) || string.IsNullOrEmpty(ward) || 
                    string.IsNullOrEmpty(city) || string.IsNullOrEmpty(phoneNumber))
                {
                    return Json(new { success = false, message = "Vui lòng điền đầy đủ thông tin bắt buộc!" });
                }
                
                // Combine first name and last name
                string customerName = $"{lastName} {firstName}".Trim();
                
                // Call API to create order
                var response = await _checkoutApiService.CreateOrderAsync(
                    cartType: "doidiem",
                    customerName: customerName,
                    customerPhone: phoneNumber,
                    customerEmail: "", // Email không bắt buộc cho đổi điểm
                    shippingAddress: address,
                    ward: ward,
                    district: "", // District không có trong form đổi điểm
                    city: city,
                    paymentMethod: 0, // 0 = Ví mua hàng
                    walletType: 1,    // 1 = Ví điểm tiêu dùng (UP)
                    customerNote: note
                );
                
                if (IsValidApiResponse(response))
                {
                    // Success - Clear cart session and redirect to success page
                    Session.Remove("CheckoutProductId");
                    Session.Remove("CheckoutType");
                    
                    return Json(new { 
                        success = true, 
                        redirectUrl = Url.Action("Success", "Order", new { type = "doidiem" })
                    });
                }
                else
                {
                    // Check if error is insufficient balance
                    string errorMessage = response?.message?.ToString() ?? "Không thể tạo đơn hàng";
                    
                    if (errorMessage.Contains("Số dư ví không đủ") || errorMessage.Contains("không đủ để thanh toán"))
                    {
                        // Return special flag for insufficient balance
                        return Json(new { 
                            success = false, 
                            insufficientBalance = true,
                            message = "Điểm mua sắm không đủ để thanh toán"
                        });
                    }
                    
                    return Json(new { success = false, message = errorMessage });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }
        
        public ActionResult Success(string type = "tragop")
        {
            ViewBag.CheckoutType = type?.ToLower() ?? "tragop";
            ViewBag.Title = "Đăng ký trả góp thành công";
            
            // Check if we have order data in TempData
            if (TempData["OrderSuccess"] == null)
            {
                // If no order data, redirect to home
                return RedirectToAction("Index", "Home");
            }
            
            return View();
        }
        
        public ActionResult Confirm(string type = "doidiem")
        {
            ViewBag.CheckoutType = type?.ToLower() ?? "doidiem";
            ViewBag.Title = "Xác nhận đơn hàng";
            return View();
        }
        
        // ═══════════════════════════════════════════════════════════════
        // HELPER: Save uploaded image
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lưu ảnh upload vào thư mục /Content/images/checkout/{type}/
        /// </summary>
        /// <param name="file">File ảnh</param>
        /// <param name="type">"card" hoặc "avatar"</param>
        /// <returns>Đường dẫn tương đối của ảnh đã lưu</returns>
        private string SaveUploadedImage(System.Web.HttpPostedFileBase file, string type)
        {
            if (file == null || file.ContentLength == 0)
                return null;
            
            // Validate file type
            string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
            string extension = System.IO.Path.GetExtension(file.FileName).ToLower();
            
            if (!allowedExtensions.Contains(extension))
                throw new Exception("Chỉ chấp nhận file ảnh (.jpg, .jpeg, .png, .gif)");
            
            // Validate file size (max 5MB)
            if (file.ContentLength > 5 * 1024 * 1024)
                throw new Exception("Kích thước file không được vượt quá 5MB");
            
            // Generate unique filename
            string fileName = $"{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N").Substring(0, 8)}{extension}";
            
            // Create directory path (using forward slash /)
            string relativePath = $"/Content/images/checkout/{type}";
            string physicalPath = Server.MapPath(relativePath);
            
            // Create directory if not exists
            if (!System.IO.Directory.Exists(physicalPath))
            {
                System.IO.Directory.CreateDirectory(physicalPath);
            }
            
            // Save file
            string fullPath = System.IO.Path.Combine(physicalPath, fileName);
            file.SaveAs(fullPath);
            
            // Return relative path with forward slash
            return $"{relativePath}/{fileName}";
        }
    }
}