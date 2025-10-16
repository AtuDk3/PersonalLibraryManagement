using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PersonalLibraryManagement.Web.Models;
using PersonalLibraryManagement.Web.Services;

namespace PersonalLibraryManagement.Web.Pages.Authors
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
                _logger.LogError(ex, "Error loading author details for ID: {AuthorId}", id);
                TempData["Error"] = "An error occurred while loading the author details";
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
