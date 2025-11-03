using System.Net.Http;
using System.Threading.Tasks;

namespace UTOTraGop.Services
{
    /// <summary>
    /// Installment API Service
    /// All methods return dynamic objects from Backend API
    /// </summary>
    public class InstallmentApiService : ApiService
    {
        /// <summary>
        /// Get Installments by Invoice
        /// Backend: GET /Installment/GetByInvoice/{invoiceId}
        /// </summary>
        public async Task<dynamic> GetByInvoiceAsync(int invoiceId)
        {
            return await GetAsync($"/Installment/GetByInvoice/{invoiceId}");
        }

        /// <summary>
        /// Get Installments by User
        /// Backend: GET /Installment/GetByUser
        /// </summary>
        public async Task<dynamic> GetByUserAsync(
            int page = 1,
            int pageSize = 20,
            string status = null,
            int? invoiceId = null)
        {
            var url = $"/Installment/GetByUser?page={page}&pageSize={pageSize}";
            if (!string.IsNullOrEmpty(status)) url += $"&status={status}";
            if (invoiceId.HasValue) url += $"&invoiceId={invoiceId.Value}";
            return await GetAsync(url);
        }

        /// <summary>
        /// Get Overdue Installments
        /// Backend: GET /Installment/GetOverdue
        /// </summary>
        public async Task<dynamic> GetOverdueAsync(int page = 1, int pageSize = 20)
        {
            return await GetAsync($"/Installment/GetOverdue?page={page}&pageSize={pageSize}");
        }

        /// <summary>
        /// Pay Installment
        /// Backend: POST /Installment/Pay
        /// </summary>
        public async Task<dynamic> PayAsync(
            int installmentId,
            string paymentMethod,
            decimal amount,
            string transactionRef = null)
        {
            var formData = new MultipartFormDataContent
            {
                { new StringContent(installmentId.ToString()), "InstallmentId" },
                { new StringContent(paymentMethod), "PaymentMethod" },
                { new StringContent(amount.ToString()), "Amount" }
            };

            if (!string.IsNullOrEmpty(transactionRef))
                formData.Add(new StringContent(transactionRef), "TransactionRef");

            return await PostFormAsync("/Installment/Pay", formData);
        }

        /// <summary>
        /// Pay Multiple Installments (Thanh toán nhiều kỳ trả góp)
        /// Backend: POST /Installment/PayMultiple
        /// Request Model: PayMultipleInstallmentsRequest
        /// Response: Nếu không đủ tiền, trả về INSUFFICIENT_BALANCE + thông tin chuyển khoản
        /// </summary>
        public async Task<dynamic> PayMultipleAsync(
            int invoiceId,
            int numberOfInstallments,
            int walletType = 0)
        {
            var data = new
            {
                InvoiceId = invoiceId,
                NumberOfInstallments = numberOfInstallments,
                WalletType = walletType
            };
            return await PostAsync("/Installment/PayMultiple", data);
        }
    }
}
