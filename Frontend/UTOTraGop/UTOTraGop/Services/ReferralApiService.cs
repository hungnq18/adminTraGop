using System.Threading.Tasks;

namespace UTOTraGop.Services
{
    /// <summary>
    /// Referral API Service
    /// All methods return dynamic objects from Backend API
    /// </summary>
    public class ReferralApiService : ApiService
    {
        /// <summary>
        /// Get Referral Info
        /// Backend: GET /Referral/GetReferralInfo
        /// </summary>
        public async Task<dynamic> GetReferralInfoAsync()
        {
            return await GetAsync("/Referral/GetReferralInfo");
        }

        /// <summary>
        /// Get Referral Link
        /// Backend: GET /Referral/GetReferralLink
        /// </summary>
        public async Task<dynamic> GetReferralLinkAsync()
        {
            return await GetAsync("/Referral/GetReferralLink");
        }

        /// <summary>
        /// Get Downline Members
        /// Backend: GET /Referral/GetDownline
        /// </summary>
        public async Task<dynamic> GetDownlineAsync(int? level = null, int page = 1, int pageSize = 20)
        {
            var url = $"/Referral/GetDownline?page={page}&pageSize={pageSize}";
            if (level.HasValue) url += $"&level={level.Value}";
            return await GetAsync(url);
        }

        /// <summary>
        /// Get Downline Tree
        /// Backend: GET /Referral/GetDownlineTree
        /// </summary>
        public async Task<dynamic> GetDownlineTreeAsync(int maxLevel = 3)
        {
            return await GetAsync($"/Referral/GetDownlineTree?maxLevel={maxLevel}");
        }

        /// <summary>
        /// Get Direct Referrals
        /// Backend: GET /Referral/GetDirectReferrals
        /// </summary>
        public async Task<dynamic> GetDirectReferralsAsync(int page = 1, int pageSize = 20)
        {
            return await GetAsync($"/Referral/GetDirectReferrals?page={page}&pageSize={pageSize}");
        }

        /// <summary>
        /// Get Commission Stats
        /// Backend: GET /Referral/GetCommissionStats
        /// </summary>
        public async Task<dynamic> GetCommissionStatsAsync()
        {
            return await GetAsync("/Referral/GetCommissionStats");
        }

        /// <summary>
        /// Get Commission History
        /// Backend: GET /Referral/GetCommissionHistory
        /// </summary>
        public async Task<dynamic> GetCommissionHistoryAsync(int page = 1, int pageSize = 20)
        {
            return await GetAsync($"/Referral/GetCommissionHistory?page={page}&pageSize={pageSize}");
        }
    }
}
