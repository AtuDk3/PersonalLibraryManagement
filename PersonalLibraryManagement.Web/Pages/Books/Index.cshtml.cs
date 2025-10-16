using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PersonalLibraryManagement.Web.Models;
using PersonalLibraryManagement.Web.Services;

namespace PersonalLibraryManagement.Web.Pages.Books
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

        public BookListViewModel BookList { get; set; } = new BookListViewModel();
        public List<BookViewModel> Books => BookList.Books;
        public List<AuthorViewModel> Authors => BookList.Authors;
        public int CurrentPage => BookList.CurrentPage;
        public int TotalPages => BookList.TotalPages;
        public int TotalCount => BookList.TotalCount;
        public string? SearchTerm => BookList.SearchTerm;
        public int? FilterAuthorId => BookList.FilterAuthorId;
        public int? FilterYear => BookList.FilterYear;

        public async Task<IActionResult> OnGetAsync(int page = 1, string? searchTerm = null, int? authorId = null, int? publicationYear = null)
        {
            try
            {
                _logger.LogInformation("OnGetAsync called with - Page: {Page}, SearchTerm: {SearchTerm}, AuthorId: {AuthorId}, PublicationYear: {PublicationYear}, Request.Path: {RequestPath}, Request.QueryString: {QueryString}, FullUrl: {FullUrl}", 
                    page, searchTerm, authorId, publicationYear, Request.Path, Request.QueryString, $"{Request.Scheme}://{Request.Host}{Request.Path}{Request.QueryString}");
                
                // Get token (in a real app, this would be stored in session/cookie)
                var token = await GetTokenAsync();
                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] = "Authentication required. Please login.";
                    return RedirectToPage("/Login");
                }

                // Load authors for filter dropdown
                await LoadAuthorsAsync(token);

                // Determine which endpoint to use
                PagedApiResponse<List<BookViewModel>> response;
                
                if (!string.IsNullOrEmpty(searchTerm) || authorId.HasValue || publicationYear.HasValue)
                {
                    // Use filter endpoint when filters are applied
                    var endpoint = "/api/v1/books/filter";
                    var queryParams = new List<string>();
                    
                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        queryParams.Add($"title={Uri.EscapeDataString(searchTerm)}");
                    }
                    if (authorId.HasValue)
                    {
                        queryParams.Add($"authorId={authorId.Value}");
                    }
                    if (publicationYear.HasValue)
                    {
                        queryParams.Add($"publicationYear={publicationYear.Value}");
                    }

                    if (queryParams.Any())
                    {
                        endpoint += "?" + string.Join("&", queryParams);
                    }

                    response = await _apiService.GetPagedAsync<List<BookViewModel>>(endpoint, page, 10, token);
                }
                else
                {
                    // Use main books endpoint when no filters
                    response = await _apiService.GetPagedAsync<List<BookViewModel>>("/api/v1/books", page, 10, token);
                }
                
                if (response.Success && response.Data != null)
                {
                    BookList.Books = response.Data;
                    BookList.CurrentPage = response.Pagination.PageNumber;
                    BookList.TotalPages = response.Pagination.TotalPages;
                    BookList.TotalCount = response.Pagination.TotalCount;
                    BookList.SearchTerm = searchTerm;
                    BookList.FilterAuthorId = authorId;
                    BookList.FilterYear = publicationYear;
                    
                    _logger.LogInformation("Loaded {Count} books, Page {CurrentPage}/{TotalPages}, Total: {TotalCount}, RequestedPage: {RequestedPage}", 
                        response.Data.Count, response.Pagination.PageNumber, response.Pagination.TotalPages, response.Pagination.TotalCount, page);
                }
                else
                {
                    var errorMessage = response.Message ?? "Failed to load books";
                    if (response.Errors != null && response.Errors.Any())
                    {
                        errorMessage += ": " + string.Join(", ", response.Errors);
                    }
                    TempData["Error"] = errorMessage;
                    _logger.LogWarning("Failed to load books: {Message}", errorMessage);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading books");
                TempData["Error"] = "An error occurred while loading books";
            }

            return Page();
        }

        private async Task<string?> GetTokenAsync()
        {
            // In a real application, you would get this from session/cookie
            // For demo purposes, using the default admin credentials
            return await _apiService.GetTokenAsync("admin@library.com", "Admin123!");
        }

        private async Task LoadAuthorsAsync(string token)
        {
            try
            {
                var response = await _apiService.GetPagedAsync<List<AuthorViewModel>>("/api/v1/authors", 1, 100, token);
                if (response.Success && response.Data != null)
                {
                    BookList.Authors = response.Data;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading authors for filter");
            }
        }
    }
}
