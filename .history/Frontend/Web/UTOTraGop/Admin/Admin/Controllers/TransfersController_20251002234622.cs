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

        // AJAX: Get transfers list
        public JsonResult GetTransfers(string keyword = "", string fromDate = "", string toDate = "", string type = "")
        {
            // TODO: Implement actual data retrieval from database
            var transfers = new List<object>
            {
                new { 
                    Time = "10-09-2025 16:26",
                    Sender = "LEHUONGVP",
                    Receiver = "LEHUONGVP",
                    TransactionCode = "CT37848402",
                    Amount = "40,000",
                    Type = "Admin chuyển",
                    Wallet = "Ví tiêu dùng",
                    Note = "Nhận viện"
                },
                new { 
                    Time = "10-09-2025 16:04",
                    Sender = "NGUYENNGOCVP",
                    Receiver = "NGUYENNGOCVP",
                    TransactionCode = "CT94109076",
                    Amount = "880,000",
                    Type = "Admin chuyển",
                    Wallet = "Ví tiêu dùng",
                    Note = "Nhận viện"
                },
                new { 
                    Time = "10-09-2025 15:33",
                    Sender = "BONHAU64",
                    Receiver = "BONHAU64",
                    TransactionCode = "CT50246814",
                    Amount = "565,000",
                    Type = "Admin chuyển",
                    Wallet = "Ví tiêu dùng",
                    Note = "Nhận viện"
                },
                new { 
                    Time = "09-09-2025 12:18",
                    Sender = "NGUYENNGOCVP",
                    Receiver = "NGUYENNGOCVP",
                    TransactionCode = "CT58371603",
                    Amount = "900,000",
                    Type = "Admin chuyển",
                    Wallet = "Ví tiêu dùng",
                    Note = "Nhận viện"
                },
                new { 
                    Time = "08-09-2025 09:42",
                    Sender = "HUONGQUEEN",
                    Receiver = "HUONGQUEEN",
                    TransactionCode = "CT11932467",
                    Amount = "80,000,000",
                    Type = "Admin chuyển",
                    Wallet = "Ví tiêu dùng",
                    Note = "Nhận viện"
                },
                new { 
                    Time = "05-09-2025 22:47",
                    Sender = "PHUONGTHAO",
                    Receiver = "PHUONGTHAO",
                    TransactionCode = "CT85583215",
                    Amount = "190,000",
                    Type = "Admin chuyển",
                    Wallet = "Ví tiêu dùng",
                    Note = "Nhận viện"
                },
                new { 
                    Time = "05-09-2025 22:25",
                    Sender = "PHUONGTHAO",
                    Receiver = "PHUONGTHAO",
                    TransactionCode = "CT30002131",
                    Amount = "490,000",
                    Type = "Admin chuyển",
                    Wallet = "Ví tiêu dùng",
                    Note = "Nhận viện"
                },
                new { 
                    Time = "05-09-2025 20:33",
                    Sender = "NGUYENNGOCVP",
                    Receiver = "NGUYENNGOCVP",
                    TransactionCode = "CT74893063",
                    Amount = "910,000",
                    Type = "Admin chuyển",
                    Wallet = "Ví tiêu dùng",
                    Note = "Nhận viện"
                },
                new { 
                    Time = "05-09-2025 15:43",
                    Sender = "LYVANNGBIA",
                    Receiver = "LYVANNGBIA",
                    TransactionCode = "CT20201522",
                    Amount = "1,755,000",
                    Type = "Admin chuyển",
                    Wallet = "Ví tiêu dùng",
                    Note = "Nhận viện"
                },
                new { 
                    Time = "05-09-2025 10:50",
                    Sender = "DINHCHI",
                    Receiver = "DINHCHI",
                    TransactionCode = "CT96378039",
                    Amount = "4,410,000",
                    Type = "Admin chuyển",
                    Wallet = "Ví tiêu dùng",
                    Note = "Nhận viện"
                },
                new { 
                    Time = "05-09-2025 10:50",
                    Sender = "NGUYENDOAN",
                    Receiver = "NGUYENDOAN",
                    TransactionCode = "CT96776363",
                    Amount = "4,410,000",
                    Type = "Admin chuyển",
                    Wallet = "Ví tiêu dùng",
                    Note = "Nhận viện"
                },
                new { 
                    Time = "05-09-2025 10:49",
                    Sender = "NGUYENNGAI",
                    Receiver = "NGUYENNGAI",
                    TransactionCode = "CT87179261",
                    Amount = "4,410,000",
                    Type = "Admin chuyển",
                    Wallet = "Ví tiêu dùng",
                    Note = "Nhận viện"
                },
                new { 
                    Time = "05-09-2025 10:46",
                    Sender = "KHUONGBN68",
                    Receiver = "KHUONGBN68",
                    TransactionCode = "CT62229351",
                    Amount = "378,000",
                    Type = "Admin chuyển",
                    Wallet = "Ví tiêu dùng",
                    Note = "Nhận viện"
                },
                new { 
                    Time = "05-09-2025 09:53",
                    Sender = "NGUYENMO",
                    Receiver = "NGUYENMO",
                    TransactionCode = "CT26466904",
                    Amount = "10,000",
                    Type = "Admin chuyển",
                    Wallet = "Ví tiêu dùng",
                    Note = "Nhận viện"
                }
            };

            return Json(new { success = true, data = transfers }, JsonRequestBehavior.AllowGet);
        }

        // AJAX: Clear filters
        public JsonResult ClearFilter()
        {
            return Json(new { success = true }, JsonRequestBehavior.AllowGet);
        }

        // AJAX: Confirm transfer
        public JsonResult ConfirmTransfer(string id)
        {
            // TODO: Implement actual transfer confirmation logic
            return Json(new { success = true, message = "Xác nhận chuyển tiền thành công" }, JsonRequestBehavior.AllowGet);
        }

        // View transfer details
        public ActionResult Details(string id)
        {
            // TODO: Implement transfer details view
            return View();
        }
    }
}
