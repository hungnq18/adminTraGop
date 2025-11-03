using System;
using System.Collections.Generic;

namespace Core.Models.Response
{
    public class ProductResponse
    {
        // ═══════════════════════════════════════════════════════════════
        // THÔNG TIN CƠ BẢN
        // ═══════════════════════════════════════════════════════════════
        public int ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }

        // ═══════════════════════════════════════════════════════════════
        // DANH MỤC (NODE PATTERN)
        // ═══════════════════════════════════════════════════════════════
        public int? CategoryId { get; set; }
        public string CategoryNode { get; set; }
        public string CategoryName { get; set; }  // From JOIN

        // ═══════════════════════════════════════════════════════════════
        // MÔ TẢ
        // ═══════════════════════════════════════════════════════════════
        public string Description { get; set; }
        public string ShortDescription { get; set; }

        // ═══════════════════════════════════════════════════════════════
        // GIÁ CẢ
        // ═══════════════════════════════════════════════════════════════
        public decimal Price { get; set; }              // Giá gốc
        public decimal? SalePrice { get; set; }         // Giá khuyến mãi
        public decimal? CostPrice { get; set; }         // Giá vốn
        public int? DiscountPercent { get; set; }       // % giảm giá (tính toán)

        // ═══════════════════════════════════════════════════════════════
        // TRẢ GÓP
        // ═══════════════════════════════════════════════════════════════
        public decimal? InstallmentPrice { get; set; }  // Giá trả góp/tháng
        public int? InstallmentMonths { get; set; }     // Số tháng (6, 12, 24...)
        public bool IsInstallment { get; set; }
        public int MinDownPaymentPercent { get; set; }  // % trả trước tối thiểu
        public int MaxDownPaymentPercent { get; set; }  // % trả trước tối đa

        // ═══════════════════════════════════════════════════════════════
        // ĐỔI ĐIỂM
        // ═══════════════════════════════════════════════════════════════
        public int? PointsPrice { get; set; }
        public bool IsPointsExchange { get; set; }

        // ═══════════════════════════════════════════════════════════════
        // GIÁ SỈ
        // ═══════════════════════════════════════════════════════════════
        public decimal? WholesalePrice { get; set; }
        public int? MinWholesaleQty { get; set; }
        public bool IsWholesale { get; set; }

        // ═══════════════════════════════════════════════════════════════
        // HÌNH ẢNH
        // ═══════════════════════════════════════════════════════════════
        public string MainImage { get; set; }
        public string Image2 { get; set; }
        public string Image3 { get; set; }
        public string Image4 { get; set; }
        public string Image5 { get; set; }
        
        // Danh sách tất cả ảnh (helper)
        public List<string> AllImages
        {
            get
            {
                var images = new List<string>();
                if (!string.IsNullOrEmpty(MainImage)) images.Add(MainImage);
                if (!string.IsNullOrEmpty(Image2)) images.Add(Image2);
                if (!string.IsNullOrEmpty(Image3)) images.Add(Image3);
                if (!string.IsNullOrEmpty(Image4)) images.Add(Image4);
                if (!string.IsNullOrEmpty(Image5)) images.Add(Image5);
                return images;
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // THUỘC TÍNH (JSON)
        // ═══════════════════════════════════════════════════════════════
        public string Attributes { get; set; }  // JSON string

        // ═══════════════════════════════════════════════════════════════
        // KHO
        // ═══════════════════════════════════════════════════════════════
        public int StockQty { get; set; }
        public string Unit { get; set; }
        public bool InStock => StockQty > 0;  // Helper property

        // ═══════════════════════════════════════════════════════════════
        // KHÁC
        // ═══════════════════════════════════════════════════════════════
        public string Brand { get; set; }
        public string Warranty { get; set; }
        public decimal? Weight { get; set; }           // Cân nặng (kg)
        public int ViewCount { get; set; }
        public int SoldCount { get; set; }

        // ═══════════════════════════════════════════════════════════════
        // TRẠNG THÁI
        // ═══════════════════════════════════════════════════════════════
        public bool IsFeatured { get; set; }
        public bool IsHot { get; set; }
        public bool IsNew { get; set; }
        public bool IsActive { get; set; }

        // ═══════════════════════════════════════════════════════════════
        // METADATA
        // ═══════════════════════════════════════════════════════════════
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
