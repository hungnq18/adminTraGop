using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace UTOTraGop.Services
{
    /// <summary>
    /// KYC API Service
    /// All methods return dynamic objects from Backend API
    /// </summary>
    public class KYCApiService : ApiService
    {
        /// <summary>
        /// Submit KYC Documents
        /// Backend: POST /KYC/Submit
        /// </summary>
        public async Task<dynamic> SubmitAsync(
            string fullName,
            string firstName,
            string lastName,
            string gender,
            string dateOfBirth,
            string identityNumber,
            string identityIssueDate,
            string identityIssuePlace,
            string address,
            string ward,
            string district,
            string city,
            string country,
            string alternativePhone,
            string emergencyContact,
            string emergencyPhone,
            Stream frontIdCard,
            string frontIdCardFileName,
            Stream backIdCard,
            string backIdCardFileName,
            Stream selfieWithId,
            string selfieWithIdFileName)
        {
            var formData = new MultipartFormDataContent();
            
            if (!string.IsNullOrEmpty(fullName))
                formData.Add(new StringContent(fullName), "FullName");
            if (!string.IsNullOrEmpty(firstName))
                formData.Add(new StringContent(firstName), "FirstName");
            if (!string.IsNullOrEmpty(lastName))
                formData.Add(new StringContent(lastName), "LastName");
            if (!string.IsNullOrEmpty(gender))
                formData.Add(new StringContent(gender), "Gender");
            if (!string.IsNullOrEmpty(dateOfBirth))
                formData.Add(new StringContent(dateOfBirth), "DateOfBirth");
            if (!string.IsNullOrEmpty(identityNumber))
                formData.Add(new StringContent(identityNumber), "IdentityNumber");
            if (!string.IsNullOrEmpty(identityIssueDate))
                formData.Add(new StringContent(identityIssueDate), "IdentityIssueDate");
            if (!string.IsNullOrEmpty(identityIssuePlace))
                formData.Add(new StringContent(identityIssuePlace), "IdentityIssuePlace");
            if (!string.IsNullOrEmpty(address))
                formData.Add(new StringContent(address), "Address");
            if (!string.IsNullOrEmpty(ward))
                formData.Add(new StringContent(ward), "Ward");
            if (!string.IsNullOrEmpty(district))
                formData.Add(new StringContent(district), "District");
            if (!string.IsNullOrEmpty(city))
                formData.Add(new StringContent(city), "City");
            if (!string.IsNullOrEmpty(country))
                formData.Add(new StringContent(country), "Country");
            if (!string.IsNullOrEmpty(alternativePhone))
                formData.Add(new StringContent(alternativePhone), "AlternativePhone");
            if (!string.IsNullOrEmpty(emergencyContact))
                formData.Add(new StringContent(emergencyContact), "EmergencyContact");
            if (!string.IsNullOrEmpty(emergencyPhone))
                formData.Add(new StringContent(emergencyPhone), "EmergencyPhone");

            if (frontIdCard != null)
            {
                var frontContent = new StreamContent(frontIdCard);
                formData.Add(frontContent, "FrontIdCard", frontIdCardFileName);
            }

            if (backIdCard != null)
            {
                var backContent = new StreamContent(backIdCard);
                formData.Add(backContent, "BackIdCard", backIdCardFileName);
            }

            if (selfieWithId != null)
            {
                var selfieContent = new StreamContent(selfieWithId);
                formData.Add(selfieContent, "SelfieWithId", selfieWithIdFileName);
            }

            return await PostFormAsync("/KYC/Submit", formData);
        }

        /// <summary>
        /// Get KYC Status
        /// Backend: GET /KYC/GetStatus
        /// </summary>
        public async Task<dynamic> GetStatusAsync()
        {
            return await GetAsync("/KYC/GetStatus");
        }
    }
}
