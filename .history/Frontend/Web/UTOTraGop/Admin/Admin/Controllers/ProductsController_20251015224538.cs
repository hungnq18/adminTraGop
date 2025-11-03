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
    public class ProductsController : Controller
    {
        private readonly AdminApiService _apiService;

        public ProductsController()
        {
            _apiService = new AdminApiService();
        }
                // GET: Products
        public async Task<ActionResult> Index(int page = 1, string search = "", int? categoryId = null, bool? isActive = null)
        {
            try
            {
                var response = await _apiService.GetProductsAsync(page, 20, search, categoryId, isActive);
                
                if (response.Status && response.Data != null)
                {
                    ViewBag.Products = response.Data.Products;
                    ViewBag.TotalPages = response.Data.TotalPages;
                    ViewBag.CurrentPage = page;
                    ViewBag.Search = search;
                    ViewBag.CategoryId = categoryId;
                    ViewBag.IsActive = isActive;
                }
                else
                {
                    ViewBag.ErrorMessage = response.Message ?? "Không thể tải danh sách sản phẩm";
                    ViewBag.Products = new List<ProductDto>();
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Có lỗi xảy ra: " + ex.Message;
                ViewBag.Products = new List<ProductDto>();
            }
            
            ViewBag.Title = "Danh sách sản phẩm";
            return View();
        }

        // GET: Products/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(HttpPostedFileBase productImage, string productName, string productSKU, decimal productPrice, string productNote, string productDescription)
        {
            try
            {
                // TODO: Handle image upload to storage first
                string imageUrl = ""; // Upload productImage and get URL
                
                var product = new ProductCreateDto
                {
                    ProductName = productName,
                    Description = productDescription,
                    Price = productPrice,
                    OriginalPrice = productPrice,
                    Stock = 100, // Default stock
                    CategoryId = 1, // TODO: Get from form
                    ImageUrl = imageUrl,
                    IsActive = true,
                    IsHot = false
                };
                
                var response = await _apiService.CreateProductAsync(product);
                
                return Json(new { 
                    success = response.Status, 
                    message = response.Message ?? (response.Status ? "Sản phẩm đã được thêm thành công" : "Không thể tạo sản phẩm")
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: Products/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Implement product edit logic
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // POST: Products/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var response = await _apiService.DeleteProductAsync(id);
                
                return Json(new { 
                    success = response.Status, 
                    message = response.Message ?? (response.Status ? "Sản phẩm đã được xóa" : "Không thể xóa sản phẩm")
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
