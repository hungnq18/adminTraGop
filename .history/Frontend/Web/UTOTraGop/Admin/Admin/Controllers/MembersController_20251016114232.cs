using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Admin.Controllers
{
    public class MembersController : Controller
    {
        // Sample members data with variety
        private static List<dynamic> _sampleMembers = new List<dynamic>
        {
            new { MemberId = "KH001", RegistrationDate = DateTime.Now.AddDays(-120), FullName = "Nguyễn Văn An", Email = "nguyenvanan@gmail.com", Phone = "0912345678", Role = "Khách hàng", Status = "Đang hoạt động", TotalOrders = 15, TotalSpent = 285000000m, PointBalance = 2850, CashBalance = 5200000m },
            new { MemberId = "VP001", RegistrationDate = DateTime.Now.AddDays(-90), FullName = "Trần Thị Bình", Email = "tranthibinh@gmail.com", Phone = "0923456789", Role = "Văn phòng", Status = "Đang hoạt động", TotalOrders = 0, TotalSpent = 0m, PointBalance = 0, CashBalance = 0m },
            new { MemberId = "KH002", RegistrationDate = DateTime.Now.AddDays(-85), FullName = "Lê Minh Cường", Email = "leminhcuong@gmail.com", Phone = "0934567890", Role = "Khách hàng", Status = "Đang hoạt động", TotalOrders = 8, TotalSpent = 156000000m, PointBalance = 1560, CashBalance = 3100000m },
            new { MemberId = "KH003", RegistrationDate = DateTime.Now.AddDays(-75), FullName = "Phạm Thu Dung", Email = "phamthudung@gmail.com", Phone = "0945678901", Role = "Khách hàng", Status = "Đã khóa", TotalOrders = 3, TotalSpent = 45000000m, PointBalance = 0, CashBalance = 0m },
            new { MemberId = "VP002", RegistrationDate = DateTime.Now.AddDays(-60), FullName = "Hoàng Văn Em", Email = "hoangvanem@gmail.com", Phone = "0956789012", Role = "Văn phòng", Status = "Đang hoạt động", TotalOrders = 0, TotalSpent = 0m, PointBalance = 0, CashBalance = 0m },
            new { MemberId = "KH004", RegistrationDate = DateTime.Now.AddDays(-50), FullName = "Vũ Thị Phương", Email = "vuthiphuong@gmail.com", Phone = "0967890123", Role = "Khách hàng", Status = "Đang hoạt động", TotalOrders = 12, TotalSpent = 320000000m, PointBalance = 3200, CashBalance = 8500000m },
            new { MemberId = "KH005", RegistrationDate = DateTime.Now.AddDays(-45), FullName = "Đặng Quốc Giang", Email = "dangquocgiang@gmail.com", Phone = "0978901234", Role = "Khách hàng", Status = "Đang hoạt động", TotalOrders = 5, TotalSpent = 98000000m, PointBalance = 980, CashBalance = 1200000m },
            new { MemberId = "VP003", RegistrationDate = DateTime.Now.AddDays(-40), FullName = "Bùi Thị Hồng", Email = "buithihong@gmail.com", Phone = "0989012345", Role = "Văn phòng", Status = "Đang hoạt động", TotalOrders = 0, TotalSpent = 0m, PointBalance = 0, CashBalance = 0m },
            new { MemberId = "KH006", RegistrationDate = DateTime.Now.AddDays(-35), FullName = "Ngô Văn Ích", Email = "ngovanich@gmail.com", Phone = "0990123456", Role = "Khách hàng", Status = "Đang hoạt động", TotalOrders = 20, TotalSpent = 450000000m, PointBalance = 4500, CashBalance = 12000000m },
            new { MemberId = "KH007", RegistrationDate = DateTime.Now.AddDays(-30), FullName = "Đinh Thị Kim", Email = "dinhthikim@gmail.com", Phone = "0901234567", Role = "Khách hàng", Status = "Đang hoạt động", TotalOrders = 6, TotalSpent = 125000000m, PointBalance = 1250, CashBalance = 2500000m },
            new { MemberId = "VP004", RegistrationDate = DateTime.Now.AddDays(-25), FullName = "Trịnh Văn Long", Email = "trinhvanlong@gmail.com", Phone = "0913456789", Role = "Văn phòng", Status = "Đang hoạt động", TotalOrders = 0, TotalSpent = 0m, PointBalance = 0, CashBalance = 0m },
            new { MemberId = "KH008", RegistrationDate = DateTime.Now.AddDays(-20), FullName = "Phan Thị Mai", Email = "phanthimai@gmail.com", Phone = "0924567890", Role = "Khách hàng", Status = "Đang hoạt động", TotalOrders = 4, TotalSpent = 76000000m, PointBalance = 760, CashBalance = 900000m },
            new { MemberId = "KH009", RegistrationDate = DateTime.Now.AddDays(-15), FullName = "Lý Văn Nam", Email = "lyvannam@gmail.com", Phone = "0935678901", Role = "Khách hàng", Status = "Đã khóa", TotalOrders = 1, TotalSpent = 15000000m, PointBalance = 0, CashBalance = 0m },
            new { MemberId = "KH010", RegistrationDate = DateTime.Now.AddDays(-10), FullName = "Dương Thị Oanh", Email = "duongthioanh@gmail.com", Phone = "0946789012", Role = "Khách hàng", Status = "Đang hoạt động", TotalOrders = 9, TotalSpent = 188000000m, PointBalance = 1880, CashBalance = 4200000m },
            new { MemberId = "KH011", RegistrationDate = DateTime.Now.AddDays(-5), FullName = "Cao Văn Phúc", Email = "caovanphuc@gmail.com", Phone = "0957890123", Role = "Khách hàng", Status = "Đang hoạt động", TotalOrders = 2, TotalSpent = 52000000m, PointBalance = 520, CashBalance = 600000m },
            new { MemberId = "KH012", RegistrationDate = DateTime.Now.AddDays(-3), FullName = "Mai Thị Quỳnh", Email = "maithiquynh@gmail.com", Phone = "0968901234", Role = "Khách hàng", Status = "Đang hoạt động", TotalOrders = 1, TotalSpent = 28000000m, PointBalance = 280, CashBalance = 500000m },
            new { MemberId = "VP005", RegistrationDate = DateTime.Now.AddDays(-2), FullName = "Hồ Văn Rộng", Email = "hovanrong@gmail.com", Phone = "0979012345", Role = "Văn phòng", Status = "Đang hoạt động", TotalOrders = 0, TotalSpent = 0m, PointBalance = 0, CashBalance = 0m },
            new { MemberId = "KH013", RegistrationDate = DateTime.Now.AddDays(-1), FullName = "Tạ Thị Sương", Email = "tathisuong@gmail.com", Phone = "0980123456", Role = "Khách hàng", Status = "Đang hoạt động", TotalOrders = 0, TotalSpent = 0m, PointBalance = 0, CashBalance = 1000000m }
        };

        // GET: Members
        public ActionResult Index()
        {
            ViewBag.Title = "Danh sách thành viên";
            return View();
        }

        // GET: Member Detail
        public ActionResult Detail(string id)
        {
            ViewBag.MemberId = id;
            return View();
        }

        // GET: Edit Member
        public ActionResult Edit(string id)
        {
            ViewBag.MemberId = id;
            return View();
        }

        // GET: Create Member
        public ActionResult Create()
        {
            return View();
        }

        // AJAX: Get Members
        [HttpGet]
        public JsonResult GetMembers(string keyword = "", string role = "", string status = "", int page = 1, int pageSize = 10)
        {
            try
            {
                var members = new List<object>
                {
                    new { MemberId = "ABC", RegistrationDate = "12/09/2025 16:32", FullName = "Nguyễn Văn A", Email = "abc@gmail.com", Phone = "0123456789", Role = "Văn phòng", Status = "Đang hoạt động", Income = "0.00" },
                    new { MemberId = "DEF", RegistrationDate = "12/09/2025 16:32", FullName = "Trần Thị B", Email = "def@gmail.com", Phone = "0123456789", Role = "Văn phòng", Status = "Đang hoạt động", Income = "0.00" },
                    new { MemberId = "GHI", RegistrationDate = "12/09/2025 16:32", FullName = "Lê Văn C", Email = "ghi@gmail.com", Phone = "0123456789", Role = "Khách hàng", Status = "Đang hoạt động", Income = "0.00" },
                    new { MemberId = "JKL", RegistrationDate = "12/09/2025 16:32", FullName = "Phạm Thị D", Email = "jkl@gmail.com", Phone = "0123456789", Role = "Văn phòng", Status = "Đã khóa", Income = "0.00" },
                    new { MemberId = "MNO", RegistrationDate = "12/09/2025 16:32", FullName = "Hoàng Văn E", Email = "mno@gmail.com", Phone = "0123456789", Role = "Khách hàng", Status = "Đang hoạt động", Income = "0.00" },
                    new { MemberId = "PQR", RegistrationDate = "12/09/2025 16:32", FullName = "Vũ Thị F", Email = "pqr@gmail.com", Phone = "0123456789", Role = "Khách hàng", Status = "Đang hoạt động", Income = "0.00" },
                    new { MemberId = "STU", RegistrationDate = "12/09/2025 16:32", FullName = "Đặng Văn G", Email = "stu@gmail.com", Phone = "0123456789", Role = "Văn phòng", Status = "Đang hoạt động", Income = "0.00" },
                    new { MemberId = "VWX", RegistrationDate = "12/09/2025 16:32", FullName = "Bùi Thị H", Email = "vwx@gmail.com", Phone = "0123456789", Role = "Khách hàng", Status = "Đang hoạt động", Income = "0.00" },
                    new { MemberId = "YZ1", RegistrationDate = "12/07/2025 16:32", FullName = "Ngô Văn I", Email = "yz1@gmail.com", Phone = "0123456789", Role = "Văn phòng", Status = "Đang hoạt động", Income = "0.00" }
                };

                return Json(new { success = true, data = members, total = members.Count }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // POST: Lock Member
        [HttpPost]
        public JsonResult LockMember(string memberId)
        {
            try
            {
                // TODO: Implement lock member logic
                // 1. Update member status to "Locked"
                // 2. Log the action
                // 3. Send notification to member
                
                return Json(new { success = true, message = "Đã khóa tài khoản thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        // POST: Unlock Member
        [HttpPost]
        public JsonResult UnlockMember(string memberId)
        {
            try
            {
                // TODO: Implement unlock member logic
                // 1. Update member status to "Active"
                // 2. Log the action
                // 3. Send notification to member
                
                return Json(new { success = true, message = "Đã mở khóa tài khoản thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        // POST: Create Member
        [HttpPost]
        public JsonResult CreateMember(string fullName, string email, string phone, string role, string password)
        {
            try
            {
                // TODO: Implement create member logic
                // 1. Validate input data
                // 2. Hash password
                // 3. Create member account
                // 4. Send welcome email with credentials
                
                return Json(new { success = true, message = "Đã tạo tài khoản thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        // POST: Update Member
        [HttpPost]
        public JsonResult UpdateMember(string memberId, string fullName, string email, string phone, string role)
        {
            try
            {
                // TODO: Implement update member logic
                // 1. Validate input data
                // 2. Update member information
                // 3. Log the changes
                
                return Json(new { success = true, message = "Đã cập nhật thông tin thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        // POST: Delete Member
        [HttpPost]
        public JsonResult DeleteMember(string memberId)
        {
            try
            {
                // TODO: Implement delete member logic
                // 1. Check if member can be deleted (no active orders, etc.)
                // 2. Soft delete or hard delete based on business rules
                // 3. Log the action
                
                return Json(new { success = true, message = "Đã xóa tài khoản thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        // GET: Export Members to Excel
        [HttpGet]
        public JsonResult ExportExcel()
        {
            try
            {
                // TODO: Implement export to Excel logic
                // 1. Get all members data
                // 2. Generate Excel file
                // 3. Return file download
                
                return Json(new { success = true, message = "Xuất file Excel thành công", fileUrl = "/Downloads/Members.xlsx" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // POST: Clear Filter
        [HttpPost]
        public JsonResult ClearFilter()
        {
            return Json(new { success = true, message = "Đã xóa bộ lọc" });
        }
    }
}
