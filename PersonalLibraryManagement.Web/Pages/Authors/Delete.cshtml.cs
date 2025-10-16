using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PersonalLibraryManagement.Web.Models;
using PersonalLibraryManagement.Web.Services;

namespace PersonalLibraryManagement.Web.Pages.Authors
{
    public class DeleteModel : PageModel
    {
        private readonly IApiService _apiService;
        private readonly ILogger<DeleteModel> _logger;

        public DeleteModel(IApiService apiService, ILogger<DeleteModel> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        public AuthorViewModel? Author { get; set; }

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

                var response = await _apiService.GetAsync<AuthorViewModel>($"/api/v1/authors/{id}", token);
                
                if (response.Success && response.Data != null)
                {
                    Author = response.Data;
                }
                else
                {
                    TempData["Error"] = response.Message ?? "Author not found";
                    return RedirectToPage("./Index");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading author for deletion with ID: {AuthorId}", id);
                TempData["Error"] = "An error occurred while loading the author";
                return RedirectToPage("./Index");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            try
            {
                var token = await GetTokenAsync();
                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] = "Authentication required. Please login.";
                    return RedirectToPage("/Login");
                }

                var response = await _apiService.DeleteAsync<bool>($"/api/v1/authors/{id}", token);
                
                if (response.Success)
                {
                    TempData["Success"] = "Author deleted successfully!";
                }
                else
                {
                    TempData["Error"] = response.Message ?? "Failed to delete author";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting author with ID: {AuthorId}", id);
                TempData["Error"] = "An error occurred while deleting the author";
            }

            return RedirectToPage("./Index");
        }

        private async Task<string?> GetTokenAsync()
        {
            return await _apiService.GetTokenAsync("admin@library.com", "Admin123!");
        }
    }
}
