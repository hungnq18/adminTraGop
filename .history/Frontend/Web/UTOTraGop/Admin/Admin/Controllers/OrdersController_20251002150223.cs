using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Admin.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        // GET: Orders
        public ActionResult Index()
        {
            return RedirectToAction("TraGop");
        }

        // GET: Orders/TraGop
        public ActionResult TraGop()
        {
            ViewBag.Title = "Quản lý đơn hàng trả góp";
            return View();
        }

        // GET: Orders/GiaSi
        public ActionResult GiaSi()
        {
            ViewBag.Title = "Quản lý đơn hàng sỉ";
            return View();
        }

        // GET: Orders/DoiDiem
        public ActionResult DoiDiem()
        {
            ViewBag.Title = "Quản lý đơn hàng đổi điểm";
            return View();
        }

        // GET: Orders/KhuVuc
        public ActionResult KhuVuc()
        {
            ViewBag.Title = "Quản lý đơn hàng khu vực";
            return View();
        }

        // GET: Orders/Details/5
        public ActionResult Details(string id)
        {
            ViewBag.OrderId = id;
            return View();
        }

        // POST: Orders/UpdateStatus
        [HttpPost]
        public JsonResult UpdateStatus(string orderId, string status)
        {
            try
            {
                // TODO: Implement status update logic
                return Json(new { success = true, message = "Cập nhật trạng thái thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }
    }
}