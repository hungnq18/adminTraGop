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
        // Sample transactions data with variety
        private static List<dynamic> _sampleTransactions = new List<dynamic>
        {
            new { Id = 1, Time = DateTime.Now.AddHours(-2), Sender = "KH001", Receiver = "VP001", InvoiceNumber = "GD001", Amount = -25500000m, TransactionType = "Mua hàng", Category = "Ví tiêu dùng", WalletType = "Ví tiền mặt", Status = "Thành công", Note = "Thanh toán đơn hàng HD001" },
            new { Id = 2, Time = DateTime.Now.AddHours(-5), Sender = "KH002", Receiver = "KH002", InvoiceNumber = "GD002", Amount = 10000000m, TransactionType = "Nạp tiền", Category = "Ví tiền mặt", WalletType = "Ví tiền mặt", Status = "Thành công", Note = "Nạp tiền vào ví" },
            new { Id = 3, Time = DateTime.Now.AddHours(-8), Sender = "KH003", Receiver = "SYSTEM", InvoiceNumber = "GD003", Amount = -5000000m, TransactionType = "Rút tiền", Category = "Ví tiền mặt", WalletType = "Ví tiền mặt", Status = "Đang xử lý", Note = "Yêu cầu rút tiền" },
            new { Id = 4, Time = DateTime.Now.AddDays(-1), Sender = "KH004", Receiver = "VP002", InvoiceNumber = "GD004", Amount = -15200000m, TransactionType = "Mua hàng", Category = "Ví tiêu dùng", WalletType = "Ví tiền mặt", Status = "Thành công", Note = "Thanh toán đơn hàng HD002" },
            new { Id = 5, Time = DateTime.Now.AddDays(-1).AddHours(-3), Sender = "SYSTEM", Receiver = "KH005", InvoiceNumber = "GD005", Amount = 2000000m, TransactionType = "Hoàn tiền", Category = "Ví tiền mặt", WalletType = "Ví tiền mặt", Status = "Thành công", Note = "Hoàn tiền đơn hủy" },
            new { Id = 6, Time = DateTime.Now.AddDays(-2), Sender = "KH006", Receiver = "KH007", InvoiceNumber = "GD006", Amount = -3000000m, TransactionType = "Chuyển tiền", Category = "Ví tiền mặt", WalletType = "Ví tiền mặt", Status = "Thành công", Note = "Chuyển tiền cho bạn bè" },
            new { Id = 7, Time = DateTime.Now.AddDays(-2).AddHours(-4), Sender = "KH008", Receiver = "KH008", InvoiceNumber = "GD007", Amount = 20000000m, TransactionType = "Nạp tiền", Category = "Ví tiền mặt", WalletType = "Ví tiền mặt", Status = "Thành công", Note = "Nạp tiền vào ví" },
            new { Id = 8, Time = DateTime.Now.AddDays(-3), Sender = "KH009", Receiver = "SYSTEM", InvoiceNumber = "GD008", Amount = -8000000m, TransactionType = "Rút tiền", Category = "Ví tiền mặt", WalletType = "Ví tiền mặt", Status = "Thất bại", Note = "Số dư không đủ" },
            new { Id = 9, Time = DateTime.Now.AddDays(-3).AddHours(-6), Sender = "KH010", Receiver = "VP003", InvoiceNumber = "GD009", Amount = -32000000m, TransactionType = "Mua hàng", Category = "Ví tiêu dùng", WalletType = "Ví tiền mặt", Status = "Thành công", Note = "Thanh toán đơn hàng HD003" },
            new { Id = 10, Time = DateTime.Now.AddDays(-4), Sender = "SYSTEM", Receiver = "KH011", InvoiceNumber = "GD010", Amount = 500000m, TransactionType = "Thưởng điểm", Category = "Ví điểm", WalletType = "Ví điểm", Status = "Thành công", Note = "Thưởng điểm giới thiệu" },
            new { Id = 11, Time = DateTime.Now.AddDays(-4).AddHours(-2), Sender = "KH012", Receiver = "KH012", InvoiceNumber = "GD011", Amount = 5000000m, TransactionType = "Nạp tiền", Category = "Ví tiền mặt", WalletType = "Ví tiền mặt", Status = "Thành công", Note = "Nạp tiền vào ví" },
            new { Id = 12, Time = DateTime.Now.AddDays(-5), Sender = "KH004", Receiver = "SYSTEM", InvoiceNumber = "GD012", Amount = -12000000m, TransactionType = "Rút tiền", Category = "Ví tiền mặt", WalletType = "Ví tiền mặt", Status = "Thành công", Note = "Rút tiền về ngân hàng" },
            new { Id = 13, Time = DateTime.Now.AddDays(-5).AddHours(-5), Sender = "KH006", Receiver = "VP004", InvoiceNumber = "GD013", Amount = -18500000m, TransactionType = "Mua hàng", Category = "Ví tiêu dùng", WalletType = "Ví tiền mặt", Status = "Thành công", Note = "Thanh toán đơn hàng HD005" },
            new { Id = 14, Time = DateTime.Now.AddDays(-6), Sender = "SYSTEM", Receiver = "KH001", InvoiceNumber = "GD014", Amount = 1500000m, TransactionType = "Hoàn tiền", Category = "Ví tiền mặt", WalletType = "Ví tiền mặt", Status = "Thành công", Note = "Hoàn tiền khuyến mãi" },
            new { Id = 15, Time = DateTime.Now.AddDays(-7), Sender = "KH013", Receiver = "KH013", InvoiceNumber = "GD015", Amount = 15000000m, TransactionType = "Nạp tiền", Category = "Ví tiền mặt", WalletType = "Ví tiền mặt", Status = "Thành công", Note = "Nạp tiền vào ví" }
        };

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
