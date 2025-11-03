using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Admin.Controllers
{
    public class TransactionsController : Controller
    {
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
                // TODO: Implement database query
                // For now, return sample data
                var transactions = new[]
                {
                    new {
                        id = 1,
                        time = "10-09-2025 16:32",
                        sender = "LEHUONGYP",
                        receiver = "LEHUONGYP",
                        invoiceNumber = "KH100925163268",
                        amount = -400000,
                        transactionType = "Mua sẩm hàng hóa",
                        category = "Ví tiêu dùng",
                        walletType = "Ví trước",
                        status = "Thành công",
                        note = ""
                    }
                };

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
