using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Admin.Controllers
{
    public class DepositsController : Controller
    {
        // GET: Deposits
        public ActionResult Index()
        {
            ViewBag.Title = "Quản lý nạp tiền";
            return View();
        }

        // POST: Deposits/GetDeposits
        [HttpPost]
        public JsonResult GetDeposits(string keyword, DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                // TODO: Implement database query
                // For now, return sample data
                var deposits = new[]
                {
                    new {
                        id = 1,
                        timeReceived = "06-08-2025 15:02",
                        memberUsername = "HUONGQUEEN",
                        invoiceNumber = "IV00080214",
                        amount = 11915392,
                        wallet = "Ví tiêu dùng",
                        status = "Thành công"
                    }
                };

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
