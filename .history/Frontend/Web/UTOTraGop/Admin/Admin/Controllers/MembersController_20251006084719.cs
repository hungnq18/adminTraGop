using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Admin.Controllers
{
    public class MembersController : Controller
    {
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
