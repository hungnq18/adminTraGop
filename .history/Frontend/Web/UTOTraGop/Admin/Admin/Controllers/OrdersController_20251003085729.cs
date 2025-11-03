using System;using System;using System;using System;

using System.Collections.Generic;

using System.Linq;using System.Collections.Generic;

using System.Web;

using System.Web.Mvc;using System.Linq;using System.Collections.Generic;using System.Collections.Generic;



namespace Admin.Controllersusing System.Web;using System.Linq;using System.Linq;

{

    public class OrdersController : Controllerusing System.Web.Mvc;using System.Web;using System.Web;

    {

        // GET: Ordersusing System.Web.Mvc;using System.Web.Mvc;

        public ActionResult Index()

        {namespace Admin.Controllersnamespace Admin.Controllersnamespace Admin.Controllers

            ViewBag.Title = "Quản lý đơn hàng";

            return View();{{{

        }

    public class OrdersController : Controller    public class OrdersController : Controller    public class OrdersController : Controller

        // AJAX: Get Orders

        public JsonResult GetOrders()    {    {    {

        {

            var orders = new List<object>        // GET: Orders        // GET: Orders        // GET: Orders

            {

                new { OrderId = "1", OrderCode = "HD001", CustomerName = "Nguyễn Văn A", OrderType = "Trả góp", PaymentAmount = "25.500.000đ", PaymentStatus = "<span class='status-installment'>Trả góp (50%)</span>", DeliveryStatus = "<span class='status-pending'>Chờ xác nhận</span>", OrderDate = "12/09/2025 14:55", VP = "" },        public ActionResult Index()        public ActionResult Index()        public ActionResult Index()

                new { OrderId = "2", OrderCode = "HD002", CustomerName = "Trần Thị B", OrderType = "Đổi điểm", PaymentAmount = "32.800.000đ", PaymentStatus = "<span class='status-paid'>Đã thanh toán</span>", DeliveryStatus = "<span class='status-delivering'>Đang giao</span>", OrderDate = "10/09/2025 10:20", VP = "" },

                new { OrderId = "3", OrderCode = "HD003", CustomerName = "Lê Văn C", OrderType = "Trả góp", PaymentAmount = "15.200.000đ", PaymentStatus = "<span class='status-installment'>Trả góp (30%)</span>", DeliveryStatus = "<span class='status-delivered'>Đã giao</span>", OrderDate = "09/09/2025 16:45", VP = "" },        {        {        {

                new { OrderId = "4", OrderCode = "HD004", CustomerName = "Phạm Thị D", OrderType = "Giá sỉ", PaymentAmount = "28.500.000đ", PaymentStatus = "<span class='status-paid'>Đã thanh toán</span>", DeliveryStatus = "<span class='status-delivered'>Đã giao</span>", OrderDate = "08/09/2025 09:15", VP = "VIP A" },

                new { OrderId = "5", OrderCode = "HD005", CustomerName = "Hoàng Văn E", OrderType = "Đổi điểm", PaymentAmount = "19.800.000đ", PaymentStatus = "<span class='status-paid'>Đã thanh toán</span>", DeliveryStatus = "<span class='status-pending'>Chờ xác nhận</span>", OrderDate = "07/09/2025 14:30", VP = "VIP B" },            ViewBag.Title = "Quản lý đơn hàng";            ViewBag.Title = "Quản lý đơn hàng";            ViewBag.Title = "Quản lý đơn hàng";

                new { OrderId = "6", OrderCode = "HD006", CustomerName = "Vũ Thị F", OrderType = "Trả góp", PaymentAmount = "41.200.000đ", PaymentStatus = "<span class='status-installment'>Trả góp (20%)</span>", DeliveryStatus = "<span class='status-delivering'>Đang giao</span>", OrderDate = "06/09/2025 11:00", VP = "VIP C" },

                new { OrderId = "7", OrderCode = "HD007", CustomerName = "Đặng Văn G", OrderType = "Đổi điểm", PaymentAmount = "23.400.000đ", PaymentStatus = "<span class='status-paid'>Đã thanh toán</span>", DeliveryStatus = "<span class='status-delivered'>Đã giao</span>", OrderDate = "05/09/2025 15:50", VP = "VIP D" },            return View();            return View();            return View();

                new { OrderId = "8", OrderCode = "HD008", CustomerName = "Bùi Thị H", OrderType = "Đổi điểm", PaymentAmount = "36.700.000đ", PaymentStatus = "<span class='status-paid'>Đã thanh toán</span>", DeliveryStatus = "<span class='status-pending'>Chờ xác nhận</span>", OrderDate = "04/09/2025 08:40", VP = "VIP A" },

                new { OrderId = "9", OrderCode = "HD009", CustomerName = "Ngô Văn I", OrderType = "Đổi điểm", PaymentAmount = "17.900.000đ", PaymentStatus = "<span class='status-paid'>Đã thanh toán</span>", DeliveryStatus = "<span class='status-delivering'>Đang giao</span>", OrderDate = "03/09/2025 13:25", VP = "VIP B" }        }        }        }

            };

            return Json(new { success = true, data = orders }, JsonRequestBehavior.AllowGet);        // AJAX: Get Orders List        // AJAX: Get Orders List

        }

        // AJAX: Get Orders List        public JsonResult GetOrders(string keyword = "", string fromDate = "", string toDate = "",         public JsonResult GetOrders(string keyword = "", string fromDate = "", string toDate = "", 

        public JsonResult ClearFilter()

        {        public JsonResult GetOrders(string keyword = "", string fromDate = "", string toDate = "",             string paymentMethod = "", string orderType = "", string deliveryMethod = "")            string paymentMethod = "", string orderType = "", string deliveryMethod = "")

            return Json(new { success = true, message = "Đã xóa bộ lọc" }, JsonRequestBehavior.AllowGet);

        }            string paymentMethod = "", string orderType = "", string deliveryMethod = "")            // TODO: Implement actual data retrieval from database            // TODO: Implement actual data retrieval from database



        public JsonResult ExportExcel()        {            var orders = new List<object>            var orders = new List<object>

        {

            return Json(new { success = true, message = "Xuất file Excel thành công" }, JsonRequestBehavior.AllowGet);            // TODO: Implement actual data retrieval from database            {            {

        }

            var orders = new List<object>                new {                 new { 

        public JsonResult PrintSelected(List<string> orderIds)

        {            {                    OrderCode = "HD001",                    OrderCode = "HD001",

            return Json(new { success = true, message = "In đơn đã chọn thành công" }, JsonRequestBehavior.AllowGet);

        }                new {                     OrderTime = "12/09/2025 14:55",                    OrderTime = "12/09/2025 14:55",



        public JsonResult PrintCurrentPage()                    OrderCode = "HD001",                    CustomerName = "NguyềE Văn A",                    CustomerName = "NguyềE Văn A",

        {

            return Json(new { success = true, message = "In trang hiện tại thành công" }, JsonRequestBehavior.AllowGet);                    OrderTime = "12/09/2025 14:55",                    OrderType = "Trả góp",                    OrderType = "Trả góp",

        }

                    CustomerName = "Nguyễn Văn A",                    PaymentAmount = "25,500,000",                    PaymentAmount = "25,500,000",

        public JsonResult GetVPList()

        {                    OrderType = "Trả góp",                    PaymentMethod = "",                    PaymentMethod = "",

            var vpList = new List<object>

            {                    PaymentAmount = "25,500,000",                    PaymentStatus = "Trả góp",                    PaymentStatus = "Trả góp",

                new { VPId = "1", VPName = "VIP A - Nguyễn Văn An" },

                new { VPId = "2", VPName = "VIP B - Trần Thị Bích" },                    PaymentMethod = "",                    DeliveryMethod = "ChềExác nhận",                    DeliveryMethod = "ChềExác nhận",

                new { VPId = "3", VPName = "VIP C - Lê Văn Cường" },

                new { VPId = "4", VPName = "VIP D - Phạm Thị Duyên" }                    PaymentStatus = "Trả góp",                    DeliveryStatus = "Hành động"                    DeliveryStatus = "Hành động"

            };

            return Json(new { success = true, data = vpList }, JsonRequestBehavior.AllowGet);                    DeliveryMethod = "Chờ xác nhận",                },                },

        }

                    DeliveryStatus = "Hành động"                    OrderCode = "HD002",                    OrderCode = "HD002",

        [HttpPost]

        public JsonResult AssignVP(string orderId, string vpId, string note)                },                    OrderType = "Đổi điểm",                    OrderType = "Đổi điểm",

        {

            try                new {                     PaymentAmount = "2,596,321",                    PaymentAmount = "2,596,321",

            {

                return Json(new { success = true, message = "Phân bổ VP thành công" });                    OrderCode = "HD002",                    PaymentStatus = "Đã thanh toán",                    PaymentStatus = "Đã thanh toán",

            }

            catch (Exception ex)                    OrderTime = "12/09/2025 14:55",                    OrderCode = "HD003",                    OrderCode = "HD003",

            {

                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });                    CustomerName = "Nguyễn Văn A",                    PaymentAmount = "23,000,000",                    PaymentAmount = "23,000,000",

            }

        }                    OrderType = "Đổi điểm",                    OrderCode = "HD004",                    OrderCode = "HD004",



        public JsonResult GetOrderDetail(string orderId)                    PaymentAmount = "2,596,321",                    OrderType = "Giá sềE,                    OrderType = "Giá sềE,

        {

            try                    PaymentMethod = "",                    PaymentAmount = "3,000,000",                    PaymentAmount = "3,000,000",

            {

                var orderDetail = new                    PaymentStatus = "Đã thanh toán",                    PaymentMethod = "VIP C",                    PaymentMethod = "VIP C",

                {

                    OrderCode = orderId,                    DeliveryMethod = "Chờ xác nhận",                    DeliveryMethod = "Đang giao hàng",                    DeliveryMethod = "Đang giao hàng",

                    CustomerName = "Nguyễn Văn A",

                    Phone = "0123 456 789",                    DeliveryStatus = "Hành động"                    OrderCode = "HD005",                    OrderCode = "HD005",

                    OrderDate = "12/09/2025 14:55",

                    VP = orderId == "HD001" || orderId == "HD002" || orderId == "HD003" ? "" : "VIP A - Nguyễn Văn An",                },                    PaymentAmount = "26,000,000",                    PaymentAmount = "26,000,000",

                    OrderType = orderId == "HD001" || orderId == "HD003" || orderId == "HD006" ? "Trả góp" : (orderId == "HD004" ? "Giá sỉ" : "Đổi điểm"),

                    PaymentStatusHtml = orderId == "HD001" || orderId == "HD003" || orderId == "HD006" ? "<span class='status-installment'>Trả góp (50%)</span>" : "<span class='status-paid'>Đã thanh toán</span>",                new {                     PaymentMethod = "VIP A",                    PaymentMethod = "VIP A",

                    DeliveryStatusHtml = orderId == "HD001" || orderId == "HD005" || orderId == "HD008" ? "<span class='status-pending'>Chờ xác nhận</span>" : (orderId == "HD002" || orderId == "HD006" || orderId == "HD009" ? "<span class='status-delivering'>Đang giao</span>" : "<span class='status-delivered'>Đã giao</span>"),

                    Products = new[]                    OrderCode = "HD003",                    OrderCode = "HD006",                    OrderCode = "HD006",

                    {

                        new                    OrderTime = "12/09/2025 14:55",                    PaymentAmount = "30,000,000",                    PaymentAmount = "30,000,000",

                        {

                            ImageUrl = "/Content/images/product-placeholder.jpg",                    CustomerName = "Nguyễn Văn A",                    PaymentMethod = "VIP B",                    PaymentMethod = "VIP B",

                            Name = "Máy công nghệ UNIONTEK X1 Pro",

                            Quantity = 1,                    OrderType = "Trả góp",                    DeliveryMethod = "Đã giao hàng",                    DeliveryMethod = "Đã giao hàng",

                            Price = "25.500.000đ"

                        }                    PaymentAmount = "23,000,000",                    OrderCode = "HD007",                    OrderCode = "HD007",

                    },

                    TotalAmount = "25.500.000đ",                    PaymentMethod = "",                    PaymentAmount = "300,000",                    PaymentAmount = "300,000",

                    PaymentMethod = "Ví tiền mặt",

                    WalletAmount = "6.700.000đ",                    PaymentStatus = "Trả góp",                    PaymentMethod = "VIP D",                    PaymentMethod = "VIP D",

                    PaidAmount = "6.700.000đ",

                    RemainingAmount = "18.800.000đ"                    DeliveryMethod = "Chờ xác nhận",                    OrderCode = "HD008",                    OrderCode = "HD008",

                };

                return Json(new { success = true, data = orderDetail }, JsonRequestBehavior.AllowGet);                    DeliveryStatus = "Hành động"                    PaymentAmount = "250,000",                    PaymentAmount = "250,000",

            }

            catch (Exception ex)                },                    OrderCode = "HD009",                    OrderCode = "HD009",

            {

                return Json(new { success = false, message = "Có lỗi xảy ra khi tải chi tiết đơn hàng: " + ex.Message }, JsonRequestBehavior.AllowGet);                new {                     PaymentAmount = "12,000,000",                    PaymentAmount = "12,000,000",

            }

        }                    OrderCode = "HD004",                }                }



        public ActionResult ViewInstallmentInvoice(string orderId)                    OrderTime = "12/09/2025 14:55",            };            };

        {

            ViewBag.OrderId = orderId;                    CustomerName = "Nguyễn Văn A",            return Json(new { success = true, data = orders }, JsonRequestBehavior.AllowGet);            return Json(new { success = true, data = orders }, JsonRequestBehavior.AllowGet);

            return View();

        }                    OrderType = "Giá sỉ",        // AJAX: Clear Filter        // AJAX: Clear Filter



        public ActionResult TraGop()                    PaymentAmount = "3,000,000",        public JsonResult ClearFilter()        public JsonResult ClearFilter()

        {

            ViewBag.Title = "Quản lý đơn hàng trả góp";                    PaymentMethod = "VIP C",            return Json(new { success = true }, JsonRequestBehavior.AllowGet);            return Json(new { success = true }, JsonRequestBehavior.AllowGet);

            return View();

        }                    PaymentStatus = "Đã thanh toán",        // AJAX: Export Excel        // AJAX: Export Excel



        public ActionResult GiaSi()                    DeliveryMethod = "Đang giao hàng",        public JsonResult ExportExcel()        public JsonResult ExportExcel()

        {

            ViewBag.Title = "Quản lý đơn hàng giá sỉ";                    DeliveryStatus = "Hành động"            // TODO: Implement Excel export logic            // TODO: Implement Excel export logic

            return View();

        }                },            return Json(new { success = true, message = "Xuất file Excel thành công" }, JsonRequestBehavior.AllowGet);            return Json(new { success = true, message = "Xuất file Excel thành công" }, JsonRequestBehavior.AllowGet);



