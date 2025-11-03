using System;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using UTOTraGop.Services;

namespace UTOTraGop.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserApiService _userApiService = new UserApiService();
        private readonly FinanceApiService _financeApiService = new FinanceApiService();
        private readonly KYCApiService _kycApiService = new KYCApiService();
        private readonly ReferralApiService _referralApiService = new ReferralApiService();
        private readonly NotificationApiService _notificationApiService = new NotificationApiService();
        private readonly InstallmentApiService _installmentApiService = new InstallmentApiService();

        // ═══════════════════════════════════════════════════════════════
        // GET: Profile/Dashboard
        // ═══════════════════════════════════════════════════════════════
        public async Task<ActionResult> Dashboard()
        {
            ViewBag.Title = "Tổng quan tài khoản";

            try
            {
                // Load dashboard data parallel
                // TODO: Backend API GetDashboardStats is currently unavailable
                // var statsTask = _userApiService.GetDashboardStatsAsync();
                var balanceTask = _userApiService.GetBalanceAsync();
                var referralTask = _referralApiService.GetReferralInfoAsync();

                await Task.WhenAll(balanceTask, referralTask);

                // TODO: Uncomment when Backend API is available
                // var statsResponse = await statsTask;
                // if (statsResponse != null && statsResponse.Status && statsResponse.Result != null)
                // {
                //     ViewBag.Stats = statsResponse.Result;
                // }
                ViewBag.Stats = null; // Graceful degradation

                var balanceResponse = await balanceTask;
                if (balanceResponse != null && balanceResponse.Status && balanceResponse.Result != null)
                {
                    ViewBag.Balance = balanceResponse.Result;
                }

                var referralResponse = await referralTask;
                if (referralResponse != null && referralResponse.Status && referralResponse.Result != null)
                {
                    ViewBag.ReferralInfo = referralResponse.Result;
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Lỗi: {ex.Message}";
            }

            return View();
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Profile/Index
        // ═══════════════════════════════════════════════════════════════
        public async Task<ActionResult> Index()
        {
            ViewBag.Title = "Thông tin cá nhân";

            try
            {
                var response = await _userApiService.GetProfileAsync();

                if (response != null && response.status && response.result != null)
                {
                    ViewBag.Profile = response.result;
                }
                else
                {
                    ViewBag.ErrorMessage = response?.Message ?? "Không thể tải thông tin cá nhân";
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Lỗi: {ex.Message}";
            }

            return View();
        }

        // ═══════════════════════════════════════════════════════════════
        // POST: Profile/Update
        // ═══════════════════════════════════════════════════════════════
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Update(string fullName, string email, string phoneNumber)
        {
            // TODO: Backend API UpdateProfile is currently unavailable
            TempData["ErrorMessage"] = "Chức năng cập nhật thông tin tạm thời không khả dụng. Vui lòng thử lại sau.";
            
            // try
            // {
            //     var response = await _userApiService.UpdateProfileAsync(fullName, email, phoneNumber);
            //
            //     if (response != null && response.status)
            //     {
            //         TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
            //     }
            //     else
            //     {
            //         TempData["ErrorMessage"] = response?.Message ?? "Không thể cập nhật thông tin";
            //     }
            // }
            // catch (Exception ex)
            // {
            //     TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
            // }
            
            await Task.CompletedTask; // Suppress async warning

            return RedirectToAction("Index");
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Profile/Finance
        // ═══════════════════════════════════════════════════════════════
        public async Task<ActionResult> Finance()
        {
            ViewBag.Title = "Quản lý tài chính";

            try
            {
                var balanceTask = _userApiService.GetBalanceAsync();
                // TODO: Backend API GetTransactions is currently unavailable
                // var transactionsTask = _userApiService.GetTransactionsAsync(1, 20);

                await Task.WhenAll(balanceTask);

                var balanceResponse = await balanceTask;
                if (balanceResponse != null && balanceResponse.Status && balanceResponse.Result != null)
                {
                    ViewBag.Balance = balanceResponse.Result;
                }

                // TODO: Uncomment when Backend API is available
                // var transactionsResponse = await transactionsTask;
                // if (transactionsResponse != null && transactionsResponse.Status && transactionsResponse.Result != null)
                // {
                //     ViewBag.Transactions = transactionsResponse.Result;
                // }
                ViewBag.Transactions = new System.Collections.Generic.List<dynamic>(); // Graceful degradation
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Lỗi: {ex.Message}";
            }

            return View();
        }

        // ═══════════════════════════════════════════════════════════════
        // POST: Profile/Deposit
        // ═══════════════════════════════════════════════════════════════
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Deposit(int walletType, decimal amount, string bankName, string bankAccount, string transactionRef)
        {
            try
            {
                var response = await _financeApiService.DepositAsync(walletType, amount, bankName, bankAccount, transactionRef);

                if (response != null && response.status)
                {
                    TempData["SuccessMessage"] = "Nạp tiền thành công!";
                }
                else
                {
                    TempData["ErrorMessage"] = response?.Message ?? "Không thể nạp tiền";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
            }

            return RedirectToAction("Finance");
        }

        // ═══════════════════════════════════════════════════════════════
        // POST: Profile/Withdraw
        // ═══════════════════════════════════════════════════════════════
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Withdraw(int walletType, decimal amount, string bankName, string bankAccount, string note = null)
        {
            try
            {
                var response = await _financeApiService.WithdrawAsync(walletType, amount, bankName, bankAccount, note);

                if (response != null && response.status)
                {
                    TempData["SuccessMessage"] = "Yêu cầu rút tiền đã được gửi!";
                }
                else
                {
                    TempData["ErrorMessage"] = response?.Message ?? "Không thể rút tiền";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
            }

            return RedirectToAction("Finance");
        }

        // ═══════════════════════════════════════════════════════════════
        // POST: Profile/TransferPoints
        // ═══════════════════════════════════════════════════════════════
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> TransferPoints(int fromWalletType, int toWalletType, decimal amount, string note = null)
        {
            try
            {
                var response = await _financeApiService.TransferPointsAsync(fromWalletType, toWalletType, amount, note);

                if (response != null && response.status)
                {
                    TempData["SuccessMessage"] = "Chuyển đổi điểm thành công!";
                }
                else
                {
                    TempData["ErrorMessage"] = response?.Message ?? "Không thể chuyển đổi điểm";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
            }

            return RedirectToAction("Finance");
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Profile/ChangePassword
        // ═══════════════════════════════════════════════════════════════
        public ActionResult ChangePassword()
        {
            ViewBag.Title = "Đổi mật khẩu";
            return View();
        }

        // ═══════════════════════════════════════════════════════════════
        // POST: Profile/ChangePassword
        // ═══════════════════════════════════════════════════════════════
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            try
            {
                if (newPassword != confirmPassword)
                {
                    TempData["ErrorMessage"] = "Mật khẩu mới không khớp!";
                    return RedirectToAction("ChangePassword");
                }

                // TODO: Backend API ChangePassword is currently unavailable
                TempData["ErrorMessage"] = "Chức năng đổi mật khẩu tạm thời không khả dụng. Vui lòng thử lại sau.";
                
                // var response = await _userApiService.ChangePasswordAsync(currentPassword, newPassword);
                //
                // if (response != null && response.status)
                // {
                //     TempData["SuccessMessage"] = "Đổi mật khẩu thành công!";
                // }
                // else
                // {
                //     TempData["ErrorMessage"] = response?.Message ?? "Không thể đổi mật khẩu";
                // }
                
                await Task.CompletedTask; // Suppress async warning
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
            }

            return RedirectToAction("ChangePassword");
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Profile/KYC
        // ═══════════════════════════════════════════════════════════════
        public async Task<ActionResult> KYC()
        {
            ViewBag.Title = "Xác minh danh tính (KYC)";

            try
            {
                var response = await _kycApiService.GetStatusAsync();

                if (response != null && response.status && response.result != null)
                {
                    ViewBag.KYCStatus = response.result;
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Lỗi: {ex.Message}";
            }

            return View();
        }

        // ═══════════════════════════════════════════════════════════════
        // POST: Profile/SubmitKYC
        // ═══════════════════════════════════════════════════════════════
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SubmitKYC(
            string fullName,
            string idNumber,
            string idType,
            HttpPostedFileBase frontImage,
            HttpPostedFileBase backImage,
            HttpPostedFileBase selfieImage)
        {
            try
            {
                // Convert HttpPostedFileBase to Stream and extract filenames
                // Call with new signature - pass null for optional fields
                var response = await _kycApiService.SubmitAsync(
                    fullName: fullName,
                    firstName: null,
                    lastName: null,
                    gender: null,
                    dateOfBirth: null,
                    identityNumber: idNumber,
                    identityIssueDate: null,
                    identityIssuePlace: null,
                    address: null,
                    ward: null,
                    district: null,
                    city: null,
                    country: null,
                    alternativePhone: null,
                    emergencyContact: null,
                    emergencyPhone: null,
                    frontIdCard: frontImage?.InputStream,
                    frontIdCardFileName: frontImage?.FileName,
                    backIdCard: backImage?.InputStream,
                    backIdCardFileName: backImage?.FileName,
                    selfieWithId: selfieImage?.InputStream,
                    selfieWithIdFileName: selfieImage?.FileName
                );

                if (response != null && response.status)
                {
                    TempData["SuccessMessage"] = "Gửi thông tin xác minh thành công! Chúng tôi sẽ xem xét trong 24-48 giờ.";
                }
                else
                {
                    TempData["ErrorMessage"] = response?.Message ?? "Không thể gửi thông tin xác minh";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
            }

            return RedirectToAction("KYC");
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Profile/Referral
        // ═══════════════════════════════════════════════════════════════
        public async Task<ActionResult> Referral()
        {
            ViewBag.Title = "Giới thiệu bạn bè";

            try
            {
                var infoTask = _referralApiService.GetReferralInfoAsync();
                var linkTask = _referralApiService.GetReferralLinkAsync();

                await Task.WhenAll(infoTask, linkTask);

                var infoResponse = await infoTask;
                if (infoResponse != null && infoResponse.Status && infoResponse.Result != null)
                {
                    ViewBag.ReferralInfo = infoResponse.Result;
                }

                var linkResponse = await linkTask;
                if (linkResponse != null && linkResponse.Status && linkResponse.Result != null)
                {
                    ViewBag.ReferralLink = linkResponse.Result;
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Lỗi: {ex.Message}";
            }

            return View();
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Profile/Notifications
        // ═══════════════════════════════════════════════════════════════
        public async Task<ActionResult> Notifications(int page = 1)
        {
            ViewBag.Title = "Thông báo";
            ViewBag.CurrentPage = page;

            try
            {
                var response = await _notificationApiService.GetAllAsync(page, 20);

                if (response != null && response.status && response.result != null)
                {
                    ViewBag.Notifications = response.result;
                }
                else
                {
                    ViewBag.Notifications = new System.Collections.Generic.List<dynamic>();
                }
            }
            catch (Exception ex)
            {
                ViewBag.Notifications = new System.Collections.Generic.List<dynamic>();
                ViewBag.ErrorMessage = $"Lỗi: {ex.Message}";
            }

            return View();
        }

        // ═══════════════════════════════════════════════════════════════
        // POST: Profile/MarkNotificationAsRead - AJAX
        // ═══════════════════════════════════════════════════════════════
        [HttpPost]
        public async Task<JsonResult> MarkNotificationAsRead(int notificationId)
        {
            try
            {
                var response = await _notificationApiService.MarkAsReadAsync(notificationId);

                return Json(new
                {
                    success = response?.Status ?? false,
                    message = response?.Message ?? ""
                });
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
        // POST: Profile/MarkAllNotificationsAsRead - AJAX
        // ═══════════════════════════════════════════════════════════════
        [HttpPost]
        public async Task<JsonResult> MarkAllNotificationsAsRead()
        {
            try
            {
                var response = await _notificationApiService.MarkAllAsReadAsync();

                return Json(new
                {
                    success = response?.Status ?? false,
                    message = response?.Message ?? ""
                });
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
        // GET: Profile/Installments - Lịch trả góp
        // ═══════════════════════════════════════════════════════════════
        public async Task<ActionResult> Installments(int page = 1)
        {
            ViewBag.Title = "Lịch trả góp";
            ViewBag.CurrentPage = page;

            try
            {
                var response = await _installmentApiService.GetByUserAsync(page, 20);

                if (response != null && response.status && response.result != null)
                {
                    ViewBag.Installments = response.result;
                }
                else
                {
                    ViewBag.Installments = new System.Collections.Generic.List<dynamic>();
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
        // Backward compatibility redirects
        // ═══════════════════════════════════════════════════════════════
        public ActionResult Orders()
        {
            return RedirectToAction("Index", "Order");
        }

        public ActionResult DebtCollection()
        {
            return RedirectToAction("Overdue", "Order");
        }

        public ActionResult InstallmentInfo()
        {
            return RedirectToAction("Installments");
        }

        public ActionResult VerifyInfo()
        {
            return RedirectToAction("KYC");
        }
    }
}