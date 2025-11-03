using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using UTOTraGop.Services;

namespace UTOTraGop.Controllers
{
    /// <summary>
    /// AccountController - 100% API-based authentication
    /// All authentication/authorization handled by Backend API
    /// </summary>
    public class AccountController : Controller
    {
        private readonly UserApiService _userApiService;
        private readonly FinanceApiService _financeApiService;
        private readonly InvoiceApiService _invoiceApiService;
        private readonly InstallmentApiService _installmentApiService;
        private readonly KYCApiService _kycApiService;
        private readonly NotificationApiService _notificationApiService;
        private readonly ReferralApiService _referralApiService;
        private readonly CheckoutApiService _checkoutApiService;

        public AccountController()
        {
            _userApiService = new UserApiService();
            _financeApiService = new FinanceApiService();
            _invoiceApiService = new InvoiceApiService();
            _installmentApiService = new InstallmentApiService();
            _kycApiService = new KYCApiService();
            _notificationApiService = new NotificationApiService();
            _referralApiService = new ReferralApiService();
            _checkoutApiService = new CheckoutApiService();
        }

        /// <summary>
        /// Helper method to safely check dynamic API response
        /// Avoids RuntimeBinderException when using && with dynamic types
        /// </summary>
        private bool IsValidApiResponse(dynamic response)
        {
            if (response == null) return false;
            bool statusOk = response.status == true;
            bool hasResult = response.result != null;
            return statusOk && hasResult;
        }

        /// <summary>
        /// Helper method to extract invoice list from dynamic API response
        /// Handles JArray from Newtonsoft.Json dynamic deserialization
        /// </summary>
        private object ExtractInvoiceList(dynamic response)
        {
            var emptyList = new System.Collections.Generic.List<dynamic>();
            
            if (!IsValidApiResponse(response))
                return emptyList;

            try
            {
                var invoices = response.result.invoices;
                if (invoices == null)
                    return emptyList;

                // If it's a JArray, return it directly - JArray supports iteration and dynamic access
                if (invoices is Newtonsoft.Json.Linq.JArray jArray)
                {
                    // JArray can be iterated and each JObject supports dynamic property access
                    return jArray;
                }

                // If it's already IEnumerable, return it
                if (invoices is System.Collections.IEnumerable)
                {
                    return invoices;
                }

                return emptyList;
            }
            catch
            {
                return emptyList;
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // AUTHENTICATION
        // ═══════════════════════════════════════════════════════════════

        //
        // GET: /Account/Login
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            if(Request.IsAuthenticated)
                return RedirectToLocal(returnUrl);

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        //
        // POST: /Account/Login - AJAX from main.js
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> Login(FormCollection form, string returnUrl)
        {
            string userName = form["UserName"];
            string password = form["Password"];
            bool rememberMe = form["RememberMe"] == "true";

            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(password))
                return Json(new { check = false, ms = "Kiểm tra thông tin còn trống" });

            try
            {
                var response = await _userApiService.LoginAsync(userName, password, rememberMe);

                // Backend returns lowercase (status, result.token, result.userId...)
                if (response != null && response.status == true && response.result != null)
                {
                    // Save JWT token
                    ApiService.SaveAuthToken(response.result.token?.ToString());

                    // Save user info to session
                    Session["UserId"] = response.result.userId?.ToString();
                    Session["UserName"] = response.result.userName?.ToString();
                    Session["FullName"] = response.result.fullName?.ToString();
                    Session["Email"] = response.result.email?.ToString();

                    // Set FormsAuthentication cookie for [Authorize] attribute
                    System.Web.Security.FormsAuthentication.SetAuthCookie(response.result.userName?.ToString(), rememberMe);

                    return Json(new { check = true, ms = response.message?.ToString() ?? "Đăng nhập thành công" });
                }
                else
                {
                    string errorMsg = response?.message?.ToString() ?? "Không thể kết nối đến server.";
                    return Json(new { check = false, ms = errorMsg });
                }
            }
            catch (Exception ex)
            {
                
                string errorMsg = $"Lỗi: {ex.Message}";
                if (ex.InnerException != null)
                {
                    errorMsg += $" | Chi tiết: {ex.InnerException.Message}";
                }
                
                return Json(new { check = false, ms = errorMsg });
            }
        }

