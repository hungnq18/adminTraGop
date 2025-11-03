using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
// using Admin.Services;
// using Admin.Models.DTOs;

namespace Admin.Controllers
{
    public class StatisticsController : Controller
    {
        // private readonly AdminApiService _apiService;

        public StatisticsController()
        {
            // _apiService = new AdminApiService();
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
        public async Task<JsonResult> GetOrderData(DateTime fromDate, DateTime toDate)
        {
            try
            {
                var response = await _apiService.GetOrderStatsAsync(fromDate, toDate);
                
                if (response.Status && response.Data != null)
                {
                    var orderData = new
                    {
                        totalSales = response.Data.TotalOrderValue,
                        totalOrders = response.Data.TotalOrders,
                        pendingOrders = response.Data.PendingOrders,
                        processingOrders = response.Data.ProcessingOrders,
                        completedOrders = response.Data.CompletedOrders,
                        cancelledOrders = response.Data.CancelledOrders,
                        averageOrderValue = response.Data.AverageOrderValue,
                        dailyOrderCount = response.Data.DailyOrderCount,
                        dailyLabels = response.Data.DailyLabels
                    };
                    
                    return Json(new { 
                        success = true, 
                        data = orderData 
                    });
                }
                else
                {
                    return Json(new { 
                        success = false, 
                        message = response.Message ?? "Không thể lấy dữ liệu đơn hàng" 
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