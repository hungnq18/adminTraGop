using System;

namespace Core.Models.Request
{
    public class SubmitKYCRequest
    {
        // Thông tin cơ bản
        public string FullName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        
        // CMND/CCCD
        public string IdentityNumber { get; set; }
        public DateTime? IdentityIssueDate { get; set; }
        public string IdentityIssuePlace { get; set; }
        
        // Địa chỉ
        public string Address { get; set; }
        public string Ward { get; set; }
        public string District { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        
        // Liên hệ
        public string AlternativePhone { get; set; }
        public string EmergencyContact { get; set; }
        public string EmergencyPhone { get; set; }
    }
}

