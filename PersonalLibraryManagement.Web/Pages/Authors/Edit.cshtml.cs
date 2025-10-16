using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PersonalLibraryManagement.Web.Models;
using PersonalLibraryManagement.Web.Services;

namespace PersonalLibraryManagement.Web.Pages.Authors
{
    public class EditModel : PageModel
    {
        private readonly IApiService _apiService;
        private readonly ILogger<EditModel> _logger;

        public EditModel(IApiService apiService, ILogger<EditModel> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        [BindProperty]
        public AuthorViewModel Author { get; set; } = new AuthorViewModel();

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
                _logger.LogError(ex, "Error loading edit author page for ID: {AuthorId}", id);
                TempData["Error"] = "An error occurred while loading the author";
                return RedirectToPage("./Index");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var token = await GetTokenAsync();
                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] = "Authentication required. Please login.";
                    return RedirectToPage("/Login");
                }

                // Create update DTO
                var updateDto = new CreateAuthorViewModel
                {
                    Name = Author.Name
                };

                var response = await _apiService.PutAsync<AuthorViewModel>($"/api/v1/authors/{Author.Id}", updateDto, token);
                
                if (response.Success)
                {
                    TempData["Success"] = "Author updated successfully!";
                    return RedirectToPage("./Index");
                }
                else
                {
                    TempData["Error"] = response.Message ?? "Failed to update author";
                    if (response.Errors?.Any() == true)
                    {
                        foreach (var error in response.Errors)
                        {
                            ModelState.AddModelError("", error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating author with ID: {AuthorId}", Author.Id);
                TempData["Error"] = "An error occurred while updating the author";
            }

            return Page();
        }

        private async Task<string?> GetTokenAsync()
        {
            return await _apiService.GetTokenAsync("admin@library.com", "Admin123!");
        }
    }
}
