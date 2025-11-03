using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using UTOTraGop.Services;

namespace UTOTraGop.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly CheckoutApiService _checkoutApiService = new CheckoutApiService();
        private readonly CartApiService _cartApiService = new CartApiService();
        private readonly UserApiService _userApiService = new UserApiService();

        // ═══════════════════════════════════════════════════════════════
        // GET: Checkout/Index - Trang checkout chính
        // ═══════════════════════════════════════════════════════════════
        public async Task<ActionResult> Index(string type = "tragop")
        {
            ViewBag.CartType = type;
            ViewBag.Title = GetCheckoutTitle(type);

            try
            {
                // Validate cart
                var validateResponse = await _checkoutApiService.ValidateCartAsync(type);
                
                if (validateResponse == null || !validateResponse.Status)
                {
                    TempData["ErrorMessage"] = validateResponse?.Message ?? "Không thể kiểm tra giỏ hàng";
                    return RedirectToAction("Index", "Cart", new { type });
                }

                var validation = validateResponse.Result;
                
                if (!validation.IsValid)
                {
                    ViewBag.ValidationErrors = validation.Errors;
                    ViewBag.ValidationWarnings = validation.Warnings;
                    TempData["ErrorMessage"] = "Giỏ hàng có lỗi. Vui lòng kiểm tra lại.";
                    return RedirectToAction("Index", "Cart", new { type });
                }

                // Get cart items
                var cartResponse = await _cartApiService.GetCartAsync(type);
                if (cartResponse != null && cartResponse.Status && cartResponse.Result != null)
                {
                    ViewBag.CartItems = cartResponse.Result;
                    ViewBag.SubTotal = validation.SubTotal;
                    ViewBag.TotalAmount = validation.TotalAmount;
                }

                // Get user profile for pre-fill
                var profileResponse = await _userApiService.GetProfileAsync();
                if (profileResponse != null && profileResponse.Status && profileResponse.Result != null)
                {
                    ViewBag.UserProfile = profileResponse.Result;
                }

                // Get installment options if tragop
                if (type.ToLower() == "tragop")
                {
                    ViewBag.InstallmentMonthsOptions = new[] { 6, 12, 18, 24, 36 };
                    ViewBag.DownPaymentPercentOptions = new[] { 40, 50, 60 };
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
                return RedirectToAction("Index", "Cart", new { type });
            }

            return View();
        }

        // ═══════════════════════════════════════════════════════════════
        // POST: Checkout/CreateOrder - Tạo đơn hàng
        // ═══════════════════════════════════════════════════════════════
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateOrder(
            string cartType,
            string customerName,
            string customerPhone,
            string customerEmail,
            string shippingAddress,
            string ward,
            string district,
            string city,
            int paymentMethod,
            int? walletType = null,
            int? installmentMonths = null,
            decimal? downPaymentPercent = null,
            string customerNote = null)
        {
            try
            {
                var response = await _checkoutApiService.CreateOrderAsync(
                    cartType,
                    customerName,
                    customerPhone,
                    customerEmail,
                    shippingAddress,
                    ward,
                    district,
                    city,
                    paymentMethod,
                    walletType,
                    installmentMonths,
                    downPaymentPercent,
                    customerNote
                );

                if (response != null && response.status)
                {
                    TempData["SuccessMessage"] = "Đặt hàng thành công!";
                    TempData["OrderInfo"] = response.result;
                    return RedirectToAction("Success", new { type = cartType });
                }
                else
                {
                    TempData["ErrorMessage"] = response?.Message ?? "Không thể tạo đơn hàng";
                    return RedirectToAction("Index", new { type = cartType });
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
                return RedirectToAction("Index", new { type = cartType });
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Checkout/CalculateInstallment - AJAX
        // ═══════════════════════════════════════════════════════════════
        [HttpGet]
        public async Task<JsonResult> CalculateInstallment(
            decimal totalAmount,
            int installmentMonths,
            decimal downPaymentPercent)
        {
            try
            {
                var response = await _checkoutApiService.CalculateInstallmentAsync(
                    totalAmount,
                    installmentMonths,
                    downPaymentPercent
                );

                if (response != null && response.status && response.result != null)
                {
                    return Json(new
                    {
                        success = true,
                        data = response.result
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new
                    {
                        success = false,
                        message = response?.Message ?? "Không thể tính toán trả góp"
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Lỗi: {ex.Message}"
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // POST: Checkout/GetShippingFee - AJAX
        // ═══════════════════════════════════════════════════════════════
        [HttpPost]
        public async Task<JsonResult> GetShippingFee(string city, string district, decimal totalAmount)
        {
            try
            {
                var response = await _checkoutApiService.GetShippingFeeAsync(city, district, totalAmount);

                if (response != null && response.status && response.result != null)
                {
                    return Json(new
                    {
                        success = true,
                        fee = response.result.Fee,
                        estimatedDelivery = response.result.EstimatedDelivery,
                        shippingProvider = response.result.ShippingProvider
                    });
                }
                else
                {
                    return Json(new
                    {
                        success = false,
                        message = response?.Message ?? "Không thể tính phí ship"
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
        // GET: Checkout/GetProvinces - AJAX
        // ═══════════════════════════════════════════════════════════════
        [HttpGet]
        [AllowAnonymous]
        public async Task<JsonResult> GetProvinces()
        {
            try
            {
                var response = await _checkoutApiService.GetProvincesAsync();

                if (response != null && response.status)
                {
                    return Json(new
                    {
                        status = true,
                        result = response.result
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new
                    {
                        status = false,
                        message = response?.message ?? "Không thể tải danh sách tỉnh/thành phố"
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    status = false,
                    message = $"Lỗi: {ex.Message}"
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Checkout/GetDistricts - AJAX
        // ═══════════════════════════════════════════════════════════════
        [HttpGet]
        [AllowAnonymous]
        public async Task<JsonResult> GetDistricts(int provinceCode)
        {
            try
            {
                var response = await _checkoutApiService.GetDistrictsAsync(provinceCode);

                if (response != null && response.status)
                {
                    return Json(new
                    {
                        status = true,
                        result = response.result
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new
                    {
                        status = false,
                        message = response?.message ?? "Không thể tải danh sách quận/huyện"
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    status = false,
                    message = $"Lỗi: {ex.Message}"
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Checkout/GetWards - AJAX
        // ═══════════════════════════════════════════════════════════════
        [HttpGet]
        [AllowAnonymous]
        public async Task<JsonResult> GetWards(int districtCode)
        {
            try
            {
                var response = await _checkoutApiService.GetWardsAsync(districtCode);

                if (response != null && response.status)
                {
                    return Json(new
                    {
                        status = true,
                        result = response.result
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new
                    {
                        status = false,
                        message = response?.message ?? "Không thể tải danh sách phường/xã"
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    status = false,
                    message = $"Lỗi: {ex.Message}"
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Checkout/Success
        // ═══════════════════════════════════════════════════════════════
        public ActionResult Success(string type = "tragop")
        {
            ViewBag.Title = GetSuccessTitle(type);
            ViewBag.CartType = type;
            ViewBag.OrderInfo = TempData["OrderInfo"];
            return View();
        }

        // ═══════════════════════════════════════════════════════════════
        // Helper Methods
        // ═══════════════════════════════════════════════════════════════
        private string GetCheckoutTitle(string type)
        {
            // HỆ THỐNG KHÔNG CÓ GIÁ SỈ
            switch (type?.ToLower())
            {
                case "tragop":
                    return "Đăng ký trả góp";
                case "doidiem":
                    return "Xác nhận đổi điểm";
                default:
                    return "Thanh toán đơn hàng";
            }
        }

        private string GetSuccessTitle(string type)
        {
            // HỆ THỐNG KHÔNG CÓ GIÁ SỈ
            switch (type?.ToLower())
            {
                case "tragop":
                    return "Đăng ký trả góp thành công";
                case "doidiem":
                    return "Đổi điểm thành công";
                default:
                    return "Đặt hàng thành công";
            }
        }
    }
}



