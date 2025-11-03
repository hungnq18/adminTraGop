using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Admin.Controllers
{
    public class WithdrawalsController : Controller
    {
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
