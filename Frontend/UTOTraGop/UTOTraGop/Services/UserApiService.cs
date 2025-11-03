using System.Net.Http;
using System.Threading.Tasks;

namespace UTOTraGop.Services
{
    /// <summary>
    /// User API Service - Authentication and User Management
    /// All methods return dynamic objects from Backend API
    /// </summary>
    public class UserApiService : ApiService
    {
        /// <summary>
        /// Login
        /// Backend: POST /User/Login
        /// </summary>
        public async Task<dynamic> LoginAsync(string userName, string password, bool rememberMe = false)
        {
            var formData = new MultipartFormDataContent
            {
                { new StringContent(userName), "UserName" },
                { new StringContent(password), "Password" },
                { new StringContent(rememberMe.ToString().ToLower()), "RememberMe" }
            };

            return await PostFormAsync("/User/Login", formData);
        }

        /// <summary>
        /// Register
        /// Backend: POST /User/Register
        /// </summary>
        public async Task<dynamic> RegisterAsync(string fullName, string userName, string email, string phoneNumber, string password, string confirmPassword, string sponsor = null)
        {
            var formData = new MultipartFormDataContent
            {
                { new StringContent(fullName), "FullName" },
                { new StringContent(userName), "UserName" },
                { new StringContent(email), "Email" },
                { new StringContent(phoneNumber), "PhoneNumber" },
                { new StringContent(password), "Password" },
                { new StringContent(confirmPassword), "ConfirmPassword" }
            };

            if (!string.IsNullOrEmpty(sponsor))
            {
                formData.Add(new StringContent(sponsor), "Sponsor");
            }

            return await PostFormAsync("/User/Register", formData);
        }

        /// <summary>
        /// Get User Profile
        /// Backend: GET /User/GetProfile
        /// </summary>
        public async Task<dynamic> GetProfileAsync()
        {
            return await GetAsync("/User/GetProfile");
        }

        /// <summary>
        /// Get User Balance (All Wallets)
        /// Backend: GET /User/GetBalance
        /// </summary>
        public async Task<dynamic> GetBalanceAsync()
        {
            return await GetAsync("/User/GetBalance");
        }
    }
}
