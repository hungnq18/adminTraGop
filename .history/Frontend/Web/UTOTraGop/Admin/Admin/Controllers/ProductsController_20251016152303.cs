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
                var response = await _apiService.GetProductsAsync(search, null, isActive?.ToString());
                
                if (response.Status && response.Data != null)
                {
                    var filteredProducts = response.Data.AsEnumerable();
                    
                    if (categoryId.HasValue)
                    {
                        filteredProducts = filteredProducts.Where(p => p.CategoryId == categoryId.Value);
                    }
                    
                    var totalProducts = filteredProducts.Count();
                    var pageSize = 20;
                    var totalPages = (int)Math.Ceiling((double)totalProducts / pageSize);
                    
                    var products = filteredProducts
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();
                    
                    ViewBag.Products = products;
                    ViewBag.TotalPages = totalPages;
                    ViewBag.CurrentPage = page;
                    ViewBag.Search = search;
                    ViewBag.CategoryId = categoryId;
                    ViewBag.IsActive = isActive;
                    ViewBag.TotalProducts = totalProducts;
                }
                else
                {
                    ViewBag.ErrorMessage = response.Message ?? "Không thể tải danh sách sản phẩm";
                    ViewBag.Products = new List<ProductDto>();
                    ViewBag.TotalPages = 0;
                    ViewBag.CurrentPage = 1;
                    ViewBag.TotalProducts = 0;
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Có lỗi xảy ra: " + ex.Message;
                ViewBag.Products = new List<ProductDto>();
                ViewBag.TotalPages = 0;
                ViewBag.CurrentPage = 1;
                ViewBag.TotalProducts = 0;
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
                var product = new ProductDto
                {
                    Name = productName,
                    ProductCode = productSKU,
                    Price = productPrice,
                    Description = productDescription,
                    IsActive = true
                };
                
                var response = await _apiService.CreateProductAsync(product);
                
                if (response.Status)
                {
                    return Json(new { 
                        success = true, 
                        message = "Sản phẩm đã được thêm thành công"
                    });
                }
                else
                {
                    return Json(new { 
                        success = false, 
                        message = response.Message ?? "Không thể thêm sản phẩm"
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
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
                
                if (response.Status)
                {
                    return Json(new { 
                        success = true, 
                        message = "Sản phẩm đã được xóa" 
                    });
                }
                else
                {
                    return Json(new { 
                        success = false, 
                        message = response.Message ?? "Không thể xóa sản phẩm" 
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
    }
}
