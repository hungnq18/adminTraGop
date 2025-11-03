using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using UTOTraGop.Services;

namespace UTOTraGop.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductApiService _productApiService = new ProductApiService();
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
        // GET: Product/Index - Danh sách sản phẩm theo loại
        // ═══════════════════════════════════════════════════════════════
        public async Task<ActionResult> Index(string type = "tragop", string categoryNode = null, int page = 1, string sortBy = null)
        {
            ViewBag.ProductType = type.ToLower();
            ViewBag.CurrentPage = page;
            ViewBag.SortBy = sortBy;
            
            // Set page metadata
            switch (type.ToLower())
            {
                case "tragop":
                    ViewBag.Title = "Sản phẩm trả góp";
                    ViewBag.PageDescription = "Khám phá các sản phẩm trả góp với lãi suất 0%";
                    break;
                case "doidiem":
                    ViewBag.Title = "Sản phẩm đổi điểm";
                    ViewBag.PageDescription = "Đổi điểm tích lũy lấy sản phẩm miễn phí";
                    break;
                default:
                    ViewBag.Title = "Sản phẩm trả góp";
                    ViewBag.PageDescription = "Khám phá các sản phẩm trả góp với lãi suất 0%";
                    ViewBag.ProductType = "tragop";
                    break;
            }

            try
            {
                // Get products from API based on type
                dynamic response;

                if (!string.IsNullOrEmpty(categoryNode))
                {
                    // Get by category
                    response = await _productApiService.GetByCategoryAsync(categoryNode, page, 20);
                    ViewBag.CategoryNode = categoryNode;
                }
                else
                {
                    // Get by type
                    switch (type.ToLower())
                    {
                        case "tragop":
                            response = await _productApiService.GetInstallmentAsync(page, 20);
                            break;
                        case "doidiem":
                            response = await _productApiService.GetPointsExchangeAsync(page, 20);
                            break;
                        default:
                            response = await _productApiService.GetAllAsync(page, 20, sortBy);
                            break;
                    }
                }

                if (IsValidApiResponse(response))
                {
                    try
                    {
                        // Extract products array from nested result object
                        ViewBag.Products = response.result.products ?? new System.Collections.Generic.List<dynamic>();
                        ViewBag.TotalProducts = response.result.totalCount ?? 0;
                        ViewBag.CurrentPage = response.result.page ?? page;
                        ViewBag.TotalPages = response.result.totalPages ?? 0;
                    }
                    catch
                    {
                        ViewBag.Products = new System.Collections.Generic.List<dynamic>();
                        ViewBag.TotalProducts = 0;
                    }
                }
                else
                {
                    ViewBag.Products = new System.Collections.Generic.List<dynamic>();
                    ViewBag.ErrorMessage = response?.message ?? "Không thể tải danh sách sản phẩm";
                }

                // Get categories for filter
                var categoriesResponse = await _categoryApiService.GetTreeAsync();
                if (IsValidApiResponse(categoriesResponse))
                {
                    try
                    {
                        ViewBag.Categories = categoriesResponse.result.categories ?? new System.Collections.Generic.List<dynamic>();
                    }
                    catch
                    {
                        ViewBag.Categories = new System.Collections.Generic.List<dynamic>();
                    }
                }
                else
                {
                    ViewBag.Categories = new System.Collections.Generic.List<dynamic>();
                }
            }
            catch (Exception ex)
            {
                ViewBag.Products = new System.Collections.Generic.List<dynamic>();
                ViewBag.ErrorMessage = $"Lỗi: {ex.Message}";
            }
            
            return View();
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Product/Details - Chi tiết sản phẩm
        // ═══════════════════════════════════════════════════════════════
        public async Task<ActionResult> Details(int id, string type = "tragop")
        {
            ViewBag.ProductType = type.ToLower();
            ViewBag.ProductId = id;
            
            switch (type.ToLower())
            {
                case "tragop":
                    ViewBag.Title = "Chi tiết sản phẩm trả góp";
                    break;
                case "doidiem":
                    ViewBag.Title = "Chi tiết sản phẩm đổi điểm";
                    break;
                default:
                    ViewBag.Title = "Chi tiết sản phẩm";
                    ViewBag.ProductType = "tragop";
                    break;
            }

            try
            {
                // Get product details from API
                var response = await _productApiService.GetByIdAsync(id);

                if (IsValidApiResponse(response))
                {
                    ViewBag.Product = response.result;
                    // Use camelCase to match Backend API
                    ViewBag.Title = response.result.productName ?? "Chi tiết sản phẩm";

                    // Calculate installment options for "tragop" type
                    // Backend: isInstallment (not AllowInstallment)
                    bool isInstallment = response.result.isInstallment == true;
                    if (type.ToLower() == "tragop" && isInstallment)
                    {
                        try
                        {
                            var installmentResponse = await _productApiService.CalculateProductInstallmentAsync(id);
                            if (IsValidApiResponse(installmentResponse))
                            {
                                ViewBag.InstallmentOptions = installmentResponse.result;
                            }
                        }
                        catch
                        {
                            // Không có installment options không sao, vẫn hiển thị trang
                            ViewBag.InstallmentOptions = null;
                        }
                    }

                    // Get related products (same category)
                    // Backend uses categoryNode (string) for category filtering
                    string categoryNode = response.result.categoryNode;
                    if (!string.IsNullOrEmpty(categoryNode))
                    {
                        var relatedResponse = await _productApiService.GetByCategoryAsync(
                            categoryNode, 1, 8);
                        
                        if (IsValidApiResponse(relatedResponse))
                        {
                            try
                            {
                                // Extract products array from nested result
                                var allProducts = relatedResponse.result.products as IEnumerable<dynamic>;
                                if (allProducts != null)
                                {
                                    var filteredProducts = new List<dynamic>();
                                    foreach (var p in allProducts)
                                    {
                                        // Use camelCase - Backend: productId
                                        int pId = p.productId ?? 0;
                                        if (pId != id && filteredProducts.Count < 4)
                                        {
                                            filteredProducts.Add(p);
                                        }
                                    }
                                    ViewBag.RelatedProducts = filteredProducts;
                                }
                            }
                            catch
                            {
                                ViewBag.RelatedProducts = new List<dynamic>();
                            }
                        }
                        else
                        {
                            ViewBag.RelatedProducts = new List<dynamic>();
                        }
                    }
                }
                else
                {
                    ViewBag.ErrorMessage = response?.message ?? "Không tìm thấy sản phẩm";
                    return View("Error");
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Lỗi: {ex.Message}";
                return View("Error");
            }
            
            return View();
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Product/Search - Tìm kiếm sản phẩm
        // ═══════════════════════════════════════════════════════════════
        public async Task<ActionResult> Search(string keyword, int page = 1)
        {
            ViewBag.Title = "Tìm kiếm sản phẩm";
            ViewBag.Keyword = keyword;
            ViewBag.CurrentPage = page;

            if (string.IsNullOrWhiteSpace(keyword))
            {
                ViewBag.Products = new System.Collections.Generic.List<dynamic>();
                ViewBag.Message = "Vui lòng nhập từ khóa tìm kiếm";
                return View();
            }

            try
            {
                var response = await _productApiService.SearchAsync(keyword, page, 20);

                if (IsValidApiResponse(response))
                {
                    try
                    {
                        // Extract products array from nested result
                        ViewBag.Products = response.result.products ?? new System.Collections.Generic.List<dynamic>();
                        ViewBag.TotalResults = response.result.totalCount ?? 0;
                        
                        var productsList = response.result.products as System.Collections.IEnumerable;
                        if (productsList != null && !productsList.Cast<object>().Any())
                        {
                            ViewBag.Message = $"Không tìm thấy sản phẩm nào với từ khóa '{keyword}'";
                        }
                    }
                    catch
                    {
                        ViewBag.Products = new System.Collections.Generic.List<dynamic>();
                        ViewBag.TotalResults = 0;
                    }
                }
                else
                {
                    ViewBag.Products = new System.Collections.Generic.List<dynamic>();
                    ViewBag.ErrorMessage = response?.message ?? "Không thể thực hiện tìm kiếm";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Products = new System.Collections.Generic.List<dynamic>();
                ViewBag.ErrorMessage = $"Lỗi: {ex.Message}";
            }
            
            return View();
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Product/Featured - Sản phẩm nổi bật
        // ═══════════════════════════════════════════════════════════════
        public async Task<ActionResult> Featured(int limit = 12)
        {
            ViewBag.Title = "Sản phẩm nổi bật";
            ViewBag.PageDescription = "Những sản phẩm được yêu thích nhất";

            try
            {
                var response = await _productApiService.GetFeaturedAsync(limit);

                if (IsValidApiResponse(response))
                {
                    ViewBag.Products = response.result;
                }
                else
                {
                    ViewBag.Products = new System.Collections.Generic.List<dynamic>();
                    ViewBag.ErrorMessage = response?.Message ?? "Không thể tải sản phẩm nổi bật";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Products = new System.Collections.Generic.List<dynamic>();
                ViewBag.ErrorMessage = $"Lỗi: {ex.Message}";
            }

            return View("Index");
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Product/Hot - Sản phẩm hot
        // ═══════════════════════════════════════════════════════════════
        public async Task<ActionResult> Hot(int limit = 12)
        {
            ViewBag.Title = "Sản phẩm hot";
            ViewBag.PageDescription = "Sản phẩm bán chạy nhất";

            try
            {
                var response = await _productApiService.GetHotAsync(limit);

                if (IsValidApiResponse(response))
                {
                    ViewBag.Products = response.result;
                }
                else
                {
                    ViewBag.Products = new System.Collections.Generic.List<dynamic>();
                    ViewBag.ErrorMessage = response?.Message ?? "Không thể tải sản phẩm hot";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Products = new System.Collections.Generic.List<dynamic>();
                ViewBag.ErrorMessage = $"Lỗi: {ex.Message}";
            }

            return View("Index");
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Product/New - Sản phẩm mới
        // ═══════════════════════════════════════════════════════════════
        public async Task<ActionResult> New(int limit = 12)
        {
            ViewBag.Title = "Sản phẩm mới";
            ViewBag.PageDescription = "Sản phẩm mới ra mắt";

            try
            {
                var response = await _productApiService.GetNewAsync(limit);

                if (IsValidApiResponse(response))
                {
                    ViewBag.Products = response.result;
                }
                else
                {
                    ViewBag.Products = new System.Collections.Generic.List<dynamic>();
                    ViewBag.ErrorMessage = response?.Message ?? "Không thể tải sản phẩm mới";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Products = new System.Collections.Generic.List<dynamic>();
                ViewBag.ErrorMessage = $"Lỗi: {ex.Message}";
            }

            return View("Index");
        }

        // ═══════════════════════════════════════════════════════════════
        // GET: Product/Category/{node} - Sản phẩm theo danh mục
        // ═══════════════════════════════════════════════════════════════
        public async Task<ActionResult> Category(string node, int page = 1)
        {
            try
            {
                // Get category info by node
                var categoryResponse = await _categoryApiService.GetByNodeAsync(node);
                if (categoryResponse != null && categoryResponse.Status && categoryResponse.Result != null)
                {
                    ViewBag.Title = categoryResponse.Result.CategoryName;
                    ViewBag.CategoryName = categoryResponse.Result.CategoryName;
                    ViewBag.CategoryNode = node;
                }
                else
                {
                    ViewBag.Title = "Danh mục sản phẩm";
                }

                return await Index("tragop", node, page);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Lỗi: {ex.Message}";
                return View("Error");
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // Backward compatibility redirects
        // ═══════════════════════════════════════════════════════════════
        public ActionResult DoiDiem()
        {
            return RedirectToAction("Index", new { type = "doidiem" });
        }

        // ═══════════════════════════════════════════════════════════════
        // AJAX: Quick View Product (for modal)
        // ═══════════════════════════════════════════════════════════════
        [HttpGet]
        public async Task<JsonResult> QuickView(int id)
        {
            var file = Request.Files[0];

            try
            {
                var response = await _productApiService.GetByIdAsync(id);

                if (IsValidApiResponse(response))
                {
                    return Json(new
                    {
                        success = true,
                        product = response.result
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new
                    {
                        success = false,
                        message = response?.Message ?? "Không tìm thấy sản phẩm"
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Lỗi: {ex.Message}"
                }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}