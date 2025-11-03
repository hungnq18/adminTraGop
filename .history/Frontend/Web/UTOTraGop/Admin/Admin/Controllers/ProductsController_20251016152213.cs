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
        public ActionResult Index(int page = 1, string search = "", int? categoryId = null, bool? isActive = null)
        {
            try
            {
                // SAMPLE DATA - Filter products based on search
                var filteredProducts = _sampleProducts.AsEnumerable();
                
                if (!string.IsNullOrEmpty(search))
                {
                    filteredProducts = filteredProducts.Where(p => 
                        p.ProductName.ToLower().Contains(search.ToLower()) ||
                        p.Category.ToLower().Contains(search.ToLower())
                    );
                }
                
                if (isActive.HasValue)
                {
                    filteredProducts = filteredProducts.Where(p => p.IsActive == isActive.Value);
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
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Có lỗi xảy ra: " + ex.Message;
                ViewBag.Products = new List<dynamic>();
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
        public ActionResult Create(HttpPostedFileBase productImage, string productName, string productSKU, decimal productPrice, string productNote, string productDescription)
        {
            try
            {
                // SAMPLE DATA - Add new product to list
                var newProduct = new
                {
                    Id = _sampleProducts.Count + 1,
                    ProductName = productName,
                    Price = productPrice,
                    Stock = 100,
                    Category = "Mới thêm",
                    ImageUrl = "/Content/images/product.png",
                    IsActive = true,
                    CreatedDate = DateTime.Now
                };
                
                _sampleProducts.Add(newProduct);
                
                return Json(new { 
                    success = true, 
                    message = "Sản phẩm đã được thêm thành công"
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
        public ActionResult Delete(int id)
        {
            try
            {
                // SAMPLE DATA - Remove product from list
                var product = _sampleProducts.FirstOrDefault(p => p.Id == id);
                if (product != null)
                {
                    _sampleProducts.Remove(product);
                    return Json(new { success = true, message = "Sản phẩm đã được xóa" });
                }
                else
                {
                    return Json(new { success = false, message = "Không tìm thấy sản phẩm" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