        public ActionResult DoiDiem()                new {         // AJAX: Print Selected Orders        // AJAX: Print Selected Orders

        {

            ViewBag.Title = "Quản lý đơn hàng đổi điểm";                    OrderCode = "HD005",        public JsonResult PrintSelected(List<string> orderIds)        public JsonResult PrintSelected(List<string> orderIds)

            return View();

        }                    OrderTime = "12/09/2025 14:55",            // TODO: Implement print logic            // TODO: Implement print logic



        public ActionResult KhuVuc()                    CustomerName = "Nguyễn Văn A",            return Json(new { success = true, message = "In đơn đã chọn thành công" }, JsonRequestBehavior.AllowGet);            return Json(new { success = true, message = "In đơn đã chọn thành công" }, JsonRequestBehavior.AllowGet);

        {

            ViewBag.Title = "Quản lý đơn hàng theo khu vực";                    OrderType = "Đổi điểm",        // AJAX: Print Current Page        // AJAX: Print Current Page

            return View();

        }                    PaymentAmount = "26,000,000",        public JsonResult PrintCurrentPage()        public JsonResult PrintCurrentPage()



        public ActionResult Details(string id)                    PaymentMethod = "VIP A",            // TODO: Implement print current page logic            // TODO: Implement print current page logic

        {

            ViewBag.OrderId = id;                    PaymentStatus = "Đã thanh toán",            return Json(new { success = true, message = "In trang hiện tại thành công" }, JsonRequestBehavior.AllowGet);            return Json(new { success = true, message = "In trang hiện tại thành công" }, JsonRequestBehavior.AllowGet);

            return View();

        }                    DeliveryMethod = "Đang giao hàng",        // AJAX: Get VP List        // AJAX: Get VP List



        [HttpPost]                    DeliveryStatus = "Hành động"        public JsonResult GetVPList()        public JsonResult GetVPList()

        public JsonResult UpdateStatus(string orderId, string status)

        {                },            // TODO: Get actual VP list from database            // TODO: Get actual VP list from database

            try

            {                new {             var vpList = new List<object>            var vpList = new List<object>

                return Json(new { success = true, message = "Cập nhật trạng thái thành công" });

            }                    OrderCode = "HD006",                new { Id = "vp-a", Name = "VIP A - NguyềE Văn A" },                new { Id = "vp-a", Name = "VIP A - NguyềE Văn A" },

            catch (Exception ex)

            {                    OrderTime = "12/09/2025 14:55",                new { Id = "vp-b", Name = "VIP B - Trần ThềEB" },                new { Id = "vp-b", Name = "VIP B - Trần ThềEB" },

                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });

            }                    CustomerName = "Nguyễn Văn A",                new { Id = "vp-c", Name = "VIP C - Lê Văn C" },                new { Id = "vp-c", Name = "VIP C - Lê Văn C" },

        }

