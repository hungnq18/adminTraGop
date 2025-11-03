using System.Net.Http;
using System.Threading.Tasks;

namespace UTOTraGop.Services
{
    /// <summary>
    /// Finance API Service
    /// All methods return dynamic objects from Backend API
    /// </summary>
    public class FinanceApiService : ApiService
    {
        /// <summary>
        /// Deposit Money
        /// Backend: POST /Finance/Deposit
        /// </summary>
        public async Task<dynamic> DepositAsync(
            int walletType,
            decimal amount,
            string bankName,
            string bankAccount,
            string transactionRef)
        {
            var formData = new MultipartFormDataContent
            {
                { new StringContent(walletType.ToString()), "WalletType" },
                { new StringContent(amount.ToString()), "Amount" },
                { new StringContent(bankName), "BankName" },
                { new StringContent(bankAccount), "BankAccount" },
                { new StringContent(transactionRef), "TransactionRef" }
            };
            return await PostFormAsync("/Finance/Deposit", formData);
        }

        /// <summary>
        /// Withdraw Money
        /// Backend: POST /Finance/Withdraw
        /// </summary>
        public async Task<dynamic> WithdrawAsync(
            int walletType,
            decimal amount,
            string bankName,
            string bankAccount,
            string note = null)
        {
            var formData = new MultipartFormDataContent
            {
                { new StringContent(walletType.ToString()), "WalletType" },
                { new StringContent(amount.ToString()), "Amount" },
                { new StringContent(bankName), "BankName" },
                { new StringContent(bankAccount), "BankAccount" }
            };

            if (!string.IsNullOrEmpty(note))
                formData.Add(new StringContent(note), "Note");

            return await PostFormAsync("/Finance/Withdraw", formData);
        }

        /// <summary>
        /// Transfer Points Between Wallets
        /// Backend: POST /Finance/TransferPoints
        /// </summary>
        public async Task<dynamic> TransferPointsAsync(
            int fromWalletType,
            int toWalletType,
            decimal amount,
            string note = null)
        {
            var formData = new MultipartFormDataContent
            {
                { new StringContent(fromWalletType.ToString()), "FromWalletType" },
                { new StringContent(toWalletType.ToString()), "ToWalletType" },
                { new StringContent(amount.ToString()), "Amount" }
            };

            if (!string.IsNullOrEmpty(note))
                formData.Add(new StringContent(note), "Note");

            return await PostFormAsync("/Finance/TransferPoints", formData);
        }
    }
}
