using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PersonalLibraryManagement.Web.Models;
using PersonalLibraryManagement.Web.Services;

namespace PersonalLibraryManagement.Web.Pages.Books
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
        public CreateBookViewModel Book { get; set; } = new CreateBookViewModel();

        public SelectList Authors { get; set; } = new SelectList(new List<AuthorViewModel>(), "Id", "Name");

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                var token = await GetTokenAsync();
                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] = "Authentication required. Please login.";
                    return RedirectToPage("/Login");
                }

                await LoadAuthorsAsync(token);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading create book page");
                TempData["Error"] = "An error occurred while loading the page";
                return RedirectToPage("./Index");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                try
                {
                    var token = await GetTokenAsync();
                    if (!string.IsNullOrEmpty(token))
                    {
                        await LoadAuthorsAsync(token);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error loading authors for validation");
                }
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

                var response = await _apiService.PostAsync<BookViewModel>("/api/v1/books", Book, token);
                
                if (response.Success)
                {
                    TempData["Success"] = "Book added successfully!";
                    return RedirectToPage("./Index");
                }
                else
                {
                    TempData["Error"] = response.Message ?? "Failed to add book";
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
                _logger.LogError(ex, "Error creating book");
                TempData["Error"] = "An error occurred while adding the book";
            }

            try
            {
                var token = await GetTokenAsync();
                if (!string.IsNullOrEmpty(token))
                {
                    await LoadAuthorsAsync(token);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading authors after failed creation");
            }

            return Page();
        }

        private async Task<string?> GetTokenAsync()
        {
            // In a real application, you would get this from session/cookie
            return await _apiService.GetTokenAsync("admin@library.com", "Admin123!");
        }

        private async Task LoadAuthorsAsync(string token)
        {
            try
            {
                var response = await _apiService.GetPagedAsync<List<AuthorViewModel>>("/api/v1/authors", 1, 100, token);
                if (response.Success && response.Data != null)
                {
                    Authors = new SelectList(response.Data, "Id", "Name");
                }
                else
                {
                    _logger.LogWarning("Failed to load authors: {Message}", response.Message);
                    Authors = new SelectList(new List<AuthorViewModel>(), "Id", "Name");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading authors");
                Authors = new SelectList(new List<AuthorViewModel>(), "Id", "Name");
            }
        }
    }
}
