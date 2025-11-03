using System.Net.Http;
using System.Threading.Tasks;

namespace UTOTraGop.Services
{
    /// <summary>
    /// Cart API Service
    /// All methods return dynamic objects from Backend API
    /// </summary>
    public class CartApiService : ApiService
    {
        /// <summary>
        /// Get Cart by User
        /// Backend: GET /Cart/GetByUser?cartType={type}
        /// </summary>
        public async Task<dynamic> GetCartAsync(string cartType)
        {
            int cartTypeInt = ConvertCartTypeToInt(cartType);
            return await GetAsync($"/Cart/GetByUser?cartType={cartTypeInt}");
        }

        /// <summary>
        /// Add to Cart
        /// Backend: POST /Cart/Add
        /// Request Model: AddToCartRequest (ProductId, Quantity, CartType, SelectedAttributes)
        /// </summary>
        public async Task<dynamic> AddToCartAsync(
            int productId, 
            int quantity, 
            string cartType,
            string selectedAttributes = null)
        {
            int cartTypeInt = ConvertCartTypeToInt(cartType);
            var formData = new MultipartFormDataContent
            {
                { new StringContent(productId.ToString()), "ProductId" },
                { new StringContent(quantity.ToString()), "Quantity" },
                { new StringContent(cartTypeInt.ToString()), "CartType" }
            };
            
            if (!string.IsNullOrEmpty(selectedAttributes))
                formData.Add(new StringContent(selectedAttributes), "SelectedAttributes");
            
            return await PostFormAsync("/Cart/Add", formData);
        }

        /// <summary>
        /// Update Cart Item Quantity
        /// Backend: PUT /Cart/Update
        /// Parameters sent as Query String (not JSON body)
        /// </summary>
        public async Task<dynamic> UpdateCartAsync(int productId, int quantity, string cartType)
        {
            int cartTypeInt = ConvertCartTypeToInt(cartType);
            return await PutAsync($"/Cart/Update?productId={productId}&quantity={quantity}&cartType={cartTypeInt}", null);
        }

        /// <summary>
        /// Remove Item from Cart
        /// Backend: DELETE /Cart/Remove?productId={id}&cartType={type}
        /// </summary>
        public async Task<dynamic> RemoveFromCartAsync(int productId, string cartType)
        {
            int cartTypeInt = ConvertCartTypeToInt(cartType);
            return await DeleteAsync($"/Cart/Remove?productId={productId}&cartType={cartTypeInt}");
        }

        /// <summary>
        /// Get Cart Count
        /// Backend: GET /Cart/GetCount?cartType={type}
        /// </summary>
        public async Task<dynamic> GetCartCountAsync(string cartType)
        {
            int cartTypeInt = ConvertCartTypeToInt(cartType);
            return await GetAsync($"/Cart/GetCount?cartType={cartTypeInt}");
        }

        /// <summary>
        /// Clear Cart
        /// Backend: DELETE /Cart/Clear?cartType={type}
        /// </summary>
        public async Task<dynamic> ClearCartAsync(string cartType)
        {
            int cartTypeInt = ConvertCartTypeToInt(cartType);
            return await DeleteAsync($"/Cart/Clear?cartType={cartTypeInt}");
        }

        /// <summary>
        /// Convert cart type string to int
        /// CART CHỈ HỖ TRỢ ĐỔI ĐIỂM
        /// doidiem -> 1
        /// </summary>
        private int ConvertCartTypeToInt(string cartType)
        {
            if (string.IsNullOrEmpty(cartType))
                return 1; // Default to doidiem

            switch (cartType.ToLower())
            {
                case "doidiem":
                    return 1;
                default:
                    return 1; // Always doidiem for cart
            }
        }
    }
}
