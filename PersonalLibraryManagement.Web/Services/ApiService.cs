using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using PersonalLibraryManagement.Web.Models;

namespace PersonalLibraryManagement.Web.Services
{
    public class ApiService : IApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ApiService> _logger;

        public ApiService(HttpClient httpClient, IConfiguration configuration, ILogger<ApiService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
            
            var apiBaseUrl = _configuration["ApiSettings:BaseUrl"] ?? "https://localhost:7175";
            _httpClient.BaseAddress = new Uri(apiBaseUrl);
        }

        public async Task<string?> GetTokenAsync(string email, string password)
        {
            try
            {
                var loginData = new { email, password };
                var json = JsonSerializer.Serialize(loginData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("/api/v1/auth/login", content);
                
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var loginResponse = SafeDeserialize<ApiResponse<LoginResponse>>(responseContent);
                    if (loginResponse?.Success == true && loginResponse.Data != null)
                    {
                        return loginResponse.Data.Token;
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting token for user: {Email}", email);
                return null;
            }
        }

        public async Task<ApiResponse<T>> GetAsync<T>(string endpoint, string? token = null)
        {
            try
            {
                var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
                if (!string.IsNullOrEmpty(token))
                {
                    request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var response = await _httpClient.SendAsync(request);
                var content = await response.Content.ReadAsStringAsync();

                _logger.LogInformation("API GET Response - Endpoint: {Endpoint}, Status: {StatusCode}, Content: {Content}", endpoint, response.StatusCode, content);

                return SafeDeserialize<ApiResponse<T>>(content) ?? new ApiResponse<T> { Success = false, Message = "Failed to deserialize response" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GET request to {Endpoint}", endpoint);
                return new ApiResponse<T> { Success = false, Message = ex.Message };
            }
        }

        public async Task<ApiResponse<T>> PostAsync<T>(string endpoint, object data, string? token = null)
        {
            try
            {
                var json = JsonSerializer.Serialize(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
                {
                    Content = content
                };

                if (!string.IsNullOrEmpty(token))
                {
                    request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var response = await _httpClient.SendAsync(request);
                var responseContent = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<ApiResponse<T>>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new ApiResponse<T> { Success = false, Message = "Failed to deserialize response" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in POST request to {Endpoint}", endpoint);
                return new ApiResponse<T> { Success = false, Message = ex.Message };
            }
        }

        public async Task<ApiResponse<T>> PutAsync<T>(string endpoint, object data, string? token = null)
        {
            try
            {
                var json = JsonSerializer.Serialize(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var request = new HttpRequestMessage(HttpMethod.Put, endpoint)
                {
                    Content = content
                };

                if (!string.IsNullOrEmpty(token))
                {
                    request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var response = await _httpClient.SendAsync(request);
                var responseContent = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<ApiResponse<T>>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new ApiResponse<T> { Success = false, Message = "Failed to deserialize response" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in PUT request to {Endpoint}", endpoint);
                return new ApiResponse<T> { Success = false, Message = ex.Message };
            }
        }

        public async Task<ApiResponse<T>> DeleteAsync<T>(string endpoint, string? token = null)
        {
            try
            {
                var request = new HttpRequestMessage(HttpMethod.Delete, endpoint);
                if (!string.IsNullOrEmpty(token))
                {
                    request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var response = await _httpClient.SendAsync(request);
                var content = await response.Content.ReadAsStringAsync();

                return SafeDeserialize<ApiResponse<T>>(content) ?? new ApiResponse<T> { Success = false, Message = "Failed to deserialize response" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in DELETE request to {Endpoint}", endpoint);
                return new ApiResponse<T> { Success = false, Message = ex.Message };
            }
        }

        public async Task<PagedApiResponse<T>> GetPagedAsync<T>(string endpoint, int pageNumber = 1, int pageSize = 10, string? token = null)
        {
            try
            {
                var separator = endpoint.Contains('?') ? "&" : "?";
                var url = $"{endpoint}{separator}pageNumber={pageNumber}&pageSize={pageSize}";
                var request = new HttpRequestMessage(HttpMethod.Get, url);
                
                if (!string.IsNullOrEmpty(token))
                {
                    request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var response = await _httpClient.SendAsync(request);
                var content = await response.Content.ReadAsStringAsync();

                _logger.LogDebug("API GET Paged Response - Endpoint: {Endpoint}, Status: {StatusCode}, Content: {Content}", url, response.StatusCode, content);

                return SafeDeserialize<PagedApiResponse<T>>(content) ?? new PagedApiResponse<T> { Success = false, Message = "Failed to deserialize response" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GET paged request to {Endpoint}", endpoint);
                return new PagedApiResponse<T> { Success = false, Message = ex.Message };
            }
        }

        private T? SafeDeserialize<T>(string json)
        {
            try
            {
                return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                });
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Failed to deserialize JSON: {Json}", json);
                
                // If it's a validation error response, try to extract the error message
                if (json.Contains("validation errors occurred"))
                {
                    try
                    {
                        var validationError = JsonSerializer.Deserialize<ValidationErrorResponse>(json, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                        
                        if (validationError != null && validationError.Errors != null)
                        {
                            var errorMessages = new List<string>();
                            foreach (var error in validationError.Errors)
                            {
                                errorMessages.AddRange(error.Value);
                            }
                            _logger.LogWarning("Validation errors: {Errors}", string.Join(", ", errorMessages));
                        }
                    }
                    catch
                    {
                        // Ignore if we can't parse the validation error
                    }
                }
                
                return default(T);
            }
        }
    }

    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public UserInfo User { get; set; } = null!;
    }

    public class UserInfo
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }

    public class ValidationErrorResponse
    {
        public string Type { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int Status { get; set; }
        public Dictionary<string, List<string>> Errors { get; set; } = new Dictionary<string, List<string>>();
        public string TraceId { get; set; } = string.Empty;
    }
}