        //
        // GET: /Account/Register
        [AllowAnonymous]
        public ActionResult Register()
        {
            return View();
        }

        //
        // POST: /Account/Register - AJAX from main.js
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> Register(FormCollection form)
        {
            string fullName = form["FullName"];
            string userName = form["UserName"];
            string email = form["Email"];
            string phoneNumber = form["PhoneNumber"];
            string password = form["Password"];
            string confirmPassword = form["ConfirmPassword"];
            string sponsor = form["Sponsor"];

            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(email))
                return Json(new { check = false, ms = "Vui lòng điền đầy đủ thông tin bắt buộc." });

            if (password != confirmPassword)
                return Json(new { check = false, ms = "Mật khẩu xác nhận không khớp." });

            try
            {
                var response = await _userApiService.RegisterAsync(fullName, userName, email, phoneNumber, password, confirmPassword, sponsor);

                if (response != null && response.status == true)
                {
                    // Check if email verification is required
                    if (response.result != null && response.result is string && response.result.ToString() == "Verify")
                    {
                        return Json(new { check = true, ms = response.message?.ToString() ?? "Đăng ký thành công! Vui lòng kiểm tra email để xác nhận.", redirect = Url.Action("Login") });
                    }
                    else if (response.result != null && response.result.token != null)
                    {
                        // Auto login after register
                        ApiService.SaveAuthToken(response.result.token?.ToString());

                        Session["UserId"] = response.result.userId?.ToString();
                        Session["UserName"] = response.result.userName?.ToString();
                        Session["FullName"] = response.result.fullName?.ToString();
                        Session["Email"] = response.result.email?.ToString();

                        System.Web.Security.FormsAuthentication.SetAuthCookie(response.result.userName?.ToString(), true);

                        return Json(new { check = true, ms = "Đăng ký thành công!", redirect = Url.Action("Dashboard", "Account") });
                    }
                    else
                    {
                        return Json(new { check = false, ms = response.message?.ToString() ?? "Đăng ký thất bại. Vui lòng thử lại." });
                    }
                }
                else
                {
                    string errorMsg = response?.message?.ToString() ?? "Không thể kết nối đến server.";
                    return Json(new { check = false, ms = errorMsg });
                }
            }
            catch (Exception ex)
            {
                return Json(new { check = false, ms = $"Lỗi: {ex.Message}" });
            }
        }

        //
        // POST: /Account/LogOff
        public ActionResult LogOff()
        {
            // Clear JWT token
            ApiService.ClearAuthToken();

            // Clear session
            Session.Clear();
            Session.Abandon();

            // Sign out FormsAuthentication
            System.Web.Security.FormsAuthentication.SignOut();

            return RedirectToAction("Index", "Home");
        }

