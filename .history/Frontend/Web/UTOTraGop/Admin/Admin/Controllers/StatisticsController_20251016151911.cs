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
    public class StatisticsController : Controller
    {
        private readonly AdminApiService _apiService;

        public StatisticsController()
        {
            _apiService = new AdminApiService();
        }
        // GET: Statistics
        public ActionResult Index()
        {
            ViewBag.Title = "Thống kê tài chính";
            return View();
        }

        // GET: Statistics/Financial
        public ActionResult Financial()
        {
            ViewBag.Title = "Thống kê tài chính";
            return View();
        }

        // GET: Statistics/Orders
        public ActionResult Orders()
        {
            ViewBag.Title = "Thống kê đơn hàng";
            return View();
        }

        // POST: Statistics/GetFinancialData
        [HttpPost]
        public async Task<JsonResult> GetFinancialData(DateTime fromDate, DateTime toDate)
        {
            try
            {
                var response = await _apiService.GetFinancialDataAsync(fromDate, toDate);
                
                if (response.Status && response.Data != null)
                {
                    var financialData = new
                    {
                        totalDeposit = response.Data.TotalDeposit,
                        totalWithdraw = response.Data.TotalWithdraw,
                        pendingWithdraw = response.Data.PendingWithdraw,
                        totalTransfer = response.Data.TotalTransfer,
                        netProfit = response.Data.NetProfit,
                        dailyRevenue = response.Data.DailyRevenue,
                        dailyLabels = response.Data.DailyLabels
                    };
                    
                    return Json(new { 
                        success = true, 
                        data = financialData 
                    });
                }
                else
                {
                    return Json(new { 
                        success = false, 
                        message = response.Message ?? "Không thể lấy dữ liệu tài chính" 
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = "Có lỗi xảy ra: " + ex.Message 
                });
            }
        }

        // POST: Statistics/GetOrderData
        [HttpPost]
        public JsonResult GetOrderData(DateTime fromDate, DateTime toDate)
        {
            try
            {
                // SAMPLE DATA - Replace with API call later
                var random = new Random();
                var days = (toDate - fromDate).Days + 1;
                var dailyOrderCount = new List<int>();
                var dailyLabels = new List<string>();
                
                for (int i = 0; i < days; i++)
                {
                    var date = fromDate.AddDays(i);
                    dailyOrderCount.Add(random.Next(10, 50));
                    dailyLabels.Add(date.ToString("dd/MM"));
                }

                var orderData = new
                {
                    totalSales = 285000000m,
                    totalOrders = 156,
                    pendingOrders = 12,
                    processingOrders = 25,
                    completedOrders = 98,
                    cancelledOrders = 21,
                    averageOrderValue = 1826923m,
                    dailyOrderCount = dailyOrderCount,
                    dailyLabels = dailyLabels
                };
                
                return Json(new { 
                    success = true, 
                    data = orderData 
                });
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = "Có lỗi xảy ra: " + ex.Message 
                });
            }
        }

        // POST: Statistics/ExportReport
        [HttpPost]
        public ActionResult ExportReport(DateTime fromDate, DateTime toDate, string reportType)
        {
            try
            {
                // TODO: Implement report export functionality
                // This would generate Excel/PDF reports based on the date range and report type
                
                return Json(new { 
                    success = true, 
                    message = "Báo cáo đã được xuất thành công",
                    downloadUrl = "/Statistics/DownloadReport?id=report123"
                });
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = "Có lỗi xảy ra khi xuất báo cáo: " + ex.Message 
                });
            }
        }
    }
}