using Core;
using Core.Models.Response;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class BannerController : ControllerBase
    {
        // ═══════════════════════════════════════════════════════════════
        // GET ACTIVE - Lấy banners đang active
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy tất cả banners đang active (trong thời gian hiển thị)
        /// </summary>
        [HttpGet("GetActive")]
        public IActionResult GetActive()
        {
            try
            {
                using var db = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities();
                var now = DateTime.Now;

                var banners = db.Banners
                        .Where(b => b.IsActive == true &&
                                   (b.StartDate == null || b.StartDate <= now) &&
                                   (b.EndDate == null || b.EndDate >= now))
                        .OrderBy(b => b.DisplayOrder)
                        .ThenByDescending(b => b.CreatedDate)
                        .ToList();

                    var bannerResponses = banners.Select(b => MapToBannerResponse(b)).ToList();

                var result = new BannerListResponse
                {
                    Banners = bannerResponses,
                    TotalCount = bannerResponses.Count
                };

                return Ok(new DefaultResponse
                {
                    Status = true,
                    Message = "Lấy danh sách banner thành công",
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
        // GET BY POSITION - Lấy banner theo vị trí
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy banners theo vị trí (header, sidebar, footer...)
        /// </summary>
        [HttpGet("GetByPosition")]
        public IActionResult GetByPosition([FromQuery] string position)
        {
            try
            {
                if (string.IsNullOrEmpty(position))
                {
                    return BadRequest(new DefaultResponse
                    {
                        Status = false,
                        Message = "Position không được để trống",
                        Result = null
                    });
                }

                using var db = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities();
                var now = DateTime.Now;

                var banners = db.Banners
                        .Where(b => b.IsActive == true &&
                                   b.Position == position &&
                                   (b.StartDate == null || b.StartDate <= now) &&
                                   (b.EndDate == null || b.EndDate >= now))
                        .OrderBy(b => b.DisplayOrder)
                        .ThenByDescending(b => b.CreatedDate)
                        .ToList();

                var bannerResponses = banners.Select(b => MapToBannerResponse(b)).ToList();

                var result = new BannerListResponse
                {
                    Banners = bannerResponses,
                    TotalCount = bannerResponses.Count
                };

                return Ok(new DefaultResponse
                {
                    Status = true,
                    Message = "Lấy banner theo vị trí thành công",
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
        // GET ALL - Lấy tất cả banners
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy tất cả banners (bao gồm cả inactive - dành cho admin)
        /// </summary>
        [HttpGet("GetAll")]
        public IActionResult GetAll([FromQuery] bool? isActive = null)
        {
            try
            {
                using var db = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities();
                var query = db.Banners.AsQueryable();

                if (isActive.HasValue)
                {
                    query = query.Where(b => b.IsActive == isActive.Value);
                }

                var banners = query
                        .OrderBy(b => b.DisplayOrder)
                        .ThenByDescending(b => b.CreatedDate)
                        .ToList();

                var bannerResponses = banners.Select(b => MapToBannerResponse(b)).ToList();

                var result = new BannerListResponse
                {
                    Banners = bannerResponses,
                    TotalCount = bannerResponses.Count
                };

                return Ok(new DefaultResponse
                {
                    Status = true,
                    Message = "Lấy danh sách banner thành công",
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
        // GET BY ID - Lấy banner theo ID
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy chi tiết banner theo ID
        /// </summary>
        [HttpGet("GetById/{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                using var db = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities();
                var banner = db.Banners.FirstOrDefault(b => b.BannerId == id);

                if (banner == null)
                {
                    return NotFound(new DefaultResponse
                    {
                        Status = false,
                        Message = "Không tìm thấy banner",
                        Result = null
                    });
                }

                var response = MapToBannerResponse(banner);

                return Ok(new DefaultResponse
                {
                    Status = true,
                    Message = "Lấy thông tin banner thành công",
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
        // INCREASE VIEW - Tăng lượt xem banner
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Tăng view count cho banner
        /// </summary>
        [HttpPost("IncreaseView/{id}")]
        public IActionResult IncreaseView(int id)
        {
            try
            {
                using var db = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities();
                var banner = db.Banners.FirstOrDefault(b => b.BannerId == id);

                if (banner == null)
                {
                    return NotFound(new DefaultResponse
                    {
                        Status = false,
                        Message = "Không tìm thấy banner",
                        Result = null
                    });
                }

                // Tăng view count
                banner.ViewCount = (banner.ViewCount ?? 0) + 1;
                db.SaveChanges();

                return Ok(new DefaultResponse
                {
                    Status = true,
                    Message = "Tăng lượt xem thành công",
                    Result = new { BannerId = id, ViewCount = banner.ViewCount }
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
        // INCREASE CLICK - Tăng lượt click banner
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Tăng click count cho banner
        /// </summary>
        [HttpPost("IncreaseClick/{id}")]
        public IActionResult IncreaseClick(int id)
        {
            try
            {
                using var db = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities();
                var banner = db.Banners.FirstOrDefault(b => b.BannerId == id);

                if (banner == null)
                {
                    return NotFound(new DefaultResponse
                    {
                        Status = false,
                        Message = "Không tìm thấy banner",
                        Result = null
                    });
                }

                // Tăng click count
                banner.ClickCount = (banner.ClickCount ?? 0) + 1;
                db.SaveChanges();

                return Ok(new DefaultResponse
                {
                    Status = true,
                    Message = "Tăng lượt click thành công",
                    Result = new { BannerId = id, ClickCount = banner.ClickCount }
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

        private BannerResponse MapToBannerResponse(Banners banner)
        {
            return new BannerResponse
            {
                BannerId = banner.BannerId,
                Title = banner.Title,
                Description = banner.Description,
                ImageUrl = banner.ImageUrl,
                LinkUrl = banner.LinkUrl,
                TargetType = banner.TargetType ?? "_self",
                Position = banner.Position,
                DisplayOrder = banner.DisplayOrder ?? 0,
                StartDate = banner.StartDate,
                EndDate = banner.EndDate,
                IsActive = banner.IsActive ?? true,
                ViewCount = banner.ViewCount ?? 0,
                ClickCount = banner.ClickCount ?? 0,
                CreatedDate = banner.CreatedDate ?? DateTime.Now
            };
        }
    }
}

