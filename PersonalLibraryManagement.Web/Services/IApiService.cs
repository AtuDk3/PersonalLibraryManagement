using PersonalLibraryManagement.Web.Models;

namespace PersonalLibraryManagement.Web.Services
{
    public interface IApiService
    {
        Task<string?> GetTokenAsync(string email, string password);
        Task<ApiResponse<T>> GetAsync<T>(string endpoint, string? token = null);
        Task<ApiResponse<T>> PostAsync<T>(string endpoint, object data, string? token = null);
        Task<ApiResponse<T>> PutAsync<T>(string endpoint, object data, string? token = null);
        Task<ApiResponse<T>> DeleteAsync<T>(string endpoint, string? token = null);
        Task<PagedApiResponse<T>> GetPagedAsync<T>(string endpoint, int pageNumber = 1, int pageSize = 10, string? token = null);
    }
}
