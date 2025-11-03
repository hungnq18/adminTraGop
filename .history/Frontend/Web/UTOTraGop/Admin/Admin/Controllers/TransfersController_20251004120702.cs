using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Admin.Controllers
{
    public class TransfersController : Controller
    {
        // GET: Transfers
        public ActionResult Index()
        {
            return View();
        }

        // AJAX: Get orders list (installment orders)
        [HttpGet]
        public JsonResult GetOrders(string keyword = "", string fromDate = "", string toDate = "", 
                                     string vp = "", string orderType = "", string delivery = "")
        {
            // TODO: Implement actual data retrieval from database
            var orders = new List<object>
            {
                new { 
                    OrderCode = "HD001",
                    OrderTime = "12/09/2025 14:55",
                    CustomerName = "Nguyễn Văn A",
                    OrderType = "Trả góp",
                    OrderValue = "25,500,000",
                    VP = "VP A",
                    PaymentStatus = "Trả góp",
                    DeliveryStatus = "Chờ xác nhận"
                },
                new { 
                    OrderCode = "HD002",
                    OrderTime = "12/09/2025 14:55",
                    CustomerName = "Nguyễn Văn A",
                    OrderType = "Đổi điểm",
                    OrderValue = "2,596,321",
                    VP = "",
                    PaymentStatus = "Đã thanh toán",
                    DeliveryStatus = "Chờ xác nhận"
                },
                new { 
                    OrderCode = "HD003",
                    OrderTime = "12/09/2025 14:55",
                    CustomerName = "Nguyễn Văn A",
                    OrderType = "Trả góp",
                    OrderValue = "23,000,000",
                    VP = "",
                    PaymentStatus = "Trả góp",
                    DeliveryStatus = "Chờ xác nhận"
                },
                new { 
                    OrderCode = "HD004",
                    OrderTime = "12/09/2025 14:55",
                    CustomerName = "Nguyễn Văn A",
                    OrderType = "Giá sỉ",
                    OrderValue = "3,000,000",
                    VP = "VP C",
                    PaymentStatus = "Đã thanh toán",
                    DeliveryStatus = "Đang giao hàng"
                },
                new { 
                    OrderCode = "HD005",
                    OrderTime = "12/09/2025 14:55",
                    CustomerName = "Nguyễn Văn A",
                    OrderType = "Đổi điểm",
                    OrderValue = "26,000,000",
                    VP = "VP A",
                    PaymentStatus = "Đã thanh toán",
                    DeliveryStatus = "Đang giao hàng"
                },
                new { 
                    OrderCode = "HD006",
                    OrderTime = "12/09/2025 14:55",
                    CustomerName = "Nguyễn Văn A",
                    OrderType = "Trả góp",
                    OrderValue = "30,000,000",
                    VP = "VP B",
                    PaymentStatus = "Trả góp",
                    DeliveryStatus = "Đã giao hàng"
                },
                new { 
                    OrderCode = "HD007",
                    OrderTime = "12/09/2025 14:55",
                    CustomerName = "Nguyễn Văn A",
                    OrderType = "Đổi điểm",
                    OrderValue = "300,000",
                    VP = "VP D",
                    PaymentStatus = "Đã thanh toán",
                    DeliveryStatus = "Đã giao hàng"
                },
                new { 
                    OrderCode = "HD008",
                    OrderTime = "12/09/2025 14:55",
                    CustomerName = "Nguyễn Văn A",
                    OrderType = "Giá sỉ",
                    OrderValue = "250,000",
                    VP = "VP D",
                    PaymentStatus = "Đã thanh toán",
                    DeliveryStatus = "Đã giao hàng"
                },
                new { 
                    OrderCode = "HD009",
                    OrderTime = "12/09/2025 14:55",
                    CustomerName = "Nguyễn Văn A",
                    OrderType = "Trả góp",
                    OrderValue = "12,000,000",
                    VP = "VP A",
                    PaymentStatus = "Trả góp",
                    DeliveryStatus = "Đã giao hàng"
                }
            };

            return Json(new { success = true, data = orders }, JsonRequestBehavior.AllowGet);
        }

        // AJAX: Clear filters
        [HttpPost]
        public JsonResult ClearFilter()
        {
            return Json(new { success = true }, JsonRequestBehavior.AllowGet);
        }

        // View order details
        public ActionResult Details(string id)
        {
            // TODO: Implement order details view
            return View();
        }
    }
}
