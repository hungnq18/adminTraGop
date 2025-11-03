using System;
using System.Collections.Generic;

namespace Admin.Models.DTOs
{
    /// <summary>
    /// Member list with pagination
    /// </summary>
    public class MemberListDto
    {
        public List<MemberDto> Members { get; set; }
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    /// <summary>
    /// Member details
    /// </summary>
    public class MemberDto
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public decimal Balance { get; set; }
        public bool IsActive { get; set; }
        public DateTime RegisterDate { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalSpent { get; set; }
        public string ReferralCode { get; set; }
        public int ReferralCount { get; set; }
    }
}
