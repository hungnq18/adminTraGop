using Core;
using Core.Models.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        // ═══════════════════════════════════════════════════════════════
        // GET ALL PRODUCTS - Lấy tất cả sản phẩm với pagination
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy danh sách sản phẩm với phân trang và lọc
        /// </summary>
        /// <param name="page">Trang (mặc định 1)</param>
        /// <param name="pageSize">Số sản phẩm/trang (mặc định 12)</param>
        /// <param name="sortBy">Sắp xếp theo: price, name, date, view (mặc định date)</param>
        /// <param name="sortOrder">ASC hoặc DESC (mặc định DESC)</param>
        /// <param name="isActive">Lọc theo trạng thái (mặc định true)</param>
        [HttpGet("GetAll")]
        public IActionResult GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 12,
            [FromQuery] string sortBy = "date",
            [FromQuery] string sortOrder = "DESC",
            [FromQuery] bool? isActive = true)
        {
            try
            {
                using var db = !HttpContext.IsLocal() 
                    ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) 
                    : new DataEntities();
                    // Base query
                    var query = db.Products.AsQueryable();

                    // Filter by active status
                    if (isActive.HasValue)
                    {
                        query = query.Where(p => p.IsActive == isActive.Value);
                    }

                    // Sorting
                    query = sortBy.ToLower() switch
                    {
                        "price" => sortOrder.ToUpper() == "ASC"
                            ? query.OrderBy(p => p.SalePrice ?? p.Price)
                            : query.OrderByDescending(p => p.SalePrice ?? p.Price),
                        "name" => sortOrder.ToUpper() == "ASC"
                            ? query.OrderBy(p => p.ProductName)
                            : query.OrderByDescending(p => p.ProductName),
                        "view" => sortOrder.ToUpper() == "ASC"
                            ? query.OrderBy(p => p.ViewCount ?? 0)
                            : query.OrderByDescending(p => p.ViewCount ?? 0),
                        _ => sortOrder.ToUpper() == "ASC"
                            ? query.OrderBy(p => p.CreatedDate)
                            : query.OrderByDescending(p => p.CreatedDate)
                    };

                    // Get total count
                    var totalCount = query.Count();

                    // Calculate total pages
                    var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                    // Pagination
                    var products = query
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();

                    // Map to response
                    var productResponses = products.Select(p => MapToProductResponse(p, db)).ToList();

                    var result = new ProductListResponse
                    {
                        Products = productResponses,
                        TotalCount = totalCount,
                        Page = page,
                        PageSize = pageSize,
                        TotalPages = totalPages,
                        SortBy = sortBy,
                        SortOrder = sortOrder
                    };

                    return Ok(new DefaultResponse
                    {
                        Status = true,
                        Message = "Lấy danh sách sản phẩm thành công",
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
        // GET BY ID - Lấy chi tiết 1 sản phẩm
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy chi tiết sản phẩm theo ID
        /// </summary>
        [HttpGet("GetById/{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                using var db = !HttpContext.IsLocal() 
                    ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) 
                    : new DataEntities();
                    var product = db.Products.FirstOrDefault(p => p.ProductId == id);

                    if (product == null)
                    {
                        return NotFound(new DefaultResponse
                        {
                            Status = false,
                            Message = "Không tìm thấy sản phẩm",
                            Result = null
                        });
                    }

                    var response = MapToProductResponse(product, db);

                    return Ok(new DefaultResponse
                    {
                        Status = true,
                        Message = "Lấy thông tin sản phẩm thành công",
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
        // GET BY CATEGORY - Lấy sản phẩm theo danh mục (NODE PATTERN)
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy sản phẩm theo danh mục (bao gồm cả danh mục con)
        /// </summary>
        /// <param name="categoryNode">Node của danh mục (vd: "001")</param>
        [HttpGet("GetByCategory")]
        public IActionResult GetByCategory(
            [FromQuery] string categoryNode,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 12,
            [FromQuery] string sortBy = "date",
            [FromQuery] string sortOrder = "DESC")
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
                    // ⚡ NODE PATTERN - Lấy tất cả sản phẩm trong category và con cháu
                    var query = db.Products
                        .Where(p => p.CategoryNode.StartsWith(categoryNode) && p.IsActive == true);

                    // Sorting
                    query = sortBy.ToLower() switch
                    {
                        "price" => sortOrder.ToUpper() == "ASC"
                            ? query.OrderBy(p => p.SalePrice ?? p.Price)
                            : query.OrderByDescending(p => p.SalePrice ?? p.Price),
                        "name" => sortOrder.ToUpper() == "ASC"
                            ? query.OrderBy(p => p.ProductName)
                            : query.OrderByDescending(p => p.ProductName),
                        _ => sortOrder.ToUpper() == "ASC"
                            ? query.OrderBy(p => p.CreatedDate)
                            : query.OrderByDescending(p => p.CreatedDate)
                    };

                    var totalCount = query.Count();
                    var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                    var products = query
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();

                    var productResponses = products.Select(p => MapToProductResponse(p, db)).ToList();

                    var result = new ProductListResponse
                    {
                        Products = productResponses,
                        TotalCount = totalCount,
                        Page = page,
                        PageSize = pageSize,
                        TotalPages = totalPages,
                        CategoryNode = categoryNode,
                        SortBy = sortBy,
                        SortOrder = sortOrder
                    };

                    return Ok(new DefaultResponse
                    {
                        Status = true,
                        Message = "Lấy sản phẩm theo danh mục thành công",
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
        // GET INSTALLMENT - Lấy sản phẩm trả góp
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy danh sách sản phẩm hỗ trợ trả góp
        /// </summary>
        [HttpGet("GetInstallment")]
        public IActionResult GetInstallment(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 12,
            [FromQuery] string sortBy = "date",
            [FromQuery] string sortOrder = "DESC")
        {
            try
            {
                using var db = !HttpContext.IsLocal() 
                    ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) 
                    : new DataEntities();
                    var query = db.Products
                        .Where(p => p.IsInstallment == true && p.IsActive == true);

                    // Sorting
                    query = ApplySorting(query, sortBy, sortOrder);

                    var totalCount = query.Count();
                    var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                    var products = query
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();

                    var productResponses = products.Select(p => MapToProductResponse(p, db)).ToList();

                    var result = new ProductListResponse
                    {
                        Products = productResponses,
                        TotalCount = totalCount,
                        Page = page,
                        PageSize = pageSize,
                        TotalPages = totalPages,
                        SortBy = sortBy,
                        SortOrder = sortOrder
                    };

                    return Ok(new DefaultResponse
                    {
                        Status = true,
                        Message = "Lấy sản phẩm trả góp thành công",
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
        // GET POINTS EXCHANGE - Lấy sản phẩm đổi điểm
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy danh sách sản phẩm đổi điểm
        /// </summary>
        [HttpGet("GetPointsExchange")]
        public IActionResult GetPointsExchange(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 12,
            [FromQuery] string sortBy = "date",
            [FromQuery] string sortOrder = "DESC")
        {
            try
            {
                using var db = !HttpContext.IsLocal() 
                    ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) 
                    : new DataEntities();
                    var query = db.Products
                        .Where(p => p.IsPointsExchange == true && p.IsActive == true);

                    query = ApplySorting(query, sortBy, sortOrder);

                    var totalCount = query.Count();
                    var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                    var products = query
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();

                    var productResponses = products.Select(p => MapToProductResponse(p, db)).ToList();

                    var result = new ProductListResponse
                    {
                        Products = productResponses,
                        TotalCount = totalCount,
                        Page = page,
                        PageSize = pageSize,
                        TotalPages = totalPages,
                        SortBy = sortBy,
                        SortOrder = sortOrder
                    };

                    return Ok(new DefaultResponse
                    {
                        Status = true,
                        Message = "Lấy sản phẩm đổi điểm thành công",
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
        // GET WHOLESALE - Lấy sản phẩm giá sỉ
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy danh sách sản phẩm bán sỉ
        /// </summary>
        [HttpGet("GetWholesale")]
        public IActionResult GetWholesale(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 12,
            [FromQuery] string sortBy = "date",
            [FromQuery] string sortOrder = "DESC")
        {
            try
            {
                using var db = !HttpContext.IsLocal() 
                    ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) 
                    : new DataEntities();
                    var query = db.Products
                        .Where(p => p.IsWholesale == true && p.IsActive == true);

                    query = ApplySorting(query, sortBy, sortOrder);

                    var totalCount = query.Count();
                    var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                    var products = query
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();

                    var productResponses = products.Select(p => MapToProductResponse(p, db)).ToList();

                    var result = new ProductListResponse
                    {
                        Products = productResponses,
                        TotalCount = totalCount,
                        Page = page,
                        PageSize = pageSize,
                        TotalPages = totalPages,
                        SortBy = sortBy,
                        SortOrder = sortOrder
                    };

                    return Ok(new DefaultResponse
                    {
                        Status = true,
                        Message = "Lấy sản phẩm giá sỉ thành công",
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
        // GET FEATURED - Lấy sản phẩm nổi bật
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy danh sách sản phẩm nổi bật
        /// </summary>
        [HttpGet("GetFeatured")]
        public IActionResult GetFeatured(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 12)
        {
            try
            {
                using var db = !HttpContext.IsLocal() 
                    ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) 
                    : new DataEntities();
                    var query = db.Products
                        .Where(p => p.IsFeatured == true && p.IsActive == true)
                        .OrderByDescending(p => p.CreatedDate);

                    var totalCount = query.Count();
                    var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                    var products = query
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();

                    var productResponses = products.Select(p => MapToProductResponse(p, db)).ToList();

                    var result = new ProductListResponse
                    {
                        Products = productResponses,
                        TotalCount = totalCount,
                        Page = page,
                        PageSize = pageSize,
                        TotalPages = totalPages
                    };

                    return Ok(new DefaultResponse
                    {
                        Status = true,
                        Message = "Lấy sản phẩm nổi bật thành công",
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
        // GET HOT - Lấy sản phẩm HOT
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy danh sách sản phẩm HOT
        /// </summary>
        [HttpGet("GetHot")]
        public IActionResult GetHot(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 12)
        {
            try
            {
                using var db = !HttpContext.IsLocal() 
                    ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) 
                    : new DataEntities();
                    var query = db.Products
                        .Where(p => p.IsHot == true && p.IsActive == true)
                        .OrderByDescending(p => p.CreatedDate);

                    var totalCount = query.Count();
                    var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                    var products = query
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();

                    var productResponses = products.Select(p => MapToProductResponse(p, db)).ToList();

                    var result = new ProductListResponse
                    {
                        Products = productResponses,
                        TotalCount = totalCount,
                        Page = page,
                        PageSize = pageSize,
                        TotalPages = totalPages
                    };

                    return Ok(new DefaultResponse
                    {
                        Status = true,
                        Message = "Lấy sản phẩm HOT thành công",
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
        // GET NEW - Lấy sản phẩm MỚI
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy danh sách sản phẩm MỚI
        /// </summary>
        [HttpGet("GetNew")]
        public IActionResult GetNew(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 12)
        {
            try
            {
                using var db = !HttpContext.IsLocal() 
                    ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) 
                    : new DataEntities();
                    var query = db.Products
                        .Where(p => p.IsNew == true && p.IsActive == true)
                        .OrderByDescending(p => p.CreatedDate);

                    var totalCount = query.Count();
                    var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                    var products = query
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();

                    var productResponses = products.Select(p => MapToProductResponse(p, db)).ToList();

                    var result = new ProductListResponse
                    {
                        Products = productResponses,
                        TotalCount = totalCount,
                        Page = page,
                        PageSize = pageSize,
                        TotalPages = totalPages
                    };

                    return Ok(new DefaultResponse
                    {
                        Status = true,
                        Message = "Lấy sản phẩm MỚI thành công",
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
        // SEARCH - Tìm kiếm sản phẩm
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Tìm kiếm sản phẩm theo từ khóa
        /// </summary>
        [HttpGet("Search")]
        public IActionResult Search(
            [FromQuery] string keyword,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice,
            [FromQuery] string categoryNode,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 12,
            [FromQuery] string sortBy = "date",
            [FromQuery] string sortOrder = "DESC")
        {
            try
            {
                using var db = !HttpContext.IsLocal() 
                    ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) 
                    : new DataEntities();
                    var query = db.Products.Where(p => p.IsActive == true);

                    // Search by keyword
                    if (!string.IsNullOrEmpty(keyword))
                    {
                        keyword = keyword.ToLower();
                        query = query.Where(p =>
                            p.ProductName.ToLower().Contains(keyword) ||
                            p.ProductCode.ToLower().Contains(keyword) ||
                            p.Description.ToLower().Contains(keyword));
                    }

                    // Filter by price range
                    if (minPrice.HasValue)
                    {
                        query = query.Where(p => (p.SalePrice ?? p.Price) >= minPrice.Value);
                    }
                    if (maxPrice.HasValue)
                    {
                        query = query.Where(p => (p.SalePrice ?? p.Price) <= maxPrice.Value);
                    }

                    // Filter by category (NODE PATTERN)
                    if (!string.IsNullOrEmpty(categoryNode))
                    {
                        query = query.Where(p => p.CategoryNode.StartsWith(categoryNode));
                    }

                    // Sorting
                    query = ApplySorting(query, sortBy, sortOrder);

                    var totalCount = query.Count();
                    var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                    var products = query
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();

                    var productResponses = products.Select(p => MapToProductResponse(p, db)).ToList();

                    var result = new ProductListResponse
                    {
                        Products = productResponses,
                        TotalCount = totalCount,
                        Page = page,
                        PageSize = pageSize,
                        TotalPages = totalPages,
                        SearchKeyword = keyword,
                        CategoryNode = categoryNode,
                        SortBy = sortBy,
                        SortOrder = sortOrder
                    };

                    return Ok(new DefaultResponse
                    {
                        Status = true,
                        Message = "Tìm kiếm sản phẩm thành công",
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
        // INCREASE VIEW - Tăng lượt xem sản phẩm
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Tăng view count cho sản phẩm
        /// </summary>
        [HttpPost("IncreaseView/{id}")]
        public IActionResult IncreaseView(int id)
        {
            try
            {
                using var db = !HttpContext.IsLocal() 
                    ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) 
                    : new DataEntities();
                    var product = db.Products.FirstOrDefault(p => p.ProductId == id);

                    if (product == null)
                    {
                        return NotFound(new DefaultResponse
                        {
                            Status = false,
                            Message = "Không tìm thấy sản phẩm",
                            Result = null
                        });
                    }

                    // Tăng view count
                    product.ViewCount = (product.ViewCount ?? 0) + 1;
                    product.UpdatedDate = DateTime.Now;
                    db.SaveChanges();

                    return Ok(new DefaultResponse
                    {
                        Status = true,
                        Message = "Tăng lượt xem thành công",
                        Result = new { ProductId = id, ViewCount = product.ViewCount }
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
        // CALCULATE PRODUCT INSTALLMENT - Tính toán trả góp cho sản phẩm
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Tính toán các mức trả góp cho sản phẩm (40%, 50%, 60%)
        /// Frontend sẽ gọi API này khi hiển thị popup trả góp
        /// </summary>
        [HttpGet("CalculateProductInstallment/{productId}")]
        public IActionResult CalculateProductInstallment(int productId)
        {
            try
            {
                using var db = !HttpContext.IsLocal()
                    ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false)
                    : new DataEntities();

                var product = db.Products.FirstOrDefault(p => p.ProductId == productId);
                if (product == null)
                    return NotFound(new DefaultResponse
                    {
                        Status = false,
                        Message = "Không tìm thấy sản phẩm"
                    });

                if (product.IsInstallment != true)
                    return BadRequest(new DefaultResponse
                    {
                        Status = false,
                        Message = "Sản phẩm này không hỗ trợ trả góp"
                    });

                // Lấy giá sản phẩm (ưu tiên SalePrice)
                decimal productPrice = product.SalePrice ?? product.Price;

                // Số tháng trả góp
                int installmentMonths = product.InstallmentMonths ?? 12;

                // Lấy MinDownPaymentPercent và MaxDownPaymentPercent từ product
                int minPercent = product.MinDownPaymentPercent ?? 40;
                int maxPercent = product.MaxDownPaymentPercent ?? 60;

                // Tạo danh sách các % trả trước (40%, 50%, 60%)
                var installmentOptions = new List<object>();

                // Tính cho từng mức %
                for (int percent = minPercent; percent <= maxPercent; percent += 10)
                {
                    var downPayment = productPrice * percent / 100;
                    var remainingAmount = productPrice - downPayment;
                    var monthlyPayment = remainingAmount / installmentMonths;

                    // Tính hoàn tiền (100% số tiền trả mỗi tháng vào ví mua hàng)
                    var refundPerMonth = monthlyPayment; // 100% hoàn tiền

                    installmentOptions.Add(new
                    {
                        DownPaymentPercent = percent,
                        DownPayment = downPayment,
                        RemainingAmount = remainingAmount,
                        MonthlyPayment = monthlyPayment,
                        InstallmentMonths = installmentMonths,
                        RefundPerMonth = refundPerMonth,
                        TotalRefund = refundPerMonth * installmentMonths
                    });
                }

                var result = new
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    ProductPrice = productPrice,
                    InstallmentMonths = installmentMonths,
                    MinDownPaymentPercent = minPercent,
                    MaxDownPaymentPercent = maxPercent,
                    Options = installmentOptions
                };

                return Ok(new DefaultResponse
                {
                    Status = true,
                    Message = "Tính toán trả góp thành công",
                    Result = result
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new DefaultResponse
                {
                    Status = false,
                    Message = $"Lỗi: {ex.Message}"
                });
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // HELPER METHODS
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Map Entity sang ProductResponse
        /// </summary>
        private ProductResponse MapToProductResponse(Products product, DataEntities db)
        {
            // Get category name
            var category = db.ProductCategories.FirstOrDefault(c => c.CategoryNode == product.CategoryNode);

            // Calculate discount percent
            int? discountPercent = null;
            if (product.SalePrice.HasValue && product.SalePrice.Value < product.Price)
            {
                discountPercent = (int)Math.Round(((product.Price - product.SalePrice.Value) / product.Price) * 100);
            }

            return new ProductResponse
            {
                ProductId = product.ProductId,
                ProductCode = product.ProductCode,
                ProductName = product.ProductName,
                CategoryId = product.CategoryId,
                CategoryNode = product.CategoryNode,
                CategoryName = category?.CategoryName,
                Description = product.Description,
                ShortDescription = product.ShortDescription,
                Price = product.Price,
                SalePrice = product.SalePrice,
                CostPrice = product.CostPrice,
                DiscountPercent = discountPercent,
                InstallmentPrice = product.InstallmentPrice,
                InstallmentMonths = product.InstallmentMonths,
                IsInstallment = product.IsInstallment ?? false,
                MinDownPaymentPercent = product.MinDownPaymentPercent ?? 40,
                MaxDownPaymentPercent = product.MaxDownPaymentPercent ?? 60,
                PointsPrice = product.PointsPrice,
                IsPointsExchange = product.IsPointsExchange ?? false,
                WholesalePrice = product.WholesalePrice,
                MinWholesaleQty = product.MinWholesaleQty,
                IsWholesale = product.IsWholesale ?? false,
                MainImage = product.MainImage,
                Image2 = product.Image2,
                Image3 = product.Image3,
                Image4 = product.Image4,
                Image5 = product.Image5,
                Attributes = product.Attributes,
                StockQty = product.StockQty ?? 0,
                Unit = product.Unit,
                Brand = product.Brand,
                Warranty = product.Warranty,
                Weight = product.Weight,
                ViewCount = product.ViewCount ?? 0,
                SoldCount = product.SoldCount ?? 0,
                IsFeatured = product.IsFeatured ?? false,
                IsHot = product.IsHot ?? false,
                IsNew = product.IsNew ?? false,
                IsActive = product.IsActive ?? true,
                CreatedDate = product.CreatedDate ?? DateTime.Now,
                UpdatedDate = product.UpdatedDate
            };
        }

        /// <summary>
        /// Apply sorting to query
        /// </summary>
        private IQueryable<Products> ApplySorting(IQueryable<Products> query, string sortBy, string sortOrder)
        {
            return sortBy.ToLower() switch
            {
                "price" => sortOrder.ToUpper() == "ASC"
                    ? query.OrderBy(p => p.SalePrice ?? p.Price)
                    : query.OrderByDescending(p => p.SalePrice ?? p.Price),
                "name" => sortOrder.ToUpper() == "ASC"
                    ? query.OrderBy(p => p.ProductName)
                    : query.OrderByDescending(p => p.ProductName),
                "view" => sortOrder.ToUpper() == "ASC"
                    ? query.OrderBy(p => p.ViewCount ?? 0)
                    : query.OrderByDescending(p => p.ViewCount ?? 0),
                _ => sortOrder.ToUpper() == "ASC"
                    ? query.OrderBy(p => p.CreatedDate)
                    : query.OrderByDescending(p => p.CreatedDate)
            };
        }
    }
}

