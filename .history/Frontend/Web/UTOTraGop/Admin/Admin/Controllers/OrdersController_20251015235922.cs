using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Admin.Services;
using Admin.Models.DTOs;

namespace Admin.Controllers
{
    public class OrdersController : Controller
    {
        private readonly AdminApiService _apiService;

        public OrdersController()
        {
            _apiService = new AdminApiService();
        }
        // GET: Orders
        public ActionResult Index()
        {
            ViewBag.Title = "Quản lý đơn hàng";
            return View();
        }

        // AJAX: Get Orders
        public JsonResult GetOrders()
        {
            var orders = new List<object>
            {
                new { OrderId = "1", OrderCode = "HD001", CustomerName = "Nguyễn Văn A", OrderType = "Trả góp", PaymentAmount = "25.500.000đ", PaymentStatus = "<span class='status-installment'>Trả góp (50%)</span>", DeliveryStatus = "<span class='status-pending'>Chờ xác nhận</span>", OrderDate = "12/09/2025 14:55", VP = "" },
                new { OrderId = "2", OrderCode = "HD002", CustomerName = "Trần Thị B", OrderType = "Đổi điểm", PaymentAmount = "32.800.000đ", PaymentStatus = "<span class='status-paid'>Đã thanh toán</span>", DeliveryStatus = "<span class='status-delivering'>Đang giao</span>", OrderDate = "10/09/2025 10:20", VP = "" },
                new { OrderId = "3", OrderCode = "HD003", CustomerName = "Lê Văn C", OrderType = "Trả góp", PaymentAmount = "15.200.000đ", PaymentStatus = "<span class='status-installment'>Trả góp (30%)</span>", DeliveryStatus = "<span class='status-delivered'>Đã giao</span>", OrderDate = "09/09/2025 16:45", VP = "" },
                new { OrderId = "4", OrderCode = "HD004", CustomerName = "Phạm Thị D", OrderType = "Giá sỉ", PaymentAmount = "28.500.000đ", PaymentStatus = "<span class='status-paid'>Đã thanh toán</span>", DeliveryStatus = "<span class='status-delivered'>Đã giao</span>", OrderDate = "08/09/2025 09:15", VP = "VIP A" },
                new { OrderId = "5", OrderCode = "HD005", CustomerName = "Hoàng Văn E", OrderType = "Đổi điểm", PaymentAmount = "19.800.000đ", PaymentStatus = "<span class='status-paid'>Đã thanh toán</span>", DeliveryStatus = "<span class='status-pending'>Chờ xác nhận</span>", OrderDate = "07/09/2025 14:30", VP = "VIP B" },
                new { OrderId = "6", OrderCode = "HD006", CustomerName = "Vũ Thị F", OrderType = "Trả góp", PaymentAmount = "41.200.000đ", PaymentStatus = "<span class='status-installment'>Trả góp (20%)</span>", DeliveryStatus = "<span class='status-delivering'>Đang giao</span>", OrderDate = "06/09/2025 11:00", VP = "VIP C" },
                new { OrderId = "7", OrderCode = "HD007", CustomerName = "Đặng Văn G", OrderType = "Đổi điểm", PaymentAmount = "23.400.000đ", PaymentStatus = "<span class='status-paid'>Đã thanh toán</span>", DeliveryStatus = "<span class='status-delivered'>Đã giao</span>", OrderDate = "05/09/2025 15:50", VP = "VIP D" },
                new { OrderId = "8", OrderCode = "HD008", CustomerName = "Bùi Thị H", OrderType = "Đổi điểm", PaymentAmount = "36.700.000đ", PaymentStatus = "<span class='status-paid'>Đã thanh toán</span>", DeliveryStatus = "<span class='status-pending'>Chờ xác nhận</span>", OrderDate = "04/09/2025 08:40", VP = "VIP A" },
                new { OrderId = "9", OrderCode = "HD009", CustomerName = "Ngô Văn I", OrderType = "Đổi điểm", PaymentAmount = "17.900.000đ", PaymentStatus = "<span class='status-paid'>Đã thanh toán</span>", DeliveryStatus = "<span class='status-delivering'>Đang giao</span>", OrderDate = "03/09/2025 13:25", VP = "VIP B" }
            };
            return Json(new { success = true, data = orders }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ClearFilter()
        {
            return Json(new { success = true, message = "Đã xóa bộ lọc" }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ExportExcel()
        {
            return Json(new { success = true, message = "Xuất file Excel thành công" }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult PrintSelected(List<string> orderIds)
        {
            return Json(new { success = true, message = "In đơn đã chọn thành công" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult PrintCurrentPage()
        {
            return Json(new { success = true, message = "In trang hiện tại thành công" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetVPList()
        {
            try
            {
                var vpList = new List<object>
                {
                    new { Id = "1", Name = "VP A" },
                    new { Id = "2", Name = "VP B" },
                    new { Id = "3", Name = "VP C" },
                    new { Id = "4", Name = "VP D" },
                    new { Id = "5", Name = "VP E" }
                };
                return Json(new { success = true, data = vpList }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult AssignVP(string orderId, string vpId, string note)
        {
            try
            {
                return Json(new { success = true, message = "Phân bổ VP thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetOrderDetails(string orderId)
        {
            try
            {
                var orderDetail = new
                {
                    OrderCode = orderId,
                    CustomerName = "Nguyễn Văn A",
                    Phone = "0123 456 789",
                    OrderTime = "12/09/2025 14:55",
                    VP = orderId == "HD001" || orderId == "HD002" || orderId == "HD003" ? "" : "VP A",
                    OrderType = orderId == "HD001" || orderId == "HD003" || orderId == "HD006" ? "Trả góp" : (orderId == "HD004" ? "Giá sỉ" : "Đổi điểm"),
                    PaymentStatus = orderId == "HD001" || orderId == "HD003" || orderId == "HD006" ? "Trả góp (50%)" : "Đã thanh toán",
                    DeliveryStatus = orderId == "HD001" || orderId == "HD005" || orderId == "HD008" ? "Chờ xác nhận" : (orderId == "HD002" || orderId == "HD006" || orderId == "HD009" ? "Đang giao hàng" : "Đã giao hàng"),
                    Products = new[]
                    {
                        new
                        {
                            Image = "/Content/images/product-placeholder.jpg",
                            ProductName = "Máy công nghệ vật lý trị liệu hương xạ điện toàn thân",
                            Quantity = "1",
                            Price = "25,500,000đ"
                        }
                    },
                    TotalAmount = "25,500,000đ",
                    PaymentMethod = "Ví tiền mặt",
                    CashWallet = "6,700,000đ",
                    PaidAmount = "6,700,000đ",
                    RemainingAmount = "18,800,000đ"
                };
                return Json(new { success = true, data = orderDetail }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra khi tải chi tiết đơn hàng: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetOrderDetail(string orderId)
        {
            try
            {
                var orderDetail = new
                {
                    OrderCode = orderId,
                    CustomerName = "Nguyễn Văn A",
                    Phone = "0123 456 789",
                    OrderDate = "12/09/2025 14:55",
                    VP = orderId == "HD001" || orderId == "HD002" || orderId == "HD003" ? "" : "VIP A - Nguyễn Văn An",
                    OrderType = orderId == "HD001" || orderId == "HD003" || orderId == "HD006" ? "Trả góp" : (orderId == "HD004" ? "Giá sỉ" : "Đổi điểm"),
                    PaymentStatusHtml = orderId == "HD001" || orderId == "HD003" || orderId == "HD006" ? "<span class='status-installment'>Trả góp (50%)</span>" : "<span class='status-paid'>Đã thanh toán</span>",
                    DeliveryStatusHtml = orderId == "HD001" || orderId == "HD005" || orderId == "HD008" ? "<span class='status-pending'>Chờ xác nhận</span>" : (orderId == "HD002" || orderId == "HD006" || orderId == "HD009" ? "<span class='status-delivering'>Đang giao</span>" : "<span class='status-delivered'>Đã giao</span>"),
                    Products = new[]
                    {
                        new
                        {
                            ImageUrl = "/Content/images/product-placeholder.jpg",
                            Name = "Máy công nghệ UNIONTEK X1 Pro",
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
                return Json(new { success = false, message = "Có lỗi xảy ra khi tải chi tiết đơn hàng: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ViewInstallmentInvoice(string orderId)
        {
            ViewBag.OrderId = orderId;
            return View();
        }

        public ActionResult TraGop()
        {
            ViewBag.Title = "Quản lý đơn hàng trả góp";
            return View();
        }

        // GET: Thu Noi No (Debt Collection)
        public ActionResult ThuHoiNo()
        {
            ViewBag.Title = "Quản lý thu nội nợ";
            return View();
        }

        public ActionResult GiaSi()
        {
            ViewBag.Title = "Quản lý đơn hàng giá sỉ";
            return View();
        }

        public ActionResult DoiDiem()
        {
            ViewBag.Title = "Quản lý đơn hàng đổi điểm";
            return View();
        }

        public ActionResult KhuVuc()
        {
            ViewBag.Title = "Quản lý đơn hàng theo khu vực";
            return View();
        }

        public ActionResult Details(string id)
        {
            ViewBag.OrderId = id;
            return View();
        }

        [HttpPost]
        public JsonResult UpdateStatus(string orderId, string status)
        {
            try
            {
                return Json(new { success = true, message = "Cập nhật trạng thái thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult ApprovePointExchange(string orderId)
        {
            try
            {
                return Json(new { success = true, message = "Đã duyệt đơn đổi điểm" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        public ActionResult PrintInvoice(string id)
        {
            ViewBag.OrderId = id;
            return View();
        }

        // GET: Installment Detail Page
        public ActionResult InstallmentDetail(string id)
        {
            ViewBag.InstallmentId = id;
            return View();
        }

        // GET: Installment Rejected Page
        public ActionResult InstallmentRejected(string id)
        {
            ViewBag.InstallmentId = id;
            return View();
        }

        // POST: Reject Installment
        [HttpPost]
        public JsonResult RejectInstallment(string installmentId, string reason)
        {
            try
            {
                // TODO: Implement reject logic
                // 1. Update installment status to "Rejected"
                // 2. Save rejection reason
                // 3. Send notification to customer
                
                return Json(new { success = true, message = "Đã từ chối hồ sơ trả góp thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        // POST: Approve Installment
        [HttpPost]
        public JsonResult ApproveInstallment(string installmentId, string note)
        {
            try
            {
                // TODO: Implement approve logic
                // 1. Update installment status to "Approved"
                // 2. Save approval note
                // 3. Create payment schedule
                // 4. Send notification to customer
                
                return Json(new { success = true, message = "Đã duyệt hồ sơ trả góp thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        // POST: Send Reminder
        [HttpPost]
        public JsonResult SendReminder(string installmentId)
        {
            try
            {
                // TODO: Implement send reminder logic
                // 1. Get customer contact information
                // 2. Send SMS/Email reminder
                // 3. Log the reminder action
                
                return Json(new { success = true, message = "Đã gửi nhắc nhở thanh toán thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }
    }
}