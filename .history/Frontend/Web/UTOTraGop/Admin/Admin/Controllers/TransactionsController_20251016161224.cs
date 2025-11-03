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
                var response = await _apiService.GetTransactionsAsync(page, 25, type, status, fromDate, toDate);
                
                if (response.Status && response.Data != null)
                {
                    var transactions = response.Data.Select(t => new
                    {
                        id = t.Id,
                        time = t.TransactionDate.ToString("dd-MM-yyyy HH:mm"),
                        sender = t.SenderName ?? "",
                        receiver = t.ReceiverName ?? "",
                        invoiceNumber = t.TransactionCode,
                        amount = t.Amount,
                        transactionType = t.Type,
                        category = t.Category ?? "",
                        walletType = t.WalletType ?? "",
                        status = t.Status,
                        note = t.Note ?? ""
                    }).ToList();

                    return Json(new { success = true, data = transactions });
                }
                else
                {
                    return Json(new { 
                        success = false, 
                        message = response.Message ?? "Không thể tải danh sách giao dịch" 
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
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
