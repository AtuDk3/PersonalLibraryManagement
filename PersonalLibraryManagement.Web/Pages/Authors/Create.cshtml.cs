using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PersonalLibraryManagement.Web.Models;
using PersonalLibraryManagement.Web.Services;

namespace PersonalLibraryManagement.Web.Pages.Authors
{
    public class CreateModel : PageModel
    {
        private readonly IApiService _apiService;
        private readonly ILogger<CreateModel> _logger;

        public CreateModel(IApiService apiService, ILogger<CreateModel> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        [BindProperty]
        public CreateAuthorViewModel Author { get; set; } = new CreateAuthorViewModel();

        public async Task<IActionResult> OnGetAsync()
        {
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

                var response = await _apiService.PostAsync<AuthorViewModel>("/api/v1/authors", Author, token);
                
                if (response.Success)
                {
                    TempData["Success"] = "Author added successfully!";
                    return RedirectToPage("./Index");
                }
                else
                {
                    TempData["Error"] = response.Message ?? "Failed to add author";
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
                _logger.LogError(ex, "Error creating author");
                TempData["Error"] = "An error occurred while adding the author";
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
