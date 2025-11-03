using System;
using System.Collections.Generic;

namespace Core.Models.Response
{
    /// <summary>
    /// Response cho danh mục sản phẩm
    /// </summary>
    public class ProductCategoryResponse
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string CategoryCode { get; set; }
        
        // Node Pattern
        public int? ParentCategoryId { get; set; }
        public string CategoryNode { get; set; }
        public int Floor { get; set; }
        
        public string Description { get; set; }
        public string Icon { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        
        // Helper properties
        public int ProductCount { get; set; }  // Số sản phẩm trong danh mục
        public List<ProductCategoryResponse> Children { get; set; }  // Danh mục con

        public ProductCategoryResponse()
        {
            Children = new List<ProductCategoryResponse>();
        }
    }

    /// <summary>
    /// Response cho danh sách danh mục
    /// </summary>
    public class ProductCategoryListResponse
    {
        public List<ProductCategoryResponse> Categories { get; set; }
        public int TotalCount { get; set; }

        public ProductCategoryListResponse()
        {
            Categories = new List<ProductCategoryResponse>();
        }
    }
}

