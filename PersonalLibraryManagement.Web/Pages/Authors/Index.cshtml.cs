using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PersonalLibraryManagement.Web.Models;
using PersonalLibraryManagement.Web.Services;

namespace PersonalLibraryManagement.Web.Pages.Authors
{
    public class IndexModel : PageModel
    {
        private readonly IApiService _apiService;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(IApiService apiService, ILogger<IndexModel> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        public AuthorListViewModel AuthorList { get; set; } = new AuthorListViewModel();
        public List<AuthorViewModel> Authors => AuthorList.Authors;
        public int CurrentPage => AuthorList.CurrentPage;
        public int TotalPages => AuthorList.TotalPages;
        public int TotalCount => AuthorList.TotalCount;
        public string? SearchTerm => AuthorList.SearchTerm;

        public async Task<IActionResult> OnGetAsync(int page = 1, string? searchTerm = null)
        {
            try
            {
                _logger.LogInformation("Authors OnGetAsync called with - Page: {Page}, SearchTerm: {SearchTerm}, Request.Path: {RequestPath}, Request.QueryString: {QueryString}, FullUrl: {FullUrl}", 
                    page, searchTerm, Request.Path, Request.QueryString, $"{Request.Scheme}://{Request.Host}{Request.Path}{Request.QueryString}");
                
                var token = await GetTokenAsync();
                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] = "Authentication required. Please login.";
                    return RedirectToPage("/Login");
                }

                // Build endpoint
                var endpoint = "/api/v1/authors";
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    endpoint = $"/api/v1/authors/search?searchTerm={Uri.EscapeDataString(searchTerm)}";
                }

                // Get authors with pagination
                var response = await _apiService.GetPagedAsync<List<AuthorViewModel>>(endpoint, page, 12, token);
                
                if (response.Success && response.Data != null)
                {
                    AuthorList.Authors = response.Data;
                    AuthorList.CurrentPage = response.Pagination.PageNumber;
                    AuthorList.TotalPages = response.Pagination.TotalPages;
                    AuthorList.TotalCount = response.Pagination.TotalCount;
                    AuthorList.SearchTerm = searchTerm;
                    
                    _logger.LogInformation("Loaded {Count} authors, Page {CurrentPage}/{TotalPages}, Total: {TotalCount}, RequestedPage: {RequestedPage}", 
                        response.Data.Count, response.Pagination.PageNumber, response.Pagination.TotalPages, response.Pagination.TotalCount, page);
                }
                else
                {
                    TempData["Error"] = response.Message ?? "Failed to load authors";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading authors");
                TempData["Error"] = "An error occurred while loading authors";
            }

            return Page();
        }

        private async Task<string?> GetTokenAsync()
        {
            // In a real application, you would get this from session/cookie
            return await _apiService.GetTokenAsync("admin@library.com", "Admin123!");
        }
    }
}
