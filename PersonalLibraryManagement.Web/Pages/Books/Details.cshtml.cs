using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PersonalLibraryManagement.Web.Models;
using PersonalLibraryManagement.Web.Services;

namespace PersonalLibraryManagement.Web.Pages.Books
{
    public class DetailsModel : PageModel
    {
        private readonly IApiService _apiService;
        private readonly ILogger<DetailsModel> _logger;

        public DetailsModel(IApiService apiService, ILogger<DetailsModel> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        public BookDto? Book { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            try
            {
                var token = await GetTokenAsync();
                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] = "Authentication required. Please login.";
                    return RedirectToPage("/Login");
                }

                var response = await _apiService.GetAsync<BookDto>($"/api/v1/books/{id}", token);
                
                _logger.LogInformation("Book details response - Success: {Success}, Data: {Data}", 
                    response.Success, response.Data != null ? $"ID: {response.Data.Id}, Title: {response.Data.Title}, AuthorId: {response.Data.AuthorId}, AuthorName: {response.Data.AuthorName}" : "null");
                
                if (response.Success && response.Data != null)
                {
                    Book = response.Data;
                }
                else
                {
                    TempData["Error"] = response.Message ?? "Book not found";
                    return RedirectToPage("./Index");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading book details for ID: {BookId}", id);
                TempData["Error"] = "An error occurred while loading the book details";
                return RedirectToPage("./Index");
            }

            return Page();
        }

        private async Task<string?> GetTokenAsync()
        {
            return await _apiService.GetTokenAsync("admin@library.com", "Admin123!");
        }
    }
}
