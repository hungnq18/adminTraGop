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
    public class ProductsController : Controller
    {
        // private readonly AdminApiService _apiService;
        
        // Sample data storage
        private static List<dynamic> _sampleProducts = new List<dynamic>
        {
            new { Id = 1, ProductName = "iPhone 15 Pro Max", Price = 29990000m, Stock = 25, Category = "Điện thoại", ImageUrl = "/Content/images/product.png", IsActive = true, CreatedDate = DateTime.Now.AddDays(-30) },
            new { Id = 2, ProductName = "Samsung Galaxy S24 Ultra", Price = 27990000m, Stock = 18, Category = "Điện thoại", ImageUrl = "/Content/images/product.png", IsActive = true, CreatedDate = DateTime.Now.AddDays(-25) },
            new { Id = 3, ProductName = "MacBook Pro 16 inch M3", Price = 65990000m, Stock = 10, Category = "Laptop", ImageUrl = "/Content/images/product.png", IsActive = true, CreatedDate = DateTime.Now.AddDays(-20) },
            new { Id = 4, ProductName = "iPad Air 11 inch", Price = 17990000m, Stock = 30, Category = "Máy tính bảng", ImageUrl = "/Content/images/product.png", IsActive = true, CreatedDate = DateTime.Now.AddDays(-15) },
            new { Id = 5, ProductName = "AirPods Pro Gen 2", Price = 5990000m, Stock = 50, Category = "Phụ kiện", ImageUrl = "/Content/images/product.png", IsActive = true, CreatedDate = DateTime.Now.AddDays(-10) },
            new { Id = 6, ProductName = "Apple Watch Series 9", Price = 10990000m, Stock = 20, Category = "Đồng hồ thông minh", ImageUrl = "/Content/images/product.png", IsActive = true, CreatedDate = DateTime.Now.AddDays(-5) },
            new { Id = 7, ProductName = "Sony WH-1000XM5", Price = 8990000m, Stock = 15, Category = "Tai nghe", ImageUrl = "/Content/images/product.png", IsActive = false, CreatedDate = DateTime.Now.AddDays(-3) },
            new { Id = 8, ProductName = "Dell XPS 15", Price = 45990000m, Stock = 8, Category = "Laptop", ImageUrl = "/Content/images/product.png", IsActive = true, CreatedDate = DateTime.Now.AddDays(-2) }
        };

        public ProductsController()
        {
            // _apiService = new AdminApiService();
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
