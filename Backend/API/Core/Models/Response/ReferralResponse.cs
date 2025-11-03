using System;
using System.Collections.Generic;

namespace Core.Models.Response
{
    /// <summary>
    /// Response cho thông tin referral
    /// </summary>
    public class ReferralInfoResponse
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string ReferralCode { get; set; }
        public string ReferralLink { get; set; }
        
        // Sponsor info
        public string SponsorId { get; set; }
        public string SponsorName { get; set; }
        public string SponsorFullName { get; set; }
        
        // Node Pattern
        public string SponsorNode { get; set; }
        public int SponsorFloor { get; set; }
        
        // Stats
        public int TotalDirectReferrals { get; set; }      // F1 trực tiếp
        public int TotalTeamMembers { get; set; }          // Tổng team (tất cả tầng)
        public decimal TotalCommissionEarned { get; set; } // Tổng hoa hồng đã nhận
        public decimal MonthlyCommission { get; set; }     // Hoa hồng tháng này
        public DateTime JoinDate { get; set; }
    }

    /// <summary>
    /// Response cho downline
    /// </summary>
    public class DownlineResponse
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string ReferralCode { get; set; }
        
        // Node Pattern
        public string SponsorNode { get; set; }
        public int SponsorFloor { get; set; }
        
        // Relationship
        public int Level { get; set; }                     // F1, F2, F3...
        public string RelationshipText { get; set; }       // "F1", "F2", "F3"...
        
        // Stats
        public int DirectReferrals { get; set; }           // Số người mà user này giới thiệu
        public int TotalTeamMembers { get; set; }          // Team của user này
        public decimal TotalPurchase { get; set; }         // Tổng mua hàng
        public decimal CommissionGenerated { get; set; }    // Hoa hồng đã tạo ra cho upline
        
        public bool IsActive { get; set; }
        public DateTime JoinDate { get; set; }
        public DateTime? LastActivityDate { get; set; }
        
        // Children for tree view
        public List<DownlineResponse> Children { get; set; }

        public DownlineResponse()
        {
            Children = new List<DownlineResponse>();
        }
    }

    /// <summary>
    /// Response cho danh sách downline
    /// </summary>
    public class DownlineListResponse
    {
        public List<DownlineResponse> Downlines { get; set; }
        public int TotalCount { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }

        public DownlineListResponse()
        {
            Downlines = new List<DownlineResponse>();
        }
    }

    /// <summary>
    /// Response cho thống kê hoa hồng
    /// </summary>
    public class CommissionStatsResponse
    {
        // Tổng quan
        public decimal TotalEarned { get; set; }           // Tổng đã nhận
        public decimal TodayEarned { get; set; }           // Hôm nay
        public decimal WeekEarned { get; set; }            // Tuần này
        public decimal MonthEarned { get; set; }           // Tháng này
        public decimal YearEarned { get; set; }            // Năm này
        
        // Theo loại
        public decimal DirectCommission { get; set; }      // Hoa hồng trực tiếp (F1)
        public decimal IndirectCommission { get; set; }    // Hoa hồng gián tiếp (F2, F3...)
        public decimal BonusCommission { get; set; }       // Thưởng khác
        
        // Theo nguồn
        public decimal FromInstallment { get; set; }       // Từ trả góp
        public decimal FromWholesale { get; set; }         // Từ bán sỉ
        public decimal FromPoints { get; set; }            // Từ đổi điểm
        
        // Chart data
        public List<CommissionByMonth> MonthlyChart { get; set; }
        public List<CommissionByLevel> LevelChart { get; set; }
        
        public CommissionStatsResponse()
        {
            MonthlyChart = new List<CommissionByMonth>();
            LevelChart = new List<CommissionByLevel>();
        }
    }

    public class CommissionByMonth
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public string MonthText { get; set; }
        public decimal Amount { get; set; }
    }

    public class CommissionByLevel
    {
        public int Level { get; set; }
        public string LevelText { get; set; }
        public decimal Amount { get; set; }
        public int TransactionCount { get; set; }
    }

    /// <summary>
    /// Response cho lịch sử hoa hồng
    /// </summary>
    public class CommissionHistoryResponse
    {
        public List<CommissionTransaction> Transactions { get; set; }
        public int TotalCount { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }

        public CommissionHistoryResponse()
        {
            Transactions = new List<CommissionTransaction>();
        }
    }

    public class CommissionTransaction
    {
        public Guid TransactionId { get; set; }
        public string FromUserId { get; set; }
        public string FromUserName { get; set; }
        public string FromFullName { get; set; }
        public int Level { get; set; }
        public string LevelText { get; set; }
        public decimal Amount { get; set; }
        public string CommissionTypeText { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsConfirmed { get; set; }
    }

    /// <summary>
    /// Response cho rank/level trong hệ thống
    /// </summary>
    public class ReferralRankResponse
    {
        public string CurrentRank { get; set; }
        public string NextRank { get; set; }
        public int TotalTeamMembers { get; set; }
        public int RequiredTeamMembers { get; set; }
        public decimal TotalTeamSales { get; set; }
        public decimal RequiredTeamSales { get; set; }
        public int ProgressPercent { get; set; }
    }
}

