using System;

namespace Core.Models.Response
{
    /// <summary>
    /// Response cho KYC
    /// </summary>
    public class KYCResponse
    {
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        
        public string IdentityNumber { get; set; }
        public DateTime? IdentityIssueDate { get; set; }
        public string IdentityIssuePlace { get; set; }
        
        public string Address { get; set; }
        public string Ward { get; set; }
        public string District { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string FullAddress { get; set; }  // Helper
        
        public string AlternativePhone { get; set; }
        public string EmergencyContact { get; set; }
        public string EmergencyPhone { get; set; }
        
        public string FrontImage { get; set; }
        public string BackImage { get; set; }
        public string PortraitImage { get; set; }
        
        public int? Status { get; set; }
        public string StatusText { get; set; }
        public string RejectReason { get; set; }
        
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}

