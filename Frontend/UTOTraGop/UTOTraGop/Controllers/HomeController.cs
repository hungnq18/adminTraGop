using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Mvc;
using UTOTraGop.Services;

namespace UTOTraGop.Controllers
{
    public class HomeController : Controller
    {
        private readonly ProductApiService _productApiService = new ProductApiService();
        private readonly BannerApiService _bannerApiService = new BannerApiService();
        private readonly CategoryApiService _categoryApiService = new CategoryApiService();

        /// <summary>
        /// Helper method to safely check dynamic API response
        /// Avoids RuntimeBinderException when using && with dynamic types
        /// </summary>
        private bool IsValidApiResponse(dynamic response)
        {
            if (response == null) return false;
            bool statusOk = response.status == true;
            bool hasResult = response.result != null;
            return statusOk && hasResult;
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Home/Index
        // ═══════════════════════════════════════════════════════════════
        public async Task<ActionResult> Index()
        {
            try
            {
                // Load banners
                var bannersTask = _bannerApiService.GetActiveAsync();
                
                // Load featured products (max 6)
                var featuredTask = _productApiService.GetFeaturedAsync(6);
                
                // Load hot products (max 6)
                var hotTask = _productApiService.GetHotAsync(6);
                
                // Load new products (max 6)
                var newTask = _productApiService.GetNewAsync(6);
                
                // Load categories
                var categoriesTask = _categoryApiService.GetRootAsync();

                // Wait for all tasks
                await Task.WhenAll(bannersTask, featuredTask, hotTask, newTask, categoriesTask);

                // Set ViewBag data with null-safe access for dynamic types
                var bannersResponse = await bannersTask;
                if (IsValidApiResponse(bannersResponse))
                {
                    try
                    {
                        ViewBag.Banners = bannersResponse.result.banners ?? new List<dynamic>();
                    }
                    catch
                    {
                        ViewBag.Banners = new List<dynamic>();
                    }
                }
                else
                {
                    ViewBag.Banners = new List<dynamic>();
                }

                var featuredResponse = await featuredTask;
                if (IsValidApiResponse(featuredResponse))
                {
                    try
                    {
                        ViewBag.FeaturedProducts = featuredResponse.result.products ?? new List<dynamic>();
                    }
                    catch
                    {
                        ViewBag.FeaturedProducts = new List<dynamic>();
                    }
                }
                else
                {
                    ViewBag.FeaturedProducts = new List<dynamic>();
                }

                var hotResponse = await hotTask;
                if (IsValidApiResponse(hotResponse))
                {
                    try
                    {
                        ViewBag.HotProducts = hotResponse.result.products ?? new List<dynamic>();
                    }
                    catch
                    {
                        ViewBag.HotProducts = new List<dynamic>();
                    }
                }
                else
                {
                    ViewBag.HotProducts = new List<dynamic>();
                }

                var newResponse = await newTask;
                if (IsValidApiResponse(newResponse))
                {
                    try
                    {
                        ViewBag.NewProducts = newResponse.result.products ?? new List<dynamic>();
                    }
                    catch
                    {
                        ViewBag.NewProducts = new List<dynamic>();
                    }
                }
                else
                {
                    ViewBag.NewProducts = new List<dynamic>();
                }

                var categoriesResponse = await categoriesTask;
                if (IsValidApiResponse(categoriesResponse))
                {
                    try
                    {
                        ViewBag.Categories = categoriesResponse.result.categories ?? new List<dynamic>();
                    }
                    catch
                    {
                        ViewBag.Categories = new List<dynamic>();
                    }
                }
                else
                {
                    ViewBag.Categories = new List<dynamic>();
                }
            }
            catch (Exception ex)
            {
                // Log error but don't break the page
                ViewBag.ErrorMessage = $"Một số dữ liệu không thể tải: {ex.Message}";
                
                // Set empty collections to prevent view errors
                ViewBag.Banners = ViewBag.Banners ?? new List<dynamic>();
                ViewBag.FeaturedProducts = ViewBag.FeaturedProducts ?? new List<dynamic>();
                ViewBag.HotProducts = ViewBag.HotProducts ?? new List<dynamic>();
                ViewBag.NewProducts = ViewBag.NewProducts ?? new List<dynamic>();
                ViewBag.Categories = ViewBag.Categories ?? new List<dynamic>();
            }

            return View();
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Home/About
        // ═══════════════════════════════════════════════════════════════
        public ActionResult About()
        {
            ViewBag.Title = "Giới thiệu";
            ViewBag.Message = "Về chúng tôi";
            return View();
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Home/Contact
        // ═══════════════════════════════════════════════════════════════
        public ActionResult Contact()
        {
            ViewBag.Title = "Liên hệ";
            ViewBag.Message = "Thông tin liên hệ";
            return View();
        }

        // ═══════════════════════════════════════════════════════════════
        // POST: Home/Contact
        // ═══════════════════════════════════════════════════════════════
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Contact(string name, string email, string phone, string message)
        {
            try
            {
                // TODO: Send contact email or save to database
                TempData["SuccessMessage"] = "Cảm ơn bạn đã liên hệ! Chúng tôi sẽ phản hồi sớm nhất có thể.";
                return RedirectToAction("Contact");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Lỗi: {ex.Message}";
                return View();
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Home/Policy
        // ═══════════════════════════════════════════════════════════════
        public ActionResult Policy()
        {
            ViewBag.Title = "Chính sách";
            return View();
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Home/Terms
        // ═══════════════════════════════════════════════════════════════
        public ActionResult Terms()
        {
            ViewBag.Title = "Điều khoản sử dụng";
            return View();
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Home/Privacy
        // ═══════════════════════════════════════════════════════════════
        public ActionResult Privacy()
        {
            ViewBag.Title = "Chính sách bảo mật";
            return View();
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Home/FAQ
        // ═══════════════════════════════════════════════════════════════
        public ActionResult FAQ()
        {
            ViewBag.Title = "Câu hỏi thường gặp";
            return View();
        }
    }
}