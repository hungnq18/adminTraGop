using System.Collections.Generic;

namespace Core.Models.Response
{
    /// <summary>
    /// Response model cho danh sách sản phẩm có phân trang
    /// </summary>
    public class ProductListResponse
    {
        // ═══════════════════════════════════════════════════════════════
        // DANH SÁCH SẢN PHẨM
        // ═══════════════════════════════════════════════════════════════
        public List<ProductResponse> Products { get; set; }

        // ═══════════════════════════════════════════════════════════════
        // PAGINATION
        // ═══════════════════════════════════════════════════════════════
        public int TotalCount { get; set; }            // Tổng số sản phẩm
        public int Page { get; set; }                  // Trang hiện tại (1, 2, 3...)
        public int PageSize { get; set; }              // Số sản phẩm/trang
        public int TotalPages { get; set; }            // Tổng số trang

        // ═══════════════════════════════════════════════════════════════
        // HELPER PROPERTIES
        // ═══════════════════════════════════════════════════════════════
        public bool HasPreviousPage => Page > 1;
        public bool HasNextPage => Page < TotalPages;
        public int? PreviousPage => HasPreviousPage ? Page - 1 : (int?)null;
        public int? NextPage => HasNextPage ? Page + 1 : (int?)null;

        // ═══════════════════════════════════════════════════════════════
        // FILTER INFO (Optional - for displaying current filters)
        // ═══════════════════════════════════════════════════════════════
        public string CategoryNode { get; set; }       // Danh mục đang lọc
        public string SearchKeyword { get; set; }      // Từ khóa tìm kiếm
        public string SortBy { get; set; }             // Sắp xếp theo (price, name, date...)
        public string SortOrder { get; set; }          // ASC/DESC

        // ═══════════════════════════════════════════════════════════════
        // CONSTRUCTOR
        // ═══════════════════════════════════════════════════════════════
        public ProductListResponse()
        {
            Products = new List<ProductResponse>();
        }
    }
}
