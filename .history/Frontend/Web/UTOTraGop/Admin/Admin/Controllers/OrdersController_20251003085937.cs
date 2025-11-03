using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Admin.Controllers
{
    public class OrdersController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Title = \"Quản lý đơn hàng\";
            return View();
        }

        public JsonResult GetOrders()
        {
            var orders = new List<object>
            {
                new { OrderId = \"1\", OrderCode = \"HD001\", CustomerName = \"Nguyễn Văn A\", OrderType = \"Trả góp\", PaymentAmount = \"25.500.000đ\", PaymentStatus = \"<span class='status-installment'>Trả góp (50%)</span>\", DeliveryStatus = \"<span class='status-pending'>Chờ xác nhận</span>\", OrderDate = \"12/09/2025 14:55\", VP = \"\" }
            };
            return Json(new { success = true, data = orders }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetOrderDetail(string orderId)
        {
            var orderDetail = new
            {
                OrderCode = orderId,
                CustomerName = \"Nguyễn Văn A\",
                Phone = \"0123 456 789\",
                OrderDate = \"12/09/2025 14:55\",
                VP = \"VIP A\",
                OrderType = \"Trả góp\",
                PaymentStatusHtml = \"<span class='status-installment'>Trả góp (50%)</span>\",
                DeliveryStatusHtml = \"<span class='status-pending'>Chờ xác nhận</span>\",
                Products = new[] { new { ImageUrl = \"/Content/images/product-placeholder.jpg\", Name = \"Máy công nghệ UNIONTEK X1 Pro\", Quantity = 1, Price = \"25.500.000đ\" } },
                TotalAmount = \"25.500.000đ\",
                PaymentMethod = \"Ví tiền mặt\",
                WalletAmount = \"6.700.000đ\",
                PaidAmount = \"6.700.000đ\",
                RemainingAmount = \"18.800.000đ\"
            };
            return Json(new { success = true, data = orderDetail }, JsonRequestBehavior.AllowGet);
        }
    }
}