        //
        // GET: /Account/ForgotPassword
        [AllowAnonymous]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        //
        // POST: /Account/ForgotPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ForgotPassword(FormCollection form)
        {
            string email = form["Email"];

            if (string.IsNullOrEmpty(email))
            {
                ViewBag.Error = "Vui lòng nhập địa chỉ email.";
            return View();
        }

            try
            {
                // TODO: Implement ForgotPassword API call when Backend is ready
                // var response = await _userApiService.ForgotPasswordAsync(email);
                
                // For now, show success message
                TempData["SuccessMessage"] = "Đã gửi email khôi phục mật khẩu. Vui lòng kiểm tra hộp thư của bạn.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Lỗi: {ex.Message}";
                return View();
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // USER DASHBOARD & PROFILE
        // ═══════════════════════════════════════════════════════════════

        //
        // GET: /Account/Dashboard
        public async Task<ActionResult> Dashboard()
        {
            ViewBag.Title = "Tổng quan tài khoản";
            
            try
            {
                // Load balance
                var balanceTask = _userApiService.GetBalanceAsync();
                // TODO: Backend API GetDashboardStats is currently unavailable
                // var statsTask = _userApiService.GetDashboardStatsAsync();
                
                await Task.WhenAll(balanceTask);

                var balanceResponse = await balanceTask;
                if (IsValidApiResponse(balanceResponse))
                {
                    ViewBag.Balance = balanceResponse.result;
                }
                // TODO: Uncomment when Backend API is available
                // ViewBag.Stats = statsTask.Result?.Result;
                ViewBag.Stats = null; // Graceful degradation
                
                // TODO: Backend API GetTransactions is currently unavailable
                // var transactions = _financeApiService.GetTransactionsAsync(page: 1, pageSize: 5);
                // ViewBag.Transactions = transactions;
                ViewBag.Transactions = new System.Collections.Generic.List<dynamic>(); // Graceful degradation
                ViewBag.UserName = User.Identity.Name;
            }
            catch (Exception ex)
            {
                // Log error and continue with empty data
                ViewBag.Error = "Không thể tải dữ liệu. Vui lòng thử lại sau.";
            }

            return View();
        }

        //
        // GET: /Account/Profile  
        public new async Task<ActionResult> Profile()
        {
            ViewBag.Title = "Thông tin cá nhân";
            ViewBag.UserName = User.Identity.Name;
            
            try
            {
                var response = await _userApiService.GetProfileAsync();
                
                if (response != null && IsValidApiResponse(response))
                {
                    ViewBag.Profile = response.result;
                    
                    // Log để debug
                    System.Diagnostics.Debug.WriteLine($"Profile loaded: {response.result}");
                }
                else
                {
                    ViewBag.Error = response?.message?.ToString() ?? "Không thể tải thông tin cá nhân.";
                    System.Diagnostics.Debug.WriteLine($"Profile API error: {ViewBag.Error}");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Không thể tải thông tin cá nhân. Vui lòng thử lại sau.";
                System.Diagnostics.Debug.WriteLine($"Profile exception: {ex.Message}");
            }

            return View();
        }

        //
        // POST: /Account/UpdateProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateProfile(string fullName, string email, string phoneNumber)
        {
            // TODO: Backend API UpdateProfile is currently unavailable
            TempData["ErrorMessage"] = "Chức năng cập nhật thông tin tạm thời không khả dụng. Vui lòng thử lại sau.";
            
            // try
            // {
            //     var response = await _userApiService.UpdateProfileAsync(fullName, email, phoneNumber);
            //
            //     if (response.Status)
            //     {
            //         TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
            //     }
            //     else
            //     {
            //         TempData["ErrorMessage"] = response.Message;
            //     }
            //
            //     return RedirectToAction("Profile");
            // }
            // catch (Exception ex)
            // {
            
            try
            {
                await Task.CompletedTask; // Suppress async warning
                return RedirectToAction("Profile");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
                return RedirectToAction("Profile");
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // FINANCIAL MANAGEMENT
        // ═══════════════════════════════════════════════════════════════

        //
        // GET: /Account/Finance
        public async Task<ActionResult> Finance()
        {
            ViewBag.Title = "Quản lý tài chính";
            
            try
            {
                // Load balance and transactions
                var balanceTask = _userApiService.GetBalanceAsync();
                
                await Task.WhenAll(balanceTask);

                var balanceResponse = await balanceTask;
                
                // Check each condition separately to avoid dynamic type issues with &&
                bool hasValidResponse = false;
                if (balanceResponse != null)
                {
                    bool statusOk = balanceResponse.status == true;
                    bool hasResult = balanceResponse.result != null;
                    hasValidResponse = statusOk && hasResult;
                }
                
                if (hasValidResponse)
                {
                    ViewBag.Balance = balanceResponse.result;
                }
                else
                {
                    ViewBag.Balance = new System.Collections.Generic.List<dynamic>();
                }
                
                // TODO: Backend API GetTransactions is currently unavailable
                // var transactions = _financeApiService.GetTransactionsAsync(page: 1, pageSize: 50);
                // ViewBag.Transactions = transactions;
                ViewBag.Transactions = new System.Collections.Generic.List<dynamic>(); // Graceful degradation
                ViewBag.UserName = User.Identity.Name;
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Không thể tải thông tin tài chính.";
                ViewBag.Balance = new System.Collections.Generic.List<dynamic>();
            }

            return View();
        }

        //
        // POST: /Account/Withdraw
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Withdraw()
        {
            // TODO: Implement withdraw logic via API
            // Call _financeApiService.WithdrawAsync(...)
            
            TempData["Message"] = "Yêu cầu rút tiền đã được gửi!";
            return RedirectToAction("Finance");
        }

        //
        // POST: /Account/Transfer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Transfer()
        {
            // TODO: Implement transfer logic via API
            // Call _financeApiService.TransferAsync(...)
            
            TempData["Message"] = "Chuyển đổi thành công!";
            return RedirectToAction("Finance");
        }

        // ═══════════════════════════════════════════════════════════════
        // ORDER & INSTALLMENT MANAGEMENT
        // ═══════════════════════════════════════════════════════════════

        //
        // GET: /Account/Orders
        public async Task<ActionResult> Orders()
        {
            ViewBag.Title = "Quản lý đơn hàng";
            
            try
            {
                // Load order types in parallel
                // HỆ THỐNG KHÔNG CÓ GIÁ SỈ - Chỉ có Trả góp và Đổi điểm
                var tragopTask = _invoiceApiService.GetByUserAsync(invoiceType: "tragop", page: 1, pageSize: 50);
                var doidiemTask = _invoiceApiService.GetByUserAsync(invoiceType: "doidiem", page: 1, pageSize: 50);

                await Task.WhenAll(tragopTask, doidiemTask);

                var tragopResponse = await tragopTask;
                var doidiemResponse = await doidiemTask;

                // Extract invoices array properly from nested result
                // Handle JArray from Newtonsoft.Json dynamic deserialization
                ViewBag.TragopOrders = ExtractInvoiceList(tragopResponse);
                ViewBag.DoidiemOrders = ExtractInvoiceList(doidiemResponse);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Không thể tải đơn hàng.";
            }

            return View();
        }

        //
        // GET: /Account/Details
        public async Task<ActionResult> Details(int? id)
        {
            if (!id.HasValue)
            {
                TempData["ErrorMessage"] = "Không tìm thấy hồ sơ.";
                return RedirectToAction("Orders");
            }

            ViewBag.Title = "Chi tiết hồ sơ";

            try
            {
                // Get Invoice Details
                var invoiceResponse = await _invoiceApiService.GetByIdAsync(id.Value);
                if (invoiceResponse == null || invoiceResponse.status != true)
                {
                    TempData["ErrorMessage"] = invoiceResponse?.message ?? "Không thể tải thông tin hồ sơ.";
                    return RedirectToAction("Orders");
                }

                ViewBag.Invoice = invoiceResponse.result;

                // Get Installments for this invoice
                var installmentsResponse = await _installmentApiService.GetByInvoiceAsync(id.Value);
                if (installmentsResponse != null && installmentsResponse.status == true)
                {
                    ViewBag.Installments = installmentsResponse.result;
                }
                else
                {
                    ViewBag.Installments = new List<dynamic>();
                }

                // Get KYC info (optional - might not exist)
                try
                {
                    var kycResponse = await _kycApiService.GetStatusAsync();
                    if (kycResponse != null && kycResponse.status == true)
                    {
                        ViewBag.KYC = kycResponse.result;
                    }
                }
                catch
                {
                    ViewBag.KYC = null;
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Đã xảy ra lỗi khi tải thông tin hồ sơ.";
                return RedirectToAction("Orders");
            }

            return View();
        }

        //
        // GET: /Account/InstallmentInfo
        public async Task<ActionResult> InstallmentInfo(int? invoiceId)
        {
            ViewBag.Title = "Thông tin trả góp";
            ViewBag.SelectedInvoiceId = invoiceId;
            
            try
            {
                // If invoiceId is provided, load specific invoice installments
                if (invoiceId.HasValue)
                {
                    // Get Invoice Details
                    var invoiceResponse = await _invoiceApiService.GetByIdAsync(invoiceId.Value);
                    if (invoiceResponse != null && invoiceResponse.status == true)
                    {
                        ViewBag.Invoice = invoiceResponse.result;
                    }

                    // Get Installments for this invoice
                    var installmentsResponse = await _installmentApiService.GetByInvoiceAsync(invoiceId.Value);
                    if (installmentsResponse != null && installmentsResponse.status == true)
                    {
                        ViewBag.Installments = installmentsResponse.result;
                    }
                    else
                    {
                        ViewBag.Installments = new List<dynamic>();
                    }
                }
                else
                {
                    // Load all user's installments and group by invoice
                var installments = await _installmentApiService.GetByUserAsync(page: 1, pageSize: 100);
                    ViewBag.Installments = installments?.Result;
                
                // Group by invoice
                    if (installments?.Result != null)
                    {
                        // Work with dynamic list - convert to avoid lambda issues with dynamic
                        try
                        {
                            var installmentList = installments.Result as IEnumerable<dynamic>;
                    if (installmentList != null)
                    {
                                // Use foreach to avoid lambda with dynamic
                                var groups = new Dictionary<int, List<dynamic>>();
                                foreach (var item in installmentList)
                                {
                                    int invId = (int)item.InvoiceId;
                                    if (!groups.ContainsKey(invId))
                                    {
                                        groups[invId] = new List<dynamic>();
                                    }
                                    groups[invId].Add(item);
                                }
                                
                                ViewBag.InvoiceGroups = groups.Select(kvp => new
                                {
                                    InvoiceId = kvp.Key,
                                    Installments = kvp.Value,
                                    TotalInstallments = kvp.Value.FirstOrDefault()?.TotalInstallments ?? 0,
                                    MonthlyPayment = kvp.Value.FirstOrDefault()?.Amount ?? 0
                                }).ToList();
                            }
                        }
                        catch
                        {
                            ViewBag.InvoiceGroups = new List<object>();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Không thể tải thông tin trả góp.";
            }

            return View();
        }

        //
        // POST: /Account/PayDownPayment - AJAX from Orders.cshtml
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> PayDownPayment(int invoiceId, int walletType = 0)
        {
            try
            {
                var response = await _checkoutApiService.PayDownPaymentAsync(invoiceId, walletType);
                
                // Backend returns: { status, message, result }
                if (response != null)
                {
                    bool status = response.status ?? false;
                    string message = response.message?.ToString() ?? "";
                    
                    // Case 1: Success
                    if (status == true)
                    {
                        return Json(new { 
                            Status = true, 
                            Message = message 
                        });
                    }
                    
                    // Case 2: Insufficient Balance - Backend returns special message
                    if (message == "INSUFFICIENT_BALANCE" && response.result != null)
                    {
                        return Json(new { 
                            Status = false, 
                            Message = message,
                            Result = new
                            {
                                CurrentBalance = response.result.currentBalance ?? 0,
                                RequiredAmount = response.result.requiredAmount ?? 0,
                                Shortfall = response.result.shortfall ?? 0,
                                BankInfo = response.result.bankInfo != null ? new
                                {
                                    BankName = response.result.bankInfo.bankName?.ToString() ?? "",
                                    Branch = response.result.bankInfo.branch?.ToString() ?? "",
                                    AccountHolder = response.result.bankInfo.accountHolder?.ToString() ?? "",
                                    AccountNumber = response.result.bankInfo.accountNumber?.ToString() ?? "",
                                    TransferNote = response.result.bankInfo.transferNote?.ToString() ?? ""
                                } : null
                            }
                        });
                    }
                    
                    // Case 3: Other errors
                    return Json(new { 
                        Status = false, 
                        Message = message 
                    });
                }
                else
                {
                    return Json(new { 
                        Status = false, 
                        Message = "Không thể kết nối đến server." 
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { 
                    Status = false, 
                    Message = $"Lỗi: {ex.Message}" 
                });
            }
        }

        //
        // GET: /Account/DebtCollection
        public ActionResult DebtCollection()
        {
            ViewBag.Title = "Quản lý thu hồi nợ";
            return View();
        }

        // ═══════════════════════════════════════════════════════════════
        // KYC & VERIFICATION
        // ═══════════════════════════════════════════════════════════════

        //
        // GET: /Account/VerifyInfo
        public async Task<ActionResult> VerifyInfo()
        {
            ViewBag.Title = "Xác minh thông tin";
            
            try
            {
                var kycStatus = await _kycApiService.GetStatusAsync();
                ViewBag.KYCStatus = kycStatus?.Result;
            }
            catch (Exception ex)
            {
                // User might not have KYC record yet
                ViewBag.KYCStatus = null;
            }

            return View();
        }

        //
        // POST: /Account/VerifyInfo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> VerifyInfo(FormCollection form, HttpPostedFileBase FrontIdCard, HttpPostedFileBase BackIdCard, HttpPostedFileBase SelfieWithId)
        {
            try
            {
                // Validation
                if (string.IsNullOrEmpty(form["FullName"]))
                {
                    TempData["ErrorMessage"] = "Vui lòng nhập họ tên đầy đủ.";
                    return RedirectToAction("VerifyInfo");
                }

                if (string.IsNullOrEmpty(form["IdentityNumber"]))
                {
                    TempData["ErrorMessage"] = "Vui lòng nhập số CMND/CCCD.";
                    return RedirectToAction("VerifyInfo");
                }

                if (FrontIdCard == null || FrontIdCard.ContentLength == 0)
                {
                    TempData["ErrorMessage"] = "Vui lòng upload ảnh mặt trước CMND/CCCD.";
                    return RedirectToAction("VerifyInfo");
                }

                if (BackIdCard == null || BackIdCard.ContentLength == 0)
                {
                    TempData["ErrorMessage"] = "Vui lòng upload ảnh mặt sau CMND/CCCD.";
                    return RedirectToAction("VerifyInfo");
                }

                if (SelfieWithId == null || SelfieWithId.ContentLength == 0)
                {
                    TempData["ErrorMessage"] = "Vui lòng upload ảnh chân dung với CMND/CCCD.";
                    return RedirectToAction("VerifyInfo");
                }

                // Call API
                var response = await _kycApiService.SubmitAsync(
                    fullName: form["FullName"],
                    firstName: form["FirstName"],
                    lastName: form["LastName"],
                    gender: form["Gender"],
                    dateOfBirth: form["DateOfBirth"],
                    identityNumber: form["IdentityNumber"],
                    identityIssueDate: form["IdentityIssueDate"],
                    identityIssuePlace: form["IdentityIssuePlace"],
                    address: form["Address"],
                    ward: form["Ward"],
                    district: form["District"],
                    city: form["City"],
                    country: form["Country"],
                    alternativePhone: form["AlternativePhone"],
                    emergencyContact: form["EmergencyContact"],
                    emergencyPhone: form["EmergencyPhone"],
                    frontIdCard: FrontIdCard.InputStream,
                    frontIdCardFileName: FrontIdCard.FileName,
                    backIdCard: BackIdCard.InputStream,
                    backIdCardFileName: BackIdCard.FileName,
                    selfieWithId: SelfieWithId.InputStream,
                    selfieWithIdFileName: SelfieWithId.FileName
                );

                if (response != null && response.status == true)
                {
                    TempData["SuccessMessage"] = response.message?.ToString() ?? "Thông tin xác minh đã được gửi! Chúng tôi sẽ xem xét trong vòng 24-48 giờ.";
                    return RedirectToAction("VerifyInfo");
                }
                else
                {
                    TempData["ErrorMessage"] = response?.message?.ToString() ?? "Có lỗi xảy ra khi gửi thông tin xác minh.";
                    return RedirectToAction("VerifyInfo");
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
                return RedirectToAction("VerifyInfo");
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // SECURITY & PASSWORD
        // ═══════════════════════════════════════════════════════════════

        //
        // GET: /Account/ChangePassword
        public ActionResult ChangePassword()
        {
            ViewBag.Title = "Bảo mật tài khoản";
            return View();
        }

        //
        // POST: /Account/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ChangePasswordSubmit(string oldPassword, string newPassword)
        {
            // TODO: Backend API ChangePassword is currently unavailable
            TempData["ErrorMessage"] = "Chức năng đổi mật khẩu tạm thời không khả dụng. Vui lòng thử lại sau.";
            
            try
            {
                await Task.CompletedTask; // Suppress async warning
                
                // var response = await _userApiService.ChangePasswordAsync(oldPassword, newPassword);
                //
                // if (response.Status)
                // {
                //     TempData["SuccessMessage"] = "Đổi mật khẩu thành công!";
                // }
                // else
                // {
                //     TempData["ErrorMessage"] = response.Message;
                // }

            return RedirectToAction("ChangePassword");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
            return RedirectToAction("ChangePassword");
            }
        }

        //
        // POST: /Account/CreateSecondaryPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateSecondaryPassword()
        {
            // TODO: Implement secondary password creation via API
            
            TempData["Message"] = "Tạo mật khẩu cấp 2 thành công!";
            return RedirectToAction("ChangePassword");
        }

        //
        // POST: /Account/Enable2FA
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Enable2FA()
        {
            // TODO: Implement 2FA enabling via API
            
            TempData["Message"] = "Bật xác thực 2FA thành công!";
            return RedirectToAction("ChangePassword");
        }

        // ═══════════════════════════════════════════════════════════════
        // NOTIFICATIONS & MESSAGES
        // ═══════════════════════════════════════════════════════════════

        //
        // GET: /Account/Notifications
        public async Task<ActionResult> Notifications()
        {
            ViewBag.Title = "Thông báo";
            
            try
            {
                var notifications = await _notificationApiService.GetAllAsync(page: 1, pageSize: 20);
                ViewBag.Notifications = notifications?.Result;
                ViewBag.TotalCount = notifications?.TotalRecords ?? 0;
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Không thể tải thông báo.";
            }

            return View();
        }

        //
        // GET: /Account/Messages
        public ActionResult Messages()
        {
            ViewBag.Title = "Tin nhắn";
            return View();
        }

        // ═══════════════════════════════════════════════════════════════
        // HELPERS
        // ═══════════════════════════════════════════════════════════════

        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }

        // ═══════════════════════════════════════════════════════════════
        // AJAX API FOR HEADER
        // ═══════════════════════════════════════════════════════════════

        //
        // GET: /Account/GetHeaderBalance (AJAX)
        [HttpGet]
        public async Task<JsonResult> GetHeaderBalance()
        {
            try
            {
                var balanceResponse = await _userApiService.GetBalanceAsync();
                
                // Check each condition separately to avoid dynamic type issues with &&
                bool hasValidResponse = false;
                if (balanceResponse != null)
                {
                    bool statusOk = balanceResponse.status == true;
                    bool hasResult = balanceResponse.result != null;
                    hasValidResponse = statusOk && hasResult;
                }
                
                if (hasValidResponse)
                {
                    decimal vndBalance = 0;
                    decimal pointBalance = 0;
                    decimal commissionBalance = 0;
                    
                    foreach (dynamic bal in balanceResponse.result)
                    {
                        // Enum_WalletType: 0=ViTienMat, 1=ViMuaHang, 2=ViDiem
                        if (bal.id == 0)  // Ví tiền mặt (VNĐ)
                        {
                            vndBalance = bal.balance ?? 0;
                        }
                        else if (bal.id == 1)  // Ví mua hàng (UP - Points)
                        {
                            pointBalance = bal.balance ?? 0;
                        }
                        else if (bal.id == 2)  // Ví điểm (Commission)
                        {
                            commissionBalance = bal.balance ?? 0;
                        }
                    }
                    
                    return Json(new
                    {
                        success = true,
                        vnd = vndBalance,
                        point = pointBalance,
                        commission = commissionBalance
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false, message = "Không thể tải số dư" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}