                    OrderType = "Trả góp",                new { Id = "vp-d", Name = "VIP D - Phạm ThềED" }                new { Id = "vp-d", Name = "VIP D - Phạm ThềED" }

        [HttpPost]

        public JsonResult ApprovePointExchange(string orderId)                    PaymentAmount = "30,000,000",            return Json(new { success = true, data = vpList }, JsonRequestBehavior.AllowGet);            return Json(new { success = true, data = vpList }, JsonRequestBehavior.AllowGet);

        {

            try                    PaymentMethod = "VIP B",        // AJAX: Assign VP to Order        // AJAX: Assign VP to Order

            {

                return Json(new { success = true, message = "Đã duyệt đơn đổi điểm" });                    PaymentStatus = "Trả góp",        [HttpPost]        [HttpPost]

            }

            catch (Exception ex)                    DeliveryMethod = "Đã giao hàng",        public JsonResult AssignVP(string orderId, string vpId, string note = "")        public JsonResult AssignVP(string orderId, string vpId, string note = "")

            {

                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });                    DeliveryStatus = "Hành động"            try            try

            }

        }                },                // TODO: Implement actual VP assignment logic                // TODO: Implement actual VP assignment logic



        public ActionResult PrintInvoice(string id)                new {                 // 1. Validate order exists                // 1. Validate order exists

        {

            ViewBag.OrderId = id;                    OrderCode = "HD007",                // 2. Validate VP exists                // 2. Validate VP exists

            return View();

        }                    OrderTime = "12/09/2025 14:55",                // 3. Update order with assigned VP                // 3. Update order with assigned VP

    }

}                    CustomerName = "Nguyễn Văn A",                // 4. Log the assignment                // 4. Log the assignment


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
