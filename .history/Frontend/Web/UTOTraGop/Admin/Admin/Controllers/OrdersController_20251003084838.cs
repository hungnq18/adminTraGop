using System;using System;

using System.Collections.Generic;using System.Collections.Generic;

using System.Linq;using System.Linq;

using System.Web;using System.Web;

using System.Web.Mvc;using System.Web.Mvc;



namespace Admin.Controllersnamespace Admin.Controllers

{{

    public class OrdersController : Controller    public class OrdersController : Controller

    {    {

        // GET: Orders        // GET: Orders

        public ActionResult Index()        public ActionResult Index()

        {        {

            ViewBag.Title = "Quản lý đơn hàng";            ViewBag.Title = "Quản lý đơn hàng";

            return View();            return View();

        }        }



        // AJAX: Get Orders List        // AJAX: Get Orders List

        public JsonResult GetOrders(string keyword = "", string fromDate = "", string toDate = "",         public JsonResult GetOrders(string keyword = "", string fromDate = "", string toDate = "", 

            string paymentMethod = "", string orderType = "", string deliveryMethod = "")            string paymentMethod = "", string orderType = "", string deliveryMethod = "")

        {        {

            // TODO: Implement actual data retrieval from database            // TODO: Implement actual data retrieval from database

            var orders = new List<object>            var orders = new List<object>

            {            {

                new {                 new { 

                    OrderCode = "HD001",                    OrderCode = "HD001",

                    OrderTime = "12/09/2025 14:55",                    OrderTime = "12/09/2025 14:55",

                    CustomerName = "Nguyễn Văn A",                    CustomerName = "NguyềE Văn A",

                    OrderType = "Trả góp",                    OrderType = "Trả góp",

                    PaymentAmount = "25,500,000",                    PaymentAmount = "25,500,000",

                    PaymentMethod = "",                    PaymentMethod = "",

                    PaymentStatus = "Trả góp",                    PaymentStatus = "Trả góp",

                    DeliveryMethod = "Chờ xác nhận",                    DeliveryMethod = "ChềExác nhận",

                    DeliveryStatus = "Hành động"                    DeliveryStatus = "Hành động"

                },                },

                new {                 new { 

                    OrderCode = "HD002",                    OrderCode = "HD002",

                    OrderTime = "12/09/2025 14:55",                    OrderTime = "12/09/2025 14:55",

                    CustomerName = "Nguyễn Văn A",                    CustomerName = "NguyềE Văn A",

                    OrderType = "Đổi điểm",                    OrderType = "Đổi điểm",

                    PaymentAmount = "2,596,321",                    PaymentAmount = "2,596,321",

                    PaymentMethod = "",                    PaymentMethod = "",

                    PaymentStatus = "Đã thanh toán",                    PaymentStatus = "Đã thanh toán",

                    DeliveryMethod = "Chờ xác nhận",                    DeliveryMethod = "ChềExác nhận",

                    DeliveryStatus = "Hành động"                    DeliveryStatus = "Hành động"

                },                },

                new {                 new { 

                    OrderCode = "HD003",                    OrderCode = "HD003",

                    OrderTime = "12/09/2025 14:55",                    OrderTime = "12/09/2025 14:55",

                    CustomerName = "Nguyễn Văn A",                    CustomerName = "NguyềE Văn A",

                    OrderType = "Trả góp",                    OrderType = "Trả góp",

                    PaymentAmount = "23,000,000",                    PaymentAmount = "23,000,000",

                    PaymentMethod = "",                    PaymentMethod = "",

                    PaymentStatus = "Trả góp",                    PaymentStatus = "Trả góp",

                    DeliveryMethod = "Chờ xác nhận",                    DeliveryMethod = "ChềExác nhận",

                    DeliveryStatus = "Hành động"                    DeliveryStatus = "Hành động"

                },                },

                new {                 new { 

                    OrderCode = "HD004",                    OrderCode = "HD004",

                    OrderTime = "12/09/2025 14:55",                    OrderTime = "12/09/2025 14:55",

                    CustomerName = "Nguyễn Văn A",                    CustomerName = "NguyềE Văn A",

                    OrderType = "Giá sỉ",                    OrderType = "Giá sềE,

                    PaymentAmount = "3,000,000",                    PaymentAmount = "3,000,000",

                    PaymentMethod = "VIP C",                    PaymentMethod = "VIP C",

                    PaymentStatus = "Đã thanh toán",                    PaymentStatus = "Đã thanh toán",

                    DeliveryMethod = "Đang giao hàng",                    DeliveryMethod = "Đang giao hàng",

                    DeliveryStatus = "Hành động"                    DeliveryStatus = "Hành động"

                },                },

                new {                 new { 

                    OrderCode = "HD005",                    OrderCode = "HD005",

                    OrderTime = "12/09/2025 14:55",                    OrderTime = "12/09/2025 14:55",

                    CustomerName = "Nguyễn Văn A",                    CustomerName = "NguyềE Văn A",

                    OrderType = "Đổi điểm",                    OrderType = "Đổi điểm",

                    PaymentAmount = "26,000,000",                    PaymentAmount = "26,000,000",

                    PaymentMethod = "VIP A",                    PaymentMethod = "VIP A",

                    PaymentStatus = "Đã thanh toán",                    PaymentStatus = "Đã thanh toán",

                    DeliveryMethod = "Đang giao hàng",                    DeliveryMethod = "Đang giao hàng",

                    DeliveryStatus = "Hành động"                    DeliveryStatus = "Hành động"

                },                },

                new {                 new { 

                    OrderCode = "HD006",                    OrderCode = "HD006",

                    OrderTime = "12/09/2025 14:55",                    OrderTime = "12/09/2025 14:55",

                    CustomerName = "Nguyễn Văn A",                    CustomerName = "NguyềE Văn A",

                    OrderType = "Trả góp",                    OrderType = "Trả góp",

                    PaymentAmount = "30,000,000",                    PaymentAmount = "30,000,000",

                    PaymentMethod = "VIP B",                    PaymentMethod = "VIP B",

                    PaymentStatus = "Trả góp",                    PaymentStatus = "Trả góp",

                    DeliveryMethod = "Đã giao hàng",                    DeliveryMethod = "Đã giao hàng",

                    DeliveryStatus = "Hành động"                    DeliveryStatus = "Hành động"

                },                },

                new {                 new { 

                    OrderCode = "HD007",                    OrderCode = "HD007",

                    OrderTime = "12/09/2025 14:55",                    OrderTime = "12/09/2025 14:55",

                    CustomerName = "Nguyễn Văn A",                    CustomerName = "NguyềE Văn A",

                    OrderType = "Đổi điểm",                    OrderType = "Đổi điểm",

                    PaymentAmount = "300,000",                    PaymentAmount = "300,000",

                    PaymentMethod = "VIP D",                    PaymentMethod = "VIP D",

                    PaymentStatus = "Đã thanh toán",                    PaymentStatus = "Đã thanh toán",

                    DeliveryMethod = "Đã giao hàng",                    DeliveryMethod = "Đã giao hàng",

                    DeliveryStatus = "Hành động"                    DeliveryStatus = "Hành động"

                },                },

                new {                 new { 

                    OrderCode = "HD008",                    OrderCode = "HD008",

                    OrderTime = "12/09/2025 14:55",                    OrderTime = "12/09/2025 14:55",

                    CustomerName = "Nguyễn Văn A",                    CustomerName = "NguyềE Văn A",

                    OrderType = "Giá sỉ",                    OrderType = "Giá sềE,

                    PaymentAmount = "250,000",                    PaymentAmount = "250,000",

                    PaymentMethod = "VIP D",                    PaymentMethod = "VIP D",

                    PaymentStatus = "Đã thanh toán",                    PaymentStatus = "Đã thanh toán",

                    DeliveryMethod = "Đã giao hàng",                    DeliveryMethod = "Đã giao hàng",

                    DeliveryStatus = "Hành động"                    DeliveryStatus = "Hành động"

                },                },

                new {                 new { 

                    OrderCode = "HD009",                    OrderCode = "HD009",

                    OrderTime = "12/09/2025 14:55",                    OrderTime = "12/09/2025 14:55",

                    CustomerName = "Nguyễn Văn A",                    CustomerName = "NguyềE Văn A",

                    OrderType = "Trả góp",                    OrderType = "Trả góp",

                    PaymentAmount = "12,000,000",                    PaymentAmount = "12,000,000",

                    PaymentMethod = "VIP A",                    PaymentMethod = "VIP A",

                    PaymentStatus = "Trả góp",                    PaymentStatus = "Trả góp",

                    DeliveryMethod = "Đã giao hàng",                    DeliveryMethod = "Đã giao hàng",

                    DeliveryStatus = "Hành động"                    DeliveryStatus = "Hành động"

                }                }

            };            };



            return Json(new { success = true, data = orders }, JsonRequestBehavior.AllowGet);            return Json(new { success = true, data = orders }, JsonRequestBehavior.AllowGet);

        }        }



        // AJAX: Clear Filter        // AJAX: Clear Filter

        public JsonResult ClearFilter()        public JsonResult ClearFilter()

        {        {

            return Json(new { success = true }, JsonRequestBehavior.AllowGet);            return Json(new { success = true }, JsonRequestBehavior.AllowGet);

        }        }



        // AJAX: Export Excel        // AJAX: Export Excel

        public JsonResult ExportExcel()        public JsonResult ExportExcel()

        {        {

            // TODO: Implement Excel export logic            // TODO: Implement Excel export logic

            return Json(new { success = true, message = "Xuất file Excel thành công" }, JsonRequestBehavior.AllowGet);            return Json(new { success = true, message = "Xuất file Excel thành công" }, JsonRequestBehavior.AllowGet);

        }        }



        // AJAX: Print Selected Orders        // AJAX: Print Selected Orders

        public JsonResult PrintSelected(List<string> orderIds)        public JsonResult PrintSelected(List<string> orderIds)

        {        {

            // TODO: Implement print logic            // TODO: Implement print logic

            return Json(new { success = true, message = "In đơn đã chọn thành công" }, JsonRequestBehavior.AllowGet);            return Json(new { success = true, message = "In đơn đã chọn thành công" }, JsonRequestBehavior.AllowGet);

        }        }



        // AJAX: Print Current Page        // AJAX: Print Current Page

        public JsonResult PrintCurrentPage()        public JsonResult PrintCurrentPage()

        {        {

            // TODO: Implement print current page logic            // TODO: Implement print current page logic

            return Json(new { success = true, message = "In trang hiện tại thành công" }, JsonRequestBehavior.AllowGet);            return Json(new { success = true, message = "In trang hiện tại thành công" }, JsonRequestBehavior.AllowGet);

        }        }



        // AJAX: Get VP List        // AJAX: Get VP List

        public JsonResult GetVPList()        public JsonResult GetVPList()

        {        {

            // TODO: Get actual VP list from database            // TODO: Get actual VP list from database

            var vpList = new List<object>            var vpList = new List<object>

            {            {

                new { Id = "vp-a", Name = "VIP A - Nguyễn Văn A" },                new { Id = "vp-a", Name = "VIP A - NguyềE Văn A" },

                new { Id = "vp-b", Name = "VIP B - Trần Thị B" },                new { Id = "vp-b", Name = "VIP B - Trần ThềEB" },

                new { Id = "vp-c", Name = "VIP C - Lê Văn C" },                new { Id = "vp-c", Name = "VIP C - Lê Văn C" },

                new { Id = "vp-d", Name = "VIP D - Phạm Thị D" }                new { Id = "vp-d", Name = "VIP D - Phạm ThềED" }

            };            };

            return Json(new { success = true, data = vpList }, JsonRequestBehavior.AllowGet);            return Json(new { success = true, data = vpList }, JsonRequestBehavior.AllowGet);

        }        }



        // AJAX: Assign VP to Order        // AJAX: Assign VP to Order

        [HttpPost]        [HttpPost]

        public JsonResult AssignVP(string orderId, string vpId, string note = "")        public JsonResult AssignVP(string orderId, string vpId, string note = "")

        {        {

            try            try

            {            {

                // TODO: Implement actual VP assignment logic                // TODO: Implement actual VP assignment logic

                // 1. Validate order exists                // 1. Validate order exists

                // 2. Validate VP exists                // 2. Validate VP exists

                // 3. Update order with assigned VP                // 3. Update order with assigned VP

                // 4. Log the assignment                // 4. Log the assignment

                // 5. Send notification to VP                // 5. Send notification to VP

                                

                return Json(new {                 return Json(new { 

                    success = true,                     success = true, 

                    message = "Phân bổ VP cho đơn hàng " + orderId + " thành công"                     message = "Phân bềEVP cho đơn hàng " + orderId + " thành công" 

                });                });

            }            }

            catch (Exception ex)            catch (Exception ex)

            {            {

                return Json(new {                 return Json(new { 

                    success = false,                     success = false, 

                    message = "Có lỗi xảy ra khi phân bổ VP: " + ex.Message                     message = "Có lỗi xảy ra khi phân bềEVP: " + ex.Message 

                });                });

            }            }

        }        }



        // GET: Orders/GetOrderDetail        // GET: Orders/TraGop

        public JsonResult GetOrderDetail(string orderId)        public ActionResult TraGop()

        {        {

            try            ViewBag.Title = "Quản lý đơn hàng trả góp";

            {            return View();

                // TODO: Implement actual data retrieval from database        }

                // This is sample data matching the screenshot

                var orderDetail = new        // GET: Orders/GiaSi

                {        public ActionResult GiaSi()

                    OrderCode = orderId,        {

                    CustomerName = "Nguyễn Văn A",            ViewBag.Title = "Quản lý đơn hàng sềE;

                    Phone = "0123 456 789",            return View();

                    OrderDate = "12/09/2025 14:55",        }

                    VP = orderId == "HD001" || orderId == "HD002" || orderId == "HD003" ? "" : "VIP A",

                    OrderType = orderId == "HD001" || orderId == "HD003" || orderId == "HD006" ? "Trả góp" : (orderId == "HD004" ? "Giá sỉ" : "Đổi điểm"),        // GET: Orders/DoiDiem

                    PaymentStatusHtml = orderId == "HD001" || orderId == "HD003" || orderId == "HD006"         public ActionResult DoiDiem()

                        ? "<span class='status-installment'>Trả góp (50%)</span>"         {

                        : "<span class='status-paid'>Đã thanh toán</span>",            ViewBag.Title = "Quản lý đơn hàng đổi điểm";

                    DeliveryStatusHtml = orderId == "HD001" || orderId == "HD002" || orderId == "HD003"            return View();

                        ? "<span class='status-pending'>Chờ xác nhận</span>"        }

                        : (orderId == "HD004" || orderId == "HD005" 

                            ? "<span class='status-delivering'>Đang giao hàng</span>"        // GET: Orders/KhuVuc

                            : "<span class='status-delivered'>Đã giao hàng</span>"),        public ActionResult KhuVuc()

                    Products = new[]        {

                    {            ViewBag.Title = "Quản lý đơn hàng khu vực";

                        new            return View();

                        {        }

                            ImageUrl = "/Content/images/product-placeholder.jpg",

                            Name = "Máy công nghệ vật lý trị liệu lượng tử xung điện toàn thân",        // GET: Orders/Details/5

                            Quantity = 1,        public ActionResult Details(string id)

                            Price = "25.500.000đ"        {

                        }            ViewBag.OrderId = id;

                    },            return View();

                    TotalAmount = "25.500.000đ",        }

                    PaymentMethod = "Ví tiền mặt",

                    WalletAmount = "6.700.000đ",        // POST: Orders/UpdateStatus

                    PaidAmount = "6.700.000đ",        [HttpPost]

                    RemainingAmount = "18.800.000đ"        public JsonResult UpdateStatus(string orderId, string status)

                };        {

            try

                return Json(new { success = true, data = orderDetail }, JsonRequestBehavior.AllowGet);            {

            }                // TODO: Implement status update logic

            catch (Exception ex)                return Json(new { success = true, message = "Cập nhật trạng thái thành công" });

            {            }

                return Json(new {             catch (Exception ex)

                    success = false,             {

                    message = "Có lỗi xảy ra khi tải chi tiết đơn hàng: " + ex.Message                 return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });

                }, JsonRequestBehavior.AllowGet);            }

            }        }

        }

        // POST: Orders/ApprovePointExchange

        // GET: Orders/TraGop        [HttpPost]

        public ActionResult TraGop()        public JsonResult ApprovePointExchange(string orderId)

        {        {

            ViewBag.Title = "Quản lý đơn hàng trả góp";            try

            return View();            {

        }                // TODO: Implement point exchange approval logic here

                // This would typically involve:

        // GET: Orders/GiaSi                // 1. Validate point exchange request

        public ActionResult GiaSi()                // 2. Deduct points from customer account

        {                // 3. Update order status to confirmed

            ViewBag.Title = "Quản lý đơn hàng giá sỉ";                // 4. Log the transaction

            return View();                

        }                return Json(new { 

                    success = true, 

        // GET: Orders/DoiDiem                    message = "Duyệt đổi điểm thành công" 

        public ActionResult DoiDiem()                });

        {            }

            ViewBag.Title = "Quản lý đơn hàng đổi điểm";            catch (Exception ex)

            return View();            {

        }                return Json(new { 

                    success = false, 

        // GET: Orders/KhuVuc                    message = "Có lỗi xảy ra khi duyệt đổi điểm: " + ex.Message 

        public ActionResult KhuVuc()                });

        {            }

            ViewBag.Title = "Quản lý đơn hàng khu vực";        }

            return View();

        }        // GET: Orders/PrintInvoice/5

        public ActionResult PrintInvoice(string id)

        // GET: Orders/Details/5        {

        public ActionResult Details(string id)            // TODO: Implement invoice printing functionality

        {            // This would generate and return a printable invoice

            ViewBag.OrderId = id;            ViewBag.OrderId = id;

            return View();            return View();

        }        }

    }

        // POST: Orders/UpdateStatus}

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

        // POST: Orders/ApprovePointExchange
        [HttpPost]
        public JsonResult ApprovePointExchange(string orderId)
        {
            try
            {
                // TODO: Implement point exchange approval logic here
                // This would typically involve:
                // 1. Validate point exchange request
                // 2. Deduct points from customer account
                // 3. Update order status to confirmed
                // 4. Log the transaction
                
                return Json(new { 
                    success = true, 
                    message = "Duyệt đổi điểm thành công" 
                });
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = "Có lỗi xảy ra khi duyệt đổi điểm: " + ex.Message 
                });
            }
        }

        // GET: Orders/PrintInvoice/5
        public ActionResult PrintInvoice(string id)
        {
            // TODO: Implement invoice printing functionality
            // This would generate and return a printable invoice
            ViewBag.OrderId = id;
            return View();
        }

        // GET: Orders/ViewInstallmentInvoice
        public ActionResult ViewInstallmentInvoice(string orderId)
        {
            // TODO: Implement installment invoice view
            ViewBag.OrderId = orderId;
            return View();
        }
    }
}
