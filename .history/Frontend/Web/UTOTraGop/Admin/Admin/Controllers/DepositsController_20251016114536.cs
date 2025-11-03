using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Admin.Controllers
{
    public class DepositsController : Controller
    {
        // Sample deposits data
        private static List<dynamic> _sampleDeposits = new List<dynamic>
        {
            new { Id = 1, TimeReceived = DateTime.Now.AddHours(-1), MemberUsername = "KH001", MemberName = "Nguyễn Văn An", InvoiceNumber = "NAP001", Amount = 10000000m, Wallet = "Ví tiền mặt", Status = "Đang chờ", BankName = "Vietcombank", TransactionCode = "FT25100112345" },
            new { Id = 2, TimeReceived = DateTime.Now.AddHours(-3), MemberUsername = "KH002", MemberName = "Trần Thị Bình", InvoiceNumber = "NAP002", Amount = 5000000m, Wallet = "Ví tiền mặt", Status = "Thành công", BankName = "Techcombank", TransactionCode = "FT25100112346" },
            new { Id = 3, TimeReceived = DateTime.Now.AddHours(-5), MemberUsername = "KH004", MemberName = "Phạm Thu Dung", InvoiceNumber = "NAP003", Amount = 20000000m, Wallet = "Ví tiền mặt", Status = "Thành công", BankName = "BIDV", TransactionCode = "FT25100112347" },
            new { Id = 4, TimeReceived = DateTime.Now.AddDays(-1), MemberUsername = "KH006", MemberName = "Vũ Thị Phương", InvoiceNumber = "NAP004", Amount = 15000000m, Wallet = "Ví tiền mặt", Status = "Đang chờ", BankName = "VPBank", TransactionCode = "FT25100012348" },
            new { Id = 5, TimeReceived = DateTime.Now.AddDays(-1).AddHours(-2), MemberUsername = "KH008", MemberName = "Ngô Văn Ích", InvoiceNumber = "NAP005", Amount = 8000000m, Wallet = "Ví tiền mặt", Status = "Thành công", BankName = "ACB", TransactionCode = "FT25100012349" },
            new { Id = 6, TimeReceived = DateTime.Now.AddDays(-2), MemberUsername = "KH010", MemberName = "Đinh Thị Kim", InvoiceNumber = "NAP006", Amount = 12000000m, Wallet = "Ví tiền mặt", Status = "Từ chối", BankName = "MBBank", TransactionCode = "FT25099912350" },
            new { Id = 7, TimeReceived = DateTime.Now.AddDays(-2).AddHours(-4), MemberUsername = "KH007", MemberName = "Đặng Quốc Giang", InvoiceNumber = "NAP007", Amount = 25000000m, Wallet = "Ví tiền mặt", Status = "Thành công", BankName = "Vietcombank", TransactionCode = "FT25099912351" },
            new { Id = 8, TimeReceived = DateTime.Now.AddDays(-3), MemberUsername = "KH012", MemberName = "Phan Thị Mai", InvoiceNumber = "NAP008", Amount = 3000000m, Wallet = "Ví tiền mặt", Status = "Đang chờ", BankName = "Techcombank", TransactionCode = "FT25099812352" },
            new { Id = 9, TimeReceived = DateTime.Now.AddDays(-3).AddHours(-6), MemberUsername = "KH009", MemberName = "Lý Văn Nam", InvoiceNumber = "NAP009", Amount = 50000000m, Wallet = "Ví tiền mặt", Status = "Thành công", BankName = "BIDV", TransactionCode = "FT25099812353" },
            new { Id = 10, TimeReceived = DateTime.Now.AddDays(-4), MemberUsername = "KH011", MemberName = "Dương Thị Oanh", InvoiceNumber = "NAP010", Amount = 7500000m, Wallet = "Ví tiền mặt", Status = "Thành công", BankName = "VPBank", TransactionCode = "FT25099712354" }
        };

        // GET: Deposits
        public ActionResult Index()
        {
            ViewBag.Title = "Quản lý nạp tiền";
            return View();
        }

        // POST: Deposits/GetDeposits
        [HttpPost]
        public JsonResult GetDeposits(string keyword, DateTime? fromDate, DateTime? toDate, string status = null)
        {
            try
            {
                var filteredDeposits = _sampleDeposits.AsEnumerable();
                
                // Filter by keyword
                if (!string.IsNullOrEmpty(keyword))
                {
                    filteredDeposits = filteredDeposits.Where(d =>
                        d.MemberUsername.ToLower().Contains(keyword.ToLower()) ||
                        d.MemberName.ToLower().Contains(keyword.ToLower()) ||
                        d.InvoiceNumber.ToLower().Contains(keyword.ToLower()) ||
                        d.TransactionCode.ToLower().Contains(keyword.ToLower())
                    );
                }
                
                // Filter by date range
                if (fromDate.HasValue)
                {
                    filteredDeposits = filteredDeposits.Where(d => d.TimeReceived >= fromDate.Value);
                }
                
                if (toDate.HasValue)
                {
                    filteredDeposits = filteredDeposits.Where(d => d.TimeReceived <= toDate.Value);
                }
                
                // Filter by status
                if (!string.IsNullOrEmpty(status))
                {
                    filteredDeposits = filteredDeposits.Where(d => d.Status == status);
                }
                
                var deposits = filteredDeposits.Select(d => new
                {
                    id = d.Id,
                    timeReceived = d.TimeReceived.ToString("dd-MM-yyyy HH:mm"),
                    memberUsername = d.MemberUsername,
                    memberName = d.MemberName,
                    invoiceNumber = d.InvoiceNumber,
                    amount = d.Amount,
                    wallet = d.Wallet,
                    status = d.Status,
                    bankName = d.BankName,
                    transactionCode = d.TransactionCode
                }).ToList();

                return Json(new { success = true, data = deposits });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: Deposits/ClearFilter
        [HttpPost]
        public JsonResult ClearFilter()
        {
            try
            {
                return Json(new { success = true, message = "Đã xóa bộ lọc" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: Deposits/Approve
        [HttpPost]
        public JsonResult Approve(int id)
        {
            try
            {
                // TODO: Implement approval logic
                return Json(new { success = true, message = "Đã duyệt nạp tiền thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: Deposits/Reject
        [HttpPost]
        public JsonResult Reject(int id)
        {
            try
            {
                // TODO: Implement rejection logic
                return Json(new { success = true, message = "Đã từ chối nạp tiền" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: Deposits/Details/5
        public ActionResult Details(int id)
        {
            ViewBag.Title = "Chi tiết nạp tiền";
            return View();
        }
    }
}
