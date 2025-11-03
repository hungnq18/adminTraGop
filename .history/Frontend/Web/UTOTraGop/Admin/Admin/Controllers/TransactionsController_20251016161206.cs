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
        public JsonResult GetTransactions(DateTime? fromDate, DateTime? toDate, string keyword, string transactionType, string status)
        {
            try
            {
                var filteredTransactions = _sampleTransactions.AsEnumerable();
                
                // Filter by date range
                if (fromDate.HasValue)
                {
                    filteredTransactions = filteredTransactions.Where(t => t.Time >= fromDate.Value);
                }
                
                if (toDate.HasValue)
                {
                    filteredTransactions = filteredTransactions.Where(t => t.Time <= toDate.Value);
                }
                
                // Filter by keyword
                if (!string.IsNullOrEmpty(keyword))
                {
                    filteredTransactions = filteredTransactions.Where(t =>
                        t.Sender.ToLower().Contains(keyword.ToLower()) ||
                        t.Receiver.ToLower().Contains(keyword.ToLower()) ||
                        t.InvoiceNumber.ToLower().Contains(keyword.ToLower())
                    );
                }
                
                // Filter by transaction type
                if (!string.IsNullOrEmpty(transactionType) && transactionType != "Tất cả")
                {
                    filteredTransactions = filteredTransactions.Where(t => t.TransactionType == transactionType);
                }
                
                // Filter by status
                if (!string.IsNullOrEmpty(status) && status != "Tất cả")
                {
                    filteredTransactions = filteredTransactions.Where(t => t.Status == status);
                }
                
                var transactions = filteredTransactions.Select(t => new
                {
                    id = t.Id,
                    time = t.Time.ToString("dd-MM-yyyy HH:mm"),
                    sender = t.Sender,
                    receiver = t.Receiver,
                    invoiceNumber = t.InvoiceNumber,
                    amount = t.Amount,
                    transactionType = t.TransactionType,
                    category = t.Category,
                    walletType = t.WalletType,
                    status = t.Status,
                    note = t.Note
                }).ToList();

                return Json(new { success = true, data = transactions });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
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
