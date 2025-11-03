using System;
using System.Collections.Generic;

namespace Core.Models.Response
{
    /// <summary>
    /// Response cho banner
    /// </summary>
    public class BannerResponse
    {
        public int BannerId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public string LinkUrl { get; set; }
        public string TargetType { get; set; }  // _self, _blank
        public string Position { get; set; }
        public int DisplayOrder { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; }
        public int ViewCount { get; set; }
        public int ClickCount { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    /// <summary>
    /// Response cho danh sách banner
    /// </summary>
    public class BannerListResponse
    {
        public List<BannerResponse> Banners { get; set; }
        public int TotalCount { get; set; }

        public BannerListResponse()
        {
            Banners = new List<BannerResponse>();
        }
    }
}

