using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Admin.Services;
using Admin.Models.DTOs;

namespace Admin.Controllers
{
    public class TransactionsController : Controller
    {
        private readonly AdminApiService _apiService;

        public TransactionsController()
        {
            _apiService = new AdminApiService();
        }

        // GET: Transactions
        public ActionResult Index()
        {
            ViewBag.Title = "Quản lý giao dịch";
            return View();
        }

        // POST: Transactions/GetTransactions
        [HttpPost]
        public async Task<JsonResult> GetTransactions(int page = 1, DateTime? fromDate = null, DateTime? toDate = null, string keyword = "", int? type = null, int? status = null)
        {
            try
            {
                // Log the request for debugging
                System.Diagnostics.Debug.WriteLine($"GetTransactions called - Page: {page}, Type: {type}, Status: {status}, FromDate: {fromDate}, ToDate: {toDate}");
                
                var response = await _apiService.GetTransactionsAsync(page, 25, type, status, fromDate, toDate);
                
                if (response.Status && response.Data != null)
                {
                    var transactions = response.Data.Select(t => new
                    {
                        id = t.TransactionId,
                        time = t.TransactionDate.ToString("dd-MM-yyyy HH:mm"),
                        sender = t.FullName ?? t.Username ?? "N/A",
                        receiver = t.FullName ?? t.Username ?? "N/A",
                        invoiceNumber = "GD" + t.TransactionId.ToString("D6"),
                        amount = t.Amount,
                        transactionType = t.TypeText ?? GetTransactionTypeText(t.Type),
                        category = t.Description ?? "",
                        walletType = GetWalletTypeText(t.Type),
                        status = t.StatusText ?? GetStatusText(t.Status),
                        note = t.Description ?? ""
                    }).ToList();

                    System.Diagnostics.Debug.WriteLine($"Returning {transactions.Count} transactions");
                    return Json(new { success = true, data = transactions }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"API returned error: {response.Message}");
                    return Json(new { 
                        success = false, 
                        message = response.Message ?? "Không thể tải danh sách giao dịch" 
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Exception in GetTransactions: {ex.Message}");
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        private string GetTransactionTypeText(int type)
        {
            switch (type)
            {
                case 1: return "Nạp tiền";
                case 2: return "Rút tiền";
                case 3: return "Chuyển tiền";
                case 4: return "Mua hàng";
                case 5: return "Hoàn tiền";
                case 6: return "Hoa hồng";
                default: return "Khác";
            }
        }

        private string GetWalletTypeText(int type)
        {
            switch (type)
            {
                case 1:
                case 2:
                case 3: return "Ví tiền mặt";
                case 4: return "Ví tiêu dùng";
                case 5: return "Ví tiền mặt";
                case 6: return "Ví thưởng";
                default: return "Ví tiền mặt";
            }
        }

        private string GetStatusText(int status)
        {
            switch (status)
            {
                case 0: return "Đang xử lý";
                case 1: return "Thành công";
                case 2: return "Thất bại";
                case 3: return "Đã hủy";
                default: return "Không xác định";
            }
        }

        // POST: Transactions/ExportExcel
        [HttpPost]
        public ActionResult ExportExcel(DateTime? fromDate, DateTime? toDate, string keyword, string transactionType, string status)
        {
            try
            {
                // TODO: Implement Excel export
                return Json(new { success = true, message = "Đang xuất file..." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: Transactions/Details/5
        public ActionResult Details(int id)
        {
            ViewBag.Title = "Chi tiết giao dịch";
            return View();
        }
    }
}
