using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Admin.Controllers
{
    public class WithdrawalsController : Controller
    {
        // Sample withdrawals data
        private static List<dynamic> _sampleWithdrawals = new List<dynamic>
        {
            new { Id = 1, Time = DateTime.Now.AddHours(-2), Member = "KH001", MemberName = "Nguyễn Văn An", TransactionCode = "RUT001", Amount = 5000000m, Wallet = "Ví tiền mặt", Status = "Đang chờ", BankName = "Vietcombank", BankAccount = "1234567890", AccountHolder = "NGUYEN VAN AN" },
            new { Id = 2, Time = DateTime.Now.AddHours(-4), Member = "KH002", MemberName = "Trần Thị Bình", TransactionCode = "RUT002", Amount = 3000000m, Wallet = "Ví tiền mặt", Status = "Đang chờ", BankName = "Techcombank", BankAccount = "9876543210", AccountHolder = "TRAN THI BINH" },
            new { Id = 3, Time = DateTime.Now.AddDays(-1), Member = "KH004", MemberName = "Phạm Thu Dung", TransactionCode = "RUT003", Amount = 10000000m, Wallet = "Ví tiền mặt", Status = "Thành công", BankName = "BIDV", BankAccount = "1122334455", AccountHolder = "PHAM THU DUNG" },
            new { Id = 4, Time = DateTime.Now.AddDays(-1).AddHours(-3), Member = "KH006", MemberName = "Vũ Thị Phương", TransactionCode = "RUT004", Amount = 7500000m, Wallet = "Ví tiền mặt", Status = "Thành công", BankName = "VPBank", BankAccount = "5566778899", AccountHolder = "VU THI PHUONG" },
            new { Id = 5, Time = DateTime.Now.AddDays(-2), Member = "KH008", MemberName = "Ngô Văn Ích", TransactionCode = "RUT005", Amount = 2000000m, Wallet = "Ví thưởng", Status = "Từ chối", BankName = "ACB", BankAccount = "2233445566", AccountHolder = "NGO VAN ICH" },
            new { Id = 6, Time = DateTime.Now.AddDays(-2).AddHours(-5), Member = "KH010", MemberName = "Đinh Thị Kim", TransactionCode = "RUT006", Amount = 15000000m, Wallet = "Ví tiền mặt", Status = "Đang chờ", BankName = "MBBank", BankAccount = "6677889900", AccountHolder = "DINH THI KIM" },
            new { Id = 7, Time = DateTime.Now.AddDays(-3), Member = "KH007", MemberName = "Đặng Quốc Giang", TransactionCode = "RUT007", Amount = 8000000m, Wallet = "Ví tiền mặt", Status = "Thành công", BankName = "Vietcombank", BankAccount = "3344556677", AccountHolder = "DANG QUOC GIANG" },
            new { Id = 8, Time = DateTime.Now.AddDays(-3).AddHours(-6), Member = "KH012", MemberName = "Phan Thị Mai", TransactionCode = "RUT008", Amount = 4500000m, Wallet = "Ví thưởng", Status = "Thành công", BankName = "Techcombank", BankAccount = "7788990011", AccountHolder = "PHAN THI MAI" },
            new { Id = 9, Time = DateTime.Now.AddDays(-4), Member = "KH009", MemberName = "Lý Văn Nam", TransactionCode = "RUT009", Amount = 12000000m, Wallet = "Ví tiền mặt", Status = "Đang chờ", BankName = "BIDV", BankAccount = "4455667788", AccountHolder = "LY VAN NAM" },
            new { Id = 10, Time = DateTime.Now.AddDays(-4).AddHours(-7), Member = "KH011", MemberName = "Dương Thị Oanh", TransactionCode = "RUT010", Amount = 6000000m, Wallet = "Ví tiền mặt", Status = "Thành công", BankName = "VPBank", BankAccount = "8899001122", AccountHolder = "DUONG THI OANH" }
        };

        // GET: Withdrawals
        public ActionResult Index()
        {
            return View();
        }

        // AJAX: Get withdrawals list
        public JsonResult GetWithdrawals(string keyword = "", string fromDate = "", string toDate = "", string status = "")
        {
            // TODO: Implement actual data retrieval from database
            var withdrawals = new List<object>
            {
                new { 
                    Id = 1,
                    Option = "Chi tiết",
                    Time = "09-09-2025 14:14",
                    Member = "NGUYENHOAT80",
                    TransactionCode = "W89523557",
                    Amount = "2,645,000",
                    Wallet = "Ví thưởng",
                    Status = "Đang chờ",
                    Decision = new[] { "Duyệt", "Hủy" }
                },
                new { 
                    Id = 2,
                    Option = "Chi tiết",
                    Time = "30-08-2025 06:24",
                    Member = "NGUYENHOAT80",
                    TransactionCode = "W73510480",
                    Amount = "2,664,000",
                    Wallet = "Ví thưởng",
                    Status = "Đang chờ",
                    Decision = new[] { "Duyệt", "Hủy" }
                },
                new { 
                    Id = 3,
                    Option = "Chi tiết",
                    Time = "31-07-2025 13:51",
                    Member = "LUONGCAN",
                    TransactionCode = "W04963967",
                    Amount = "600,000",
                    Wallet = "Ví thưởng",
                    Status = "Thành công",
                    Decision = new string[] { }
                }
            };

            return Json(new { success = true, data = withdrawals, total = 3 }, JsonRequestBehavior.AllowGet);
        }

        // AJAX: Clear filters
        public JsonResult ClearFilter()
        {
            return Json(new { success = true }, JsonRequestBehavior.AllowGet);
        }

        // AJAX: Export to Excel
        public JsonResult ExportToExcel()
        {
            // TODO: Implement Excel export logic
            return Json(new { success = true, message = "Xuất file Excel thành công" }, JsonRequestBehavior.AllowGet);
        }

        // AJAX: Approve withdrawal
        public JsonResult Approve(int id)
        {
            // TODO: Implement actual approval logic
            return Json(new { success = true, message = "Duyệt yêu cầu rút tiền thành công" }, JsonRequestBehavior.AllowGet);
        }

        // AJAX: Cancel withdrawal
        public JsonResult Cancel(int id)
        {
            // TODO: Implement actual cancellation logic
            return Json(new { success = true, message = "Hủy yêu cầu rút tiền thành công" }, JsonRequestBehavior.AllowGet);
        }

        // View withdrawal details
        public ActionResult Details(int id)
        {
            // TODO: Implement withdrawal details view
            return View();
        }
    }
}
