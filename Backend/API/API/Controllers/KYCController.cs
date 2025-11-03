using Core;
using Core.Models.Request;
using Core.Models.Response;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class KYCController : ControllerBase
    {
        // ═══════════════════════════════════════════════════════════════
        // SUBMIT KYC - Gửi hồ sơ xác minh
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Gửi hồ sơ xác minh KYC (Know Your Customer)
        /// </summary>
        [HttpPost("Submit")]
        public DefaultResponse Submit(
            [FromHeader] string Authorization,
            [FromForm] SubmitKYCRequest model,
            [FromForm] IFormFile FrontIdCard,
            [FromForm] IFormFile BackIdCard,
            [FromForm] IFormFile SelfieWithId)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return new DefaultResponse { Status = false, Message = "Token không được để trống." };

                var token = Authorization.Replace("Bearer ", "");
                using var db = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities();
                var userInfo = C_User.GetUserByToken(db, token);

                if (!userInfo.Status)
                    return new DefaultResponse { Status = false, Message = userInfo.Message };

                var user = userInfo.Result;

                // Validation
                if (string.IsNullOrEmpty(model.FullName))
                    return new DefaultResponse { Status = false, Message = "Họ tên không được để trống." };

                if (string.IsNullOrEmpty(model.IdentityNumber))
                    return new DefaultResponse { Status = false, Message = "Số CMND/CCCD không được để trống." };

                if (FrontIdCard == null || FrontIdCard.Length == 0)
                    return new DefaultResponse { Status = false, Message = "Ảnh mặt trước CMND/CCCD không được để trống." };

                if (BackIdCard == null || BackIdCard.Length == 0)
                    return new DefaultResponse { Status = false, Message = "Ảnh mặt sau CMND/CCCD không được để trống." };

                if (SelfieWithId == null || SelfieWithId.Length == 0)
                    return new DefaultResponse { Status = false, Message = "Ảnh chân dung với CMND/CCCD không được để trống." };

                // Check if KYC already exists
                var existingKYC = db.UserKYC.FirstOrDefault(k => k.UserId == user.Id);

                // TODO: Upload images to storage (Azure Blob, AWS S3, or local folder)
                // For now, we'll use placeholder paths
                var frontImagePath = $"/uploads/kyc/{user.Id}_front_{DateTime.Now:yyyyMMddHHmmss}.jpg";
                var backImagePath = $"/uploads/kyc/{user.Id}_back_{DateTime.Now:yyyyMMddHHmmss}.jpg";
                var portraitImagePath = $"/uploads/kyc/{user.Id}_portrait_{DateTime.Now:yyyyMMddHHmmss}.jpg";

                    // TODO: Actual file upload logic here
                    // SaveFile(FrontIdCard, frontImagePath);
                    // SaveFile(BackIdCard, backImagePath);
                    // SaveFile(SelfieWithId, portraitImagePath);

                    if (existingKYC != null)
                    {
                        // Update existing KYC
                        existingKYC.FullName = model.FullName;
                        existingKYC.FirstName = model.FirstName;
                        existingKYC.LastName = model.LastName;
                        existingKYC.Gender = model.Gender;
                        existingKYC.DateOfBirth = model.DateOfBirth;
                        existingKYC.IdentityNumber = model.IdentityNumber;
                        existingKYC.IdentityIssueDate = model.IdentityIssueDate;
                        existingKYC.IdentityIssuePlace = model.IdentityIssuePlace;
                        existingKYC.Address = model.Address;
                        existingKYC.Ward = model.Ward;
                        existingKYC.District = model.District;
                        existingKYC.City = model.City;
                        existingKYC.Country = model.Country ?? "Việt Nam";
                        existingKYC.AlternativePhone = model.AlternativePhone;
                        existingKYC.EmergencyContact = model.EmergencyContact;
                        existingKYC.EmergencyPhone = model.EmergencyPhone;
                        existingKYC.FrontImage = frontImagePath;
                        existingKYC.BackImage = backImagePath;
                        existingKYC.PortraitImage = portraitImagePath;
                        existingKYC.Status = 0;  // Pending
                        existingKYC.RejectReason = null;
                        existingKYC.UpdatedDate = DateTime.Now;
                    }
                    else
                    {
                        // Create new KYC
                        var kyc = new UserKYC
                        {
                            UserId = user.Id,
                            FullName = model.FullName,
                            FirstName = model.FirstName,
                            LastName = model.LastName,
                            Gender = model.Gender,
                            DateOfBirth = model.DateOfBirth,
                            IdentityNumber = model.IdentityNumber,
                            IdentityIssueDate = model.IdentityIssueDate,
                            IdentityIssuePlace = model.IdentityIssuePlace,
                            Address = model.Address,
                            Ward = model.Ward,
                            District = model.District,
                            City = model.City,
                            Country = model.Country ?? "Việt Nam",
                            AlternativePhone = model.AlternativePhone,
                            EmergencyContact = model.EmergencyContact,
                            EmergencyPhone = model.EmergencyPhone,
                            FrontImage = frontImagePath,
                            BackImage = backImagePath,
                            PortraitImage = portraitImagePath,
                            Status = 0,  // Pending
                            CreatedDate = DateTime.Now
                        };

                        db.UserKYC.Add(kyc);
                    }

                    db.SaveChanges();

                return new DefaultResponse
                {
                    Status = true,
                    Message = "Gửi hồ sơ xác minh thành công. Hồ sơ của bạn sẽ được xử lý trong vòng 24-48 giờ."
                };
            }
            catch (Exception ex)
            {
                return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET STATUS - Lấy trạng thái xác minh
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy trạng thái xác minh KYC của user
        /// </summary>
        [HttpGet("GetStatus")]
        public DefaultResponse GetStatus([FromHeader] string Authorization)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return new DefaultResponse { Status = false, Message = "Token không được để trống." };

                var token = Authorization.Replace("Bearer ", "");
                using var db = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities();
                var userInfo = C_User.GetUserByToken(db, token);

                if (!userInfo.Status)
                    return new DefaultResponse { Status = false, Message = userInfo.Message };

                var user = userInfo.Result;
                var kyc = db.UserKYC.FirstOrDefault(k => k.UserId == user.Id);

                    if (kyc == null)
                    {
                        return new DefaultResponse
                        {
                            Status = true,
                            Message = "Chưa có hồ sơ xác minh",
                            Result = new { HasKYC = false, Status = (int?)null }
                        };
                    }

                    var response = MapToKYCResponse(kyc);

                return new DefaultResponse
                {
                    Status = true,
                    Message = "Lấy trạng thái KYC thành công",
                    Result = response
                };
            }
            catch (Exception ex)
            {
                return new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // HELPER METHODS
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Map UserKYC entity sang KYCResponse
        /// </summary>
        private KYCResponse MapToKYCResponse(UserKYC kyc)
        {
            return new KYCResponse
            {
                UserId = kyc.UserId,
                FullName = kyc.FullName,
                FirstName = kyc.FirstName,
                LastName = kyc.LastName,
                Gender = kyc.Gender,
                DateOfBirth = kyc.DateOfBirth,
                IdentityNumber = kyc.IdentityNumber,
                IdentityIssueDate = kyc.IdentityIssueDate,
                IdentityIssuePlace = kyc.IdentityIssuePlace,
                Address = kyc.Address,
                Ward = kyc.Ward,
                District = kyc.District,
                City = kyc.City,
                Country = kyc.Country,
                FullAddress = BuildFullAddress(kyc),
                AlternativePhone = kyc.AlternativePhone,
                EmergencyContact = kyc.EmergencyContact,
                EmergencyPhone = kyc.EmergencyPhone,
                FrontImage = kyc.FrontImage,
                BackImage = kyc.BackImage,
                PortraitImage = kyc.PortraitImage,
                Status = kyc.Status,
                StatusText = GetKYCStatusText(kyc.Status),
                RejectReason = kyc.RejectReason,
                CreatedDate = kyc.CreatedDate,
                UpdatedDate = kyc.UpdatedDate
            };
        }

        private string GetKYCStatusText(int? status)
        {
            return status switch
            {
                0 => "Chờ xử lý",
                1 => "Đã xác minh",
                2 => "Từ chối",
                _ => "Chưa xác minh"
            };
        }

        private string BuildFullAddress(UserKYC kyc)
        {
            var parts = new List<string>();

            if (!string.IsNullOrEmpty(kyc.Address))
                parts.Add(kyc.Address);
            if (!string.IsNullOrEmpty(kyc.Ward))
                parts.Add(kyc.Ward);
            if (!string.IsNullOrEmpty(kyc.District))
                parts.Add(kyc.District);
            if (!string.IsNullOrEmpty(kyc.City))
                parts.Add(kyc.City);
            if (!string.IsNullOrEmpty(kyc.Country))
                parts.Add(kyc.Country);

            return string.Join(", ", parts);
        }
    }
}

