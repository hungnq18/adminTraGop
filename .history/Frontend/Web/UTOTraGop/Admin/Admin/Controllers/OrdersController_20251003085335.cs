using System;using System;using System;

using System.Collections.Generic;

using System.Linq;using System.Collections.Generic;using System.Collections.Generic;

using System.Web;using System.Linq;using System.Linq;

using System.Web.Mvc;using System.Web;using System.Web;

using System.Web.Mvc;using System.Web.Mvc;

namespace Admin.Controllersnamespace Admin.Controllersnamespace Admin.Controllers

{{{

    public class OrdersController : Controller    public class OrdersController : Controller    public class OrdersController : Controller

    {    {    {

        // GET: Orders        // GET: Orders        // GET: Orders

        public ActionResult Index()        public ActionResult Index()        public ActionResult Index()

        {        {        {

            ViewBag.Title = "Quản lý đơn hàng";            ViewBag.Title = "Quản lý đơn hàng";            ViewBag.Title = "Quản lý đơn hàng";

            return View();            return View();            return View();

        }        }        }

        // AJAX: Get Orders List        // AJAX: Get Orders List

        // AJAX: Get Orders List        public JsonResult GetOrders(string keyword = "", string fromDate = "", string toDate = "",         public JsonResult GetOrders(string keyword = "", string fromDate = "", string toDate = "", 

        public JsonResult GetOrders(string keyword = "", string fromDate = "", string toDate = "",             string paymentMethod = "", string orderType = "", string deliveryMethod = "")            string paymentMethod = "", string orderType = "", string deliveryMethod = "")

            string paymentMethod = "", string orderType = "", string deliveryMethod = "")            // TODO: Implement actual data retrieval from database            // TODO: Implement actual data retrieval from database

        {            var orders = new List<object>            var orders = new List<object>

            // TODO: Implement actual data retrieval from database            {            {

            var orders = new List<object>                new {                 new { 

            {                    OrderCode = "HD001",                    OrderCode = "HD001",

                new {                     OrderTime = "12/09/2025 14:55",                    OrderTime = "12/09/2025 14:55",

                    OrderCode = "HD001",                    CustomerName = "NguyềE Văn A",                    CustomerName = "NguyềE Văn A",

                    OrderTime = "12/09/2025 14:55",                    OrderType = "Trả góp",                    OrderType = "Trả góp",

                    CustomerName = "Nguyễn Văn A",                    PaymentAmount = "25,500,000",                    PaymentAmount = "25,500,000",

                    OrderType = "Trả góp",                    PaymentMethod = "",                    PaymentMethod = "",

                    PaymentAmount = "25,500,000",                    PaymentStatus = "Trả góp",                    PaymentStatus = "Trả góp",

                    PaymentMethod = "",                    DeliveryMethod = "ChềExác nhận",                    DeliveryMethod = "ChềExác nhận",

                    PaymentStatus = "Trả góp",                    DeliveryStatus = "Hành động"                    DeliveryStatus = "Hành động"

                    DeliveryMethod = "Chờ xác nhận",                },                },

                    DeliveryStatus = "Hành động"                    OrderCode = "HD002",                    OrderCode = "HD002",

                },                    OrderType = "Đổi điểm",                    OrderType = "Đổi điểm",

                new {                     PaymentAmount = "2,596,321",                    PaymentAmount = "2,596,321",

                    OrderCode = "HD002",                    PaymentStatus = "Đã thanh toán",                    PaymentStatus = "Đã thanh toán",

                    OrderTime = "12/09/2025 14:55",                    OrderCode = "HD003",                    OrderCode = "HD003",

                    CustomerName = "Nguyễn Văn A",                    PaymentAmount = "23,000,000",                    PaymentAmount = "23,000,000",

                    OrderType = "Đổi điểm",                    OrderCode = "HD004",                    OrderCode = "HD004",

                    PaymentAmount = "2,596,321",                    OrderType = "Giá sềE,                    OrderType = "Giá sềE,

                    PaymentMethod = "",                    PaymentAmount = "3,000,000",                    PaymentAmount = "3,000,000",

                    PaymentStatus = "Đã thanh toán",                    PaymentMethod = "VIP C",                    PaymentMethod = "VIP C",

                    DeliveryMethod = "Chờ xác nhận",                    DeliveryMethod = "Đang giao hàng",                    DeliveryMethod = "Đang giao hàng",

                    DeliveryStatus = "Hành động"                    OrderCode = "HD005",                    OrderCode = "HD005",

                },                    PaymentAmount = "26,000,000",                    PaymentAmount = "26,000,000",

                new {                     PaymentMethod = "VIP A",                    PaymentMethod = "VIP A",

                    OrderCode = "HD003",                    OrderCode = "HD006",                    OrderCode = "HD006",

                    OrderTime = "12/09/2025 14:55",                    PaymentAmount = "30,000,000",                    PaymentAmount = "30,000,000",

                    CustomerName = "Nguyễn Văn A",                    PaymentMethod = "VIP B",                    PaymentMethod = "VIP B",

                    OrderType = "Trả góp",                    DeliveryMethod = "Đã giao hàng",                    DeliveryMethod = "Đã giao hàng",

                    PaymentAmount = "23,000,000",                    OrderCode = "HD007",                    OrderCode = "HD007",

                    PaymentMethod = "",                    PaymentAmount = "300,000",                    PaymentAmount = "300,000",

                    PaymentStatus = "Trả góp",                    PaymentMethod = "VIP D",                    PaymentMethod = "VIP D",

                    DeliveryMethod = "Chờ xác nhận",                    OrderCode = "HD008",                    OrderCode = "HD008",

                    DeliveryStatus = "Hành động"                    PaymentAmount = "250,000",                    PaymentAmount = "250,000",

                },                    OrderCode = "HD009",                    OrderCode = "HD009",

                new {                     PaymentAmount = "12,000,000",                    PaymentAmount = "12,000,000",

                    OrderCode = "HD004",                }                }

                    OrderTime = "12/09/2025 14:55",            };            };

                    CustomerName = "Nguyễn Văn A",            return Json(new { success = true, data = orders }, JsonRequestBehavior.AllowGet);            return Json(new { success = true, data = orders }, JsonRequestBehavior.AllowGet);

                    OrderType = "Giá sỉ",        // AJAX: Clear Filter        // AJAX: Clear Filter

                    PaymentAmount = "3,000,000",        public JsonResult ClearFilter()        public JsonResult ClearFilter()

                    PaymentMethod = "VIP C",            return Json(new { success = true }, JsonRequestBehavior.AllowGet);            return Json(new { success = true }, JsonRequestBehavior.AllowGet);

                    PaymentStatus = "Đã thanh toán",        // AJAX: Export Excel        // AJAX: Export Excel

                    DeliveryMethod = "Đang giao hàng",        public JsonResult ExportExcel()        public JsonResult ExportExcel()

                    DeliveryStatus = "Hành động"            // TODO: Implement Excel export logic            // TODO: Implement Excel export logic

                },            return Json(new { success = true, message = "Xuất file Excel thành công" }, JsonRequestBehavior.AllowGet);            return Json(new { success = true, message = "Xuất file Excel thành công" }, JsonRequestBehavior.AllowGet);

                new {         // AJAX: Print Selected Orders        // AJAX: Print Selected Orders

                    OrderCode = "HD005",        public JsonResult PrintSelected(List<string> orderIds)        public JsonResult PrintSelected(List<string> orderIds)

                    OrderTime = "12/09/2025 14:55",            // TODO: Implement print logic            // TODO: Implement print logic

                    CustomerName = "Nguyễn Văn A",            return Json(new { success = true, message = "In đơn đã chọn thành công" }, JsonRequestBehavior.AllowGet);            return Json(new { success = true, message = "In đơn đã chọn thành công" }, JsonRequestBehavior.AllowGet);

                    OrderType = "Đổi điểm",        // AJAX: Print Current Page        // AJAX: Print Current Page

                    PaymentAmount = "26,000,000",        public JsonResult PrintCurrentPage()        public JsonResult PrintCurrentPage()

                    PaymentMethod = "VIP A",            // TODO: Implement print current page logic            // TODO: Implement print current page logic

                    PaymentStatus = "Đã thanh toán",            return Json(new { success = true, message = "In trang hiện tại thành công" }, JsonRequestBehavior.AllowGet);            return Json(new { success = true, message = "In trang hiện tại thành công" }, JsonRequestBehavior.AllowGet);

                    DeliveryMethod = "Đang giao hàng",        // AJAX: Get VP List        // AJAX: Get VP List

                    DeliveryStatus = "Hành động"        public JsonResult GetVPList()        public JsonResult GetVPList()

                },            // TODO: Get actual VP list from database            // TODO: Get actual VP list from database

                new {             var vpList = new List<object>            var vpList = new List<object>

                    OrderCode = "HD006",                new { Id = "vp-a", Name = "VIP A - NguyềE Văn A" },                new { Id = "vp-a", Name = "VIP A - NguyềE Văn A" },

                    OrderTime = "12/09/2025 14:55",                new { Id = "vp-b", Name = "VIP B - Trần ThềEB" },                new { Id = "vp-b", Name = "VIP B - Trần ThềEB" },

                    CustomerName = "Nguyễn Văn A",                new { Id = "vp-c", Name = "VIP C - Lê Văn C" },                new { Id = "vp-c", Name = "VIP C - Lê Văn C" },

                    OrderType = "Trả góp",                new { Id = "vp-d", Name = "VIP D - Phạm ThềED" }                new { Id = "vp-d", Name = "VIP D - Phạm ThềED" }

                    PaymentAmount = "30,000,000",            return Json(new { success = true, data = vpList }, JsonRequestBehavior.AllowGet);            return Json(new { success = true, data = vpList }, JsonRequestBehavior.AllowGet);

                    PaymentMethod = "VIP B",        // AJAX: Assign VP to Order        // AJAX: Assign VP to Order

                    PaymentStatus = "Trả góp",        [HttpPost]        [HttpPost]

                    DeliveryMethod = "Đã giao hàng",        public JsonResult AssignVP(string orderId, string vpId, string note = "")        public JsonResult AssignVP(string orderId, string vpId, string note = "")

                    DeliveryStatus = "Hành động"            try            try

                },                // TODO: Implement actual VP assignment logic                // TODO: Implement actual VP assignment logic

                new {                 // 1. Validate order exists                // 1. Validate order exists

                    OrderCode = "HD007",                // 2. Validate VP exists                // 2. Validate VP exists

                    OrderTime = "12/09/2025 14:55",                // 3. Update order with assigned VP                // 3. Update order with assigned VP

                    CustomerName = "Nguyễn Văn A",                // 4. Log the assignment                // 4. Log the assignment

                    OrderType = "Đổi điểm",                // 5. Send notification to VP                // 5. Send notification to VP

                    PaymentAmount = "300,000",                                

                    PaymentMethod = "VIP D",                return Json(new {                 return Json(new { 

                    PaymentStatus = "Đã thanh toán",                    success = true,                     success = true, 

                    DeliveryMethod = "Đã giao hàng",                    message = "Phân bềEVP cho đơn hàng " + orderId + " thành công"                     message = "Phân bềEVP cho đơn hàng " + orderId + " thành công" 

                    DeliveryStatus = "Hành động"                });                });

                },            }            }

                new {             catch (Exception ex)            catch (Exception ex)

                    OrderCode = "HD008",                    success = false,                     success = false, 

                    OrderTime = "12/09/2025 14:55",                    message = "Có lỗi xảy ra khi phân bềEVP: " + ex.Message                     message = "Có lỗi xảy ra khi phân bềEVP: " + ex.Message 

                    CustomerName = "Nguyễn Văn A",        // GET: Orders/GetOrderDetail        // GET: Orders/TraGop

                    OrderType = "Giá sỉ",        public JsonResult GetOrderDetail(string orderId)        public ActionResult TraGop()

                    PaymentAmount = "250,000",            try            ViewBag.Title = "Quản lý đơn hàng trả góp";

                    PaymentMethod = "VIP D",            {            return View();

                    PaymentStatus = "Đã thanh toán",                // TODO: Implement actual data retrieval from database        }

                    DeliveryMethod = "Đã giao hàng",                // This is sample data matching the screenshot

                    DeliveryStatus = "Hành động"                var orderDetail = new        // GET: Orders/GiaSi

                },                {        public ActionResult GiaSi()

                new {                     OrderCode = orderId,        {

                    OrderCode = "HD009",                    CustomerName = "NguyềE Văn A",            ViewBag.Title = "Quản lý đơn hàng sềE;

                    OrderTime = "12/09/2025 14:55",                    Phone = "0123 456 789",            return View();

                    CustomerName = "Nguyễn Văn A",                    OrderDate = "12/09/2025 14:55",        }

                    OrderType = "Trả góp",                    VP = orderId == "HD001" || orderId == "HD002" || orderId == "HD003" ? "" : "VIP A",

                    PaymentAmount = "12,000,000",                    OrderType = orderId == "HD001" || orderId == "HD003" || orderId == "HD006" ? "Trả góp" : (orderId == "HD004" ? "Giá sềE : "Đổi điểm"),        // GET: Orders/DoiDiem

                    PaymentMethod = "VIP A",                    PaymentStatusHtml = orderId == "HD001" || orderId == "HD003" || orderId == "HD006"         public ActionResult DoiDiem()

                    PaymentStatus = "Trả góp",                        ? "<span class='status-installment'>Trả góp (50%)</span>"         {

                    DeliveryMethod = "Đã giao hàng",                        : "<span class='status-paid'>Đã thanh toán</span>",            ViewBag.Title = "Quản lý đơn hàng đổi điểm";

                    DeliveryStatus = "Hành động"                    DeliveryStatusHtml = orderId == "HD001" || orderId == "HD002" || orderId == "HD003"            return View();

                }                        ? "<span class='status-pending'>ChềExác nhận</span>"        }

            };                        : (orderId == "HD004" || orderId == "HD005" 

                            ? "<span class='status-delivering'>Đang giao hàng</span>"        // GET: Orders/KhuVuc

            return Json(new { success = true, data = orders }, JsonRequestBehavior.AllowGet);                            : "<span class='status-delivered'>Đã giao hàng</span>"),        public ActionResult KhuVuc()

        }                    Products = new[]        {

                    {            ViewBag.Title = "Quản lý đơn hàng khu vực";

        // AJAX: Clear Filter                        new            return View();

        public JsonResult ClearFilter()                        {        }

        {                            ImageUrl = "/Content/images/product-placeholder.jpg",

            return Json(new { success = true }, JsonRequestBehavior.AllowGet);                            Name = "Máy công nghềEvật lý trềEliệu lượng tử xung điện toàn thân",        // GET: Orders/Details/5

        }                            Quantity = 1,        public ActionResult Details(string id)

                            Price = "25.500.000āE        {

        // AJAX: Export Excel                        }            ViewBag.OrderId = id;

        public JsonResult ExportExcel()                    },            return View();

        {                    TotalAmount = "25.500.000āE,        }

            // TODO: Implement Excel export logic                    PaymentMethod = "Ví tiền mặt",

            return Json(new { success = true, message = "Xuất file Excel thành công" }, JsonRequestBehavior.AllowGet);                    WalletAmount = "6.700.000āE,        // POST: Orders/UpdateStatus

        }                    PaidAmount = "6.700.000āE,        [HttpPost]

                    RemainingAmount = "18.800.000āE        public JsonResult UpdateStatus(string orderId, string status)

        // AJAX: Print Selected Orders                };        {

        public JsonResult PrintSelected(List<string> orderIds)            try

        {                return Json(new { success = true, data = orderDetail }, JsonRequestBehavior.AllowGet);            {

            // TODO: Implement print logic            }                // TODO: Implement status update logic

            return Json(new { success = true, message = "In đơn đã chọn thành công" }, JsonRequestBehavior.AllowGet);            catch (Exception ex)                return Json(new { success = true, message = "Cập nhật trạng thái thành công" });

        }            {            }

                return Json(new {             catch (Exception ex)

        // AJAX: Print Current Page                    success = false,             {

        public JsonResult PrintCurrentPage()                    message = "Có lỗi xảy ra khi tải chi tiết đơn hàng: " + ex.Message                 return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });

        {                }, JsonRequestBehavior.AllowGet);            }

            // TODO: Implement print current page logic            }        }

            return Json(new { success = true, message = "In trang hiện tại thành công" }, JsonRequestBehavior.AllowGet);        }

        }        // POST: Orders/ApprovePointExchange

        // GET: Orders/TraGop        [HttpPost]

        // AJAX: Get VP List        public ActionResult TraGop()        public JsonResult ApprovePointExchange(string orderId)

        public JsonResult GetVPList()            ViewBag.Title = "Quản lý đơn hàng trả góp";            try

        {            return View();            {

            // TODO: Get actual VP list from database        }                // TODO: Implement point exchange approval logic here

            var vpList = new List<object>                // This would typically involve:

            {        // GET: Orders/GiaSi                // 1. Validate point exchange request

                new { Id = "vp-a", Name = "VIP A - Nguyễn Văn A" },        public ActionResult GiaSi()                // 2. Deduct points from customer account

                new { Id = "vp-b", Name = "VIP B - Trần Thị B" },        {                // 3. Update order status to confirmed

                new { Id = "vp-c", Name = "VIP C - Lê Văn C" },            ViewBag.Title = "Quản lý đơn hàng giá sềE;                // 4. Log the transaction

                new { Id = "vp-d", Name = "VIP D - Phạm Thị D" }            return View();                

            };        }                return Json(new { 

            return Json(new { success = true, data = vpList }, JsonRequestBehavior.AllowGet);                    success = true, 

        }        // GET: Orders/DoiDiem                    message = "Duyệt đổi điểm thành công" 

        public ActionResult DoiDiem()                });

        // AJAX: Assign VP to Order        {            }

        [HttpPost]            ViewBag.Title = "Quản lý đơn hàng đổi điểm";            catch (Exception ex)

        public JsonResult AssignVP(string orderId, string vpId, string note = "")                    success = false, 

        {        // GET: Orders/KhuVuc                    message = "Có lỗi xảy ra khi duyệt đổi điểm: " + ex.Message 

            try        public ActionResult KhuVuc()                });

            {            ViewBag.Title = "Quản lý đơn hàng khu vực";        }

                // TODO: Implement actual VP assignment logic            return View();

                // 1. Validate order exists        }        // GET: Orders/PrintInvoice/5

                // 2. Validate VP exists        public ActionResult PrintInvoice(string id)

                // 3. Update order with assigned VP        // GET: Orders/Details/5        {

                // 4. Log the assignment        public ActionResult Details(string id)            // TODO: Implement invoice printing functionality

                // 5. Send notification to VP        {            // This would generate and return a printable invoice

                            ViewBag.OrderId = id;            ViewBag.OrderId = id;

                return Json(new {     }

                    success = true,         // POST: Orders/UpdateStatus}

                    message = "Phân bổ VP cho đơn hàng " + orderId + " thành công"         [HttpPost]

                });        public JsonResult UpdateStatus(string orderId, string status)

            }        {

            catch (Exception ex)            {

            {                // TODO: Implement status update logic

                return Json(new {                 return Json(new { success = true, message = "Cập nhật trạng thái thành công" });

                    success = false,             }

                    message = "Có lỗi xảy ra khi phân bổ VP: " + ex.Message             catch (Exception ex)

                });                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });

            }        public JsonResult ApprovePointExchange(string orderId)

        }                // TODO: Implement point exchange approval logic here

                // 1. Validate point exchange request

        // GET: Orders/GetOrderDetail                // 2. Deduct points from customer account

        public JsonResult GetOrderDetail(string orderId)                // 3. Update order status to confirmed

        {                // 4. Log the transaction

            try                

            {                return Json(new { 

                // TODO: Implement actual data retrieval from database                    message = "Duyệt đổi điểm thành công" 

                // This is sample data matching the screenshot                });

                var orderDetail = new                    message = "Có lỗi xảy ra khi duyệt đổi điểm: " + ex.Message 

                {        // GET: Orders/PrintInvoice/5

                    OrderCode = orderId,            // TODO: Implement invoice printing functionality

                    CustomerName = "Nguyễn Văn A",            // This would generate and return a printable invoice

                    Phone = "0123 456 789",            ViewBag.OrderId = id;

                    OrderDate = "12/09/2025 14:55",        // GET: Orders/ViewInstallmentInvoice

                    VP = orderId == "HD001" || orderId == "HD002" || orderId == "HD003" ? "" : "VIP A",        public ActionResult ViewInstallmentInvoice(string orderId)

                    OrderType = orderId == "HD001" || orderId == "HD003" || orderId == "HD006" ? "Trả góp" : (orderId == "HD004" ? "Giá sỉ" : "Đổi điểm"),            // TODO: Implement installment invoice view

                    PaymentStatusHtml = orderId == "HD001" || orderId == "HD003" || orderId == "HD006"             ViewBag.OrderId = orderId;

                        ? "<span class='status-installment'>Trả góp (50%)</span>" }

                        : "<span class='status-paid'>Đã thanh toán</span>",
                    DeliveryStatusHtml = orderId == "HD001" || orderId == "HD002" || orderId == "HD003"
                        ? "<span class='status-pending'>Chờ xác nhận</span>"
                        : (orderId == "HD004" || orderId == "HD005" 
                            ? "<span class='status-delivering'>Đang giao hàng</span>"
                            : "<span class='status-delivered'>Đã giao hàng</span>"),
                    Products = new[]
                    {
                        new
                        {
                            ImageUrl = "/Content/images/product-placeholder.jpg",
                            Name = "Máy công nghệ vật lý trị liệu lượng tử xung điện toàn thân",
                            Quantity = 1,
                            Price = "25.500.000đ"
                        }
                    },
                    TotalAmount = "25.500.000đ",
                    PaymentMethod = "Ví tiền mặt",
                    WalletAmount = "6.700.000đ",
                    PaidAmount = "6.700.000đ",
                    RemainingAmount = "18.800.000đ"
                };

                return Json(new { success = true, data = orderDetail }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = "Có lỗi xảy ra khi tải chi tiết đơn hàng: " + ex.Message 
                }, JsonRequestBehavior.AllowGet);
            }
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
            ViewBag.Title = "Quản lý đơn hàng giá sỉ";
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
