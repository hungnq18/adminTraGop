using Core;
using Core.Models.Response;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProductCategoryController : ControllerBase
    {
        // ═══════════════════════════════════════════════════════════════
        // GET ALL - Lấy tất cả danh mục
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy tất cả danh mục (flat list)
        /// </summary>
        [HttpGet("GetAll")]
        public IActionResult GetAll([FromQuery] bool? isActive = true)
        {
            try
            {
                using var db = !HttpContext.IsLocal() 
                    ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) 
                    : new DataEntities();
                    var query = db.ProductCategories.AsQueryable();

                    if (isActive.HasValue)
                    {
                        query = query.Where(c => c.IsActive == isActive.Value);
                    }

                    var categories = query
                        .OrderBy(c => c.DisplayOrder)
                        .ThenBy(c => c.Floor)
                        .ToList();

                    var categoryResponses = categories.Select(c => MapToCategoryResponse(c, db, false)).ToList();

                    var result = new ProductCategoryListResponse
                    {
                        Categories = categoryResponses,
                        TotalCount = categoryResponses.Count
                    };

                    return Ok(new DefaultResponse
                    {
                        Status = true,
                        Message = "Lấy danh sách danh mục thành công",
                        Result = result
                    });
            }
            catch (Exception ex)
            {
                return BadRequest(new DefaultResponse
                {
                    Status = false,
                    Message = $"Lỗi: {ex.Message}",
                    Result = null
                });
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET BY ID - Lấy chi tiết danh mục
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy chi tiết danh mục theo ID
        /// </summary>
        [HttpGet("GetById/{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                using var db = !HttpContext.IsLocal() 
                    ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) 
                    : new DataEntities();
                    var category = db.ProductCategories.FirstOrDefault(c => c.CategoryId == id);

                    if (category == null)
                    {
                        return NotFound(new DefaultResponse
                        {
                            Status = false,
                            Message = "Không tìm thấy danh mục",
                            Result = null
                        });
                    }

                    var response = MapToCategoryResponse(category, db, true);

                    return Ok(new DefaultResponse
                    {
                        Status = true,
                        Message = "Lấy thông tin danh mục thành công",
                        Result = response
                    });
            }
            catch (Exception ex)
            {
                return BadRequest(new DefaultResponse
                {
                    Status = false,
                    Message = $"Lỗi: {ex.Message}",
                    Result = null
                });
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET TREE - Lấy cây danh mục (hierarchical)
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy cây danh mục có cấu trúc phân cấp
        /// </summary>
        [HttpGet("GetTree")]
        public IActionResult GetTree([FromQuery] bool? isActive = true)
        {
            try
            {
                using var db = !HttpContext.IsLocal() 
                    ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) 
                    : new DataEntities();
                    var query = db.ProductCategories.AsQueryable();

                    if (isActive.HasValue)
                    {
                        query = query.Where(c => c.IsActive == isActive.Value);
                    }

                    var allCategories = query.ToList();

                    // Get root categories (Floor = 0)
                    var rootCategories = allCategories
                        .Where(c => c.Floor == 0)
                        .OrderBy(c => c.DisplayOrder)
                        .Select(c => MapToCategoryResponse(c, db, false))
                        .ToList();

                    // Build tree recursively
                    foreach (var rootCategory in rootCategories)
                    {
                        BuildCategoryTree(rootCategory, allCategories, db);
                    }

                    var result = new ProductCategoryListResponse
                    {
                        Categories = rootCategories,
                        TotalCount = allCategories.Count
                    };

                    return Ok(new DefaultResponse
                    {
                        Status = true,
                        Message = "Lấy cây danh mục thành công",
                        Result = result
                    });
            }
            catch (Exception ex)
            {
                return BadRequest(new DefaultResponse
                {
                    Status = false,
                    Message = $"Lỗi: {ex.Message}",
                    Result = null
                });
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET BY NODE - Lấy danh mục con theo Node Pattern
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy tất cả danh mục con theo CategoryNode (sử dụng Node Pattern)
        /// </summary>
        [HttpGet("GetByNode")]
        public IActionResult GetByNode(
            [FromQuery] string categoryNode,
            [FromQuery] bool includeParent = false,
            [FromQuery] bool? isActive = true)
        {
            try
            {
                if (string.IsNullOrEmpty(categoryNode))
                {
                    return BadRequest(new DefaultResponse
                    {
                        Status = false,
                        Message = "CategoryNode không được để trống",
                        Result = null
                    });
                }

                using var db = !HttpContext.IsLocal() 
                    ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) 
                    : new DataEntities();
                    // ⚡ NODE PATTERN - Lấy tất cả danh mục có CategoryNode bắt đầu bằng categoryNode
                    var query = includeParent
                        ? db.ProductCategories.Where(c => c.CategoryNode.StartsWith(categoryNode))
                        : db.ProductCategories.Where(c => c.CategoryNode.StartsWith(categoryNode) && c.CategoryNode != categoryNode);

                    if (isActive.HasValue)
                    {
                        query = query.Where(c => c.IsActive == isActive.Value);
                    }

                    var categories = query
                        .OrderBy(c => c.Floor)
                        .ThenBy(c => c.DisplayOrder)
                        .ToList();

                    var categoryResponses = categories.Select(c => MapToCategoryResponse(c, db, false)).ToList();

                    var result = new ProductCategoryListResponse
                    {
                        Categories = categoryResponses,
                        TotalCount = categoryResponses.Count
                    };

                    return Ok(new DefaultResponse
                    {
                        Status = true,
                        Message = "Lấy danh mục con thành công",
                        Result = result
                    });
            }
            catch (Exception ex)
            {
                return BadRequest(new DefaultResponse
                {
                    Status = false,
                    Message = $"Lỗi: {ex.Message}",
                    Result = null
                });
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET ROOT CATEGORIES - Lấy danh mục gốc
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy các danh mục gốc (Floor = 0)
        /// </summary>
        [HttpGet("GetRoot")]
        public IActionResult GetRoot([FromQuery] bool? isActive = true)
        {
            try
            {
                using var db = !HttpContext.IsLocal() 
                    ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) 
                    : new DataEntities();
                    var query = db.ProductCategories.Where(c => c.Floor == 0);

                    if (isActive.HasValue)
                    {
                        query = query.Where(c => c.IsActive == isActive.Value);
                    }

                    var categories = query
                        .OrderBy(c => c.DisplayOrder)
                        .ToList();

                    var categoryResponses = categories.Select(c => MapToCategoryResponse(c, db, false)).ToList();

                    var result = new ProductCategoryListResponse
                    {
                        Categories = categoryResponses,
                        TotalCount = categoryResponses.Count
                    };

                    return Ok(new DefaultResponse
                    {
                        Status = true,
                        Message = "Lấy danh mục gốc thành công",
                        Result = result
                    });
            }
            catch (Exception ex)
            {
                return BadRequest(new DefaultResponse
                {
                    Status = false,
                    Message = $"Lỗi: {ex.Message}",
                    Result = null
                });
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // HELPER METHODS
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Map entity sang response
        /// </summary>
        private ProductCategoryResponse MapToCategoryResponse(
            ProductCategories category, 
            DataEntities db, 
            bool includeChildren)
        {
            // Count products in this category and its children
            var productCount = db.Products
                .Count(p => p.CategoryNode.StartsWith(category.CategoryNode) && p.IsActive == true);

            var response = new ProductCategoryResponse
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                CategoryCode = category.CategoryCode,
                ParentCategoryId = category.ParentCategoryId,
                CategoryNode = category.CategoryNode,
                Floor = category.Floor ?? 0,
                Description = category.Description,
                Icon = category.Icon,
                DisplayOrder = category.DisplayOrder ?? 0,
                IsActive = category.IsActive ?? true,
                CreatedDate = category.CreatedDate ?? DateTime.Now,
                ProductCount = productCount
            };

            return response;
        }

        /// <summary>
        /// Build category tree recursively
        /// </summary>
        private void BuildCategoryTree(
            ProductCategoryResponse parent, 
            List<ProductCategories> allCategories,
            DataEntities db)
        {
            // Find direct children (Floor = parent.Floor + 1 và CategoryNode starts with parent.CategoryNode)
            var children = allCategories
                .Where(c => c.ParentCategoryId == parent.CategoryId)
                .OrderBy(c => c.DisplayOrder)
                .ToList();

            foreach (var child in children)
            {
                var childResponse = MapToCategoryResponse(child, db, false);
                parent.Children.Add(childResponse);

                // Recursive call for grandchildren
                BuildCategoryTree(childResponse, allCategories, db);
            }
        }
    }
}

