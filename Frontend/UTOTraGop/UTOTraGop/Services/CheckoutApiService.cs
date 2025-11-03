using System.Net.Http;
using System.Threading.Tasks;

namespace UTOTraGop.Services
{
    /// <summary>
    /// Checkout API Service
    /// All methods return dynamic objects from Backend API
    /// </summary>
    public class CheckoutApiService : ApiService
    {
        /// <summary>
        /// Create Order
        /// Backend: POST /Checkout/CreateOrder
        /// Request Model: CreateOrderRequest
        /// </summary>
        public async Task<dynamic> CreateOrderAsync(
            string cartType,
            string customerName,        // ĐÚNG TÊN từ Backend Request Model
            string customerPhone,       // ĐÚNG TÊN
            string customerEmail,       // ĐÚNG TÊN
            string shippingAddress,     // ĐÚNG TÊN
            string ward,
            string district,
            string city,
            int paymentMethod,          // ĐÚNG TYPE: int không phải string
            int? walletType = null,     // THÊM từ Backend Request Model
            int? installmentMonths = null,
            decimal? downPaymentPercent = null,
            string customerNote = null) // ĐÚNG TÊN
        {
            var formData = new MultipartFormDataContent
            {
                { new StringContent(cartType), "CartType" },
                { new StringContent(customerName), "CustomerName" },
                { new StringContent(customerPhone), "CustomerPhone" },
                { new StringContent(customerEmail), "CustomerEmail" },
                { new StringContent(shippingAddress), "ShippingAddress" },
                { new StringContent(ward), "Ward" },
                { new StringContent(district), "District" },
                { new StringContent(city), "City" },
                { new StringContent(paymentMethod.ToString()), "PaymentMethod" }
            };

            if (walletType.HasValue)
                formData.Add(new StringContent(walletType.Value.ToString()), "WalletType");
            if (installmentMonths.HasValue)
                formData.Add(new StringContent(installmentMonths.Value.ToString()), "InstallmentMonths");
            if (downPaymentPercent.HasValue)
                formData.Add(new StringContent(downPaymentPercent.Value.ToString()), "DownPaymentPercent");
            if (!string.IsNullOrEmpty(customerNote))
                formData.Add(new StringContent(customerNote), "CustomerNote");

            return await PostFormAsync("/Checkout/CreateOrder", formData);
        }

        /// <summary>
        /// Calculate Installment Options
        /// Backend: POST /Checkout/CalculateInstallment
        /// Request Model: CalculateInstallmentRequest
        /// </summary>
        public async Task<dynamic> CalculateInstallmentAsync(
            decimal totalAmount,
            int installmentMonths,
            decimal downPaymentPercent)
        {
            var formData = new MultipartFormDataContent
            {
                { new StringContent(totalAmount.ToString()), "TotalAmount" },
                { new StringContent(installmentMonths.ToString()), "InstallmentMonths" },
                { new StringContent(downPaymentPercent.ToString()), "DownPaymentPercent" }
            };
            return await PostFormAsync("/Checkout/CalculateInstallment", formData);
        }

        /// <summary>
        /// Validate Cart Before Checkout
        /// Backend: GET /Checkout/ValidateCart?cartType={type}
        /// </summary>
        public async Task<dynamic> ValidateCartAsync(string cartType)
        {
            return await GetAsync($"/Checkout/ValidateCart?cartType={cartType}");
        }

        /// <summary>
        /// Get Shipping Fee
        /// Backend: POST /Checkout/GetShippingFee (if exists)
        /// Request Model: CalculateShippingRequest
        /// NOTE: Endpoint may not exist in Backend - verify first
        /// </summary>
        public async Task<dynamic> GetShippingFeeAsync(string city, string district, decimal totalAmount)
        {
            var formData = new MultipartFormDataContent
            {
                { new StringContent(city), "City" },
                { new StringContent(district), "District" },
                { new StringContent(totalAmount.ToString()), "TotalAmount" }
            };
            return await PostFormAsync("/Checkout/GetShippingFee", formData);
        }

        /// <summary>
        /// Get Provinces (Tỉnh/Thành phố)
        /// Backend: GET /Checkout/GetProvinces
        /// </summary>
        public async Task<dynamic> GetProvincesAsync()
        {
            return await GetAsync("/Checkout/GetProvinces");
        }

        /// <summary>
        /// Get Districts (Quận/Huyện) by Province Code
        /// Backend: GET /Checkout/GetDistricts?provinceCode={code}
        /// </summary>
        public async Task<dynamic> GetDistrictsAsync(int provinceCode)
        {
            return await GetAsync($"/Checkout/GetDistricts?provinceCode={provinceCode}");
        }

        /// <summary>
        /// Get Wards (Phường/Xã) by District Code
        /// Backend: GET /Checkout/GetWards?districtCode={code}
        /// </summary>
        public async Task<dynamic> GetWardsAsync(int districtCode)
        {
            return await GetAsync($"/Checkout/GetWards?districtCode={districtCode}");
        }

        /// <summary>
        /// Pay Down Payment (Thanh toán trả trước)
        /// Backend: POST /Checkout/PayDownPayment
        /// Request Model: PayDownPaymentRequest
        /// Response: Nếu không đủ tiền, trả về INSUFFICIENT_BALANCE + thông tin chuyển khoản
        /// </summary>
        public async Task<dynamic> PayDownPaymentAsync(int invoiceId, int walletType = 0)
        {
            var data = new
            {
                InvoiceId = invoiceId,
                WalletType = walletType
            };
            return await PostAsync("/Checkout/PayDownPayment", data);
        }
    }
}