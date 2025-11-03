using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Admin.Controllers
{
    [Authorize]
    public class AdminInfoController : Controller
    {
        // GET: AdminInfo
        public ActionResult Index()
        {
            ViewBag.Title = "Thông tin quản trị";
            return View();
        }

        // GET: AdminInfo/Profile
        public ActionResult Profile()
        {
            ViewBag.Title = "Thông tin cá nhân";
            return View();
        }

        // GET: AdminInfo/Settings
        public ActionResult Settings()
        {
            ViewBag.Title = "Cài đặt hệ thống";
            return View();
        }

        // GET: AdminInfo/ActivityLog
        public ActionResult ActivityLog()
        {
            ViewBag.Title = "Nhật ký hoạt động";
            return View();
        }
    }
}
