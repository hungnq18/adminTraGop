using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace UTOTraGop.Services
{
    /// <summary>
    /// Base API Service - Handle HTTP requests to Backend API
    /// </summary>
    public class ApiService
    {
        private static readonly string ApiBaseUrl = ConfigurationManager.AppSettings["ApiBaseUrl"];
        private static readonly int ApiTimeout = int.Parse(ConfigurationManager.AppSettings["ApiTimeout"] ?? "30");
        private static readonly HttpClient _httpClient;

        static ApiService()
        {
            // Bypass SSL certificate validation (for development/self-signed certs)
            System.Net.ServicePointManager.ServerCertificateValidationCallback += 
                (sender, certificate, chain, sslPolicyErrors) => true;
            
            // Also set SecurityProtocol to support TLS 1.2+
            System.Net.ServicePointManager.SecurityProtocol = 
                System.Net.SecurityProtocolType.Tls12 | 
                System.Net.SecurityProtocolType.Tls11 | 
                System.Net.SecurityProtocolType.Tls;

            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(ApiBaseUrl),
                Timeout = TimeSpan.FromSeconds(ApiTimeout)
            };
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        /// <summary>
        /// Get JWT token from session/cookie
        /// </summary>
        protected static string GetAuthToken()
        {
            if (HttpContext.Current?.Session != null)
            {
                var sessionToken = HttpContext.Current.Session["JWT_TOKEN"]?.ToString();
                if (!string.IsNullOrEmpty(sessionToken))
                {
                    return sessionToken;
                }
            }

            // Fallback to cookie
            var cookie = HttpContext.Current?.Request.Cookies["JWT_TOKEN"];
            if (cookie != null)
            {
                if (!string.IsNullOrEmpty(cookie.Value))
                {
                    return cookie.Value;
                }
            }
            
            return null;
        }

        /// <summary>
        /// Save JWT token to session/cookie
        /// </summary>
        public static void SaveAuthToken(string token)
        {
            if (HttpContext.Current?.Session != null)
            {
                HttpContext.Current.Session["JWT_TOKEN"] = token;
            }

            // Also save to cookie for persistence
            var cookie = new HttpCookie("JWT_TOKEN", token)
            {
                Expires = DateTime.Now.AddDays(7),
                HttpOnly = true,
                Secure = false // FALSE for HTTP (true only for HTTPS)
            };
            HttpContext.Current?.Response.Cookies.Add(cookie);
        }

        /// <summary>
        /// Clear JWT token
        /// </summary>
        public static void ClearAuthToken()
        {
            if (HttpContext.Current?.Session != null)
            {
                HttpContext.Current.Session.Remove("JWT_TOKEN");
            }

            // Clear cookie
            if (HttpContext.Current?.Request.Cookies["JWT_TOKEN"] != null)
            {
                var cookie = new HttpCookie("JWT_TOKEN")
                {
                    Expires = DateTime.Now.AddDays(-1)
                };
                HttpContext.Current.Response.Cookies.Add(cookie);
            }
        }

        /// <summary>
        /// GET request - Returns dynamic object
        /// </summary>
        protected async Task<dynamic> GetAsync(string endpoint)
        {
            try
            {
                var token = GetAuthToken();
                
                using (var request = new HttpRequestMessage(HttpMethod.Get, endpoint))
                {
                    if (!string.IsNullOrEmpty(token))
                    {
                        request.Headers.Add("Authorization", $"Bearer {token}");
                    }

                    var response = await _httpClient.SendAsync(request);
                    var content = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        var result = JsonConvert.DeserializeObject<dynamic>(content);
                        return result;
                    }

                    throw new HttpException((int)response.StatusCode, $"API Error: {content}");
                }
            }
            catch (HttpException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error calling API: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// POST request with JSON body - Returns dynamic object
        /// </summary>
        protected async Task<dynamic> PostAsync(string endpoint, object data)
        {
            try
            {
                var token = GetAuthToken();
                using (var request = new HttpRequestMessage(HttpMethod.Post, endpoint))
                {
                    if (!string.IsNullOrEmpty(token))
                    {
                        request.Headers.Add("Authorization", $"Bearer {token}");
                    }

                    var json = JsonConvert.SerializeObject(data);
                    request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await _httpClient.SendAsync(request);
                    var content = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        return JsonConvert.DeserializeObject<dynamic>(content);
                    }

                    throw new HttpException((int)response.StatusCode, $"API Error: {content}");
                }
            }
            catch (HttpException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error calling API: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// POST request with Form Data - Returns dynamic object
        /// </summary>
        protected async Task<dynamic> PostFormAsync(string endpoint, MultipartFormDataContent formData)
        {
            try
            {
                var token = GetAuthToken();
                using (var request = new HttpRequestMessage(HttpMethod.Post, endpoint))
                {
                    if (!string.IsNullOrEmpty(token))
                    {
                        request.Headers.Add("Authorization", $"Bearer {token}");
                    }

                    request.Content = formData;

                    var response = await _httpClient.SendAsync(request);
                    var content = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        return JsonConvert.DeserializeObject<dynamic>(content);
                    }

                    throw new HttpException((int)response.StatusCode, $"API Error: {content}");
                }
            }
            catch (HttpException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error calling API: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// PUT request - Returns dynamic object
        /// </summary>
        protected async Task<dynamic> PutAsync(string endpoint, object data)
        {
            try
            {
                var token = GetAuthToken();
                using (var request = new HttpRequestMessage(HttpMethod.Put, endpoint))
                {
                    if (!string.IsNullOrEmpty(token))
                    {
                        request.Headers.Add("Authorization", $"Bearer {token}");
                    }

                    var json = JsonConvert.SerializeObject(data);
                    request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await _httpClient.SendAsync(request);
                    var content = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        return JsonConvert.DeserializeObject<dynamic>(content);
                    }

                    throw new HttpException((int)response.StatusCode, $"API Error: {content}");
                }
            }
            catch (HttpException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error calling API: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// DELETE request - Returns dynamic object
        /// </summary>
        protected async Task<dynamic> DeleteAsync(string endpoint)
        {
            try
            {
                var token = GetAuthToken();
                using (var request = new HttpRequestMessage(HttpMethod.Delete, endpoint))
                {
                    if (!string.IsNullOrEmpty(token))
                    {
                        request.Headers.Add("Authorization", $"Bearer {token}");
                    }

                    var response = await _httpClient.SendAsync(request);
                    var content = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        return JsonConvert.DeserializeObject<dynamic>(content);
                    }

                    throw new HttpException((int)response.StatusCode, $"API Error: {content}");
                }
            }
            catch (HttpException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error calling API: {ex.Message}", ex);
            }
        }
    }
}


