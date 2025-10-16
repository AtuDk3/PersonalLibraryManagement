using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PersonalLibraryManagement.Web.Models;
using PersonalLibraryManagement.Web.Services;

namespace PersonalLibraryManagement.Web.Pages.Books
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
        public BookDto Book { get; set; } = new BookDto();

        public SelectList Authors { get; set; } = new SelectList(new List<AuthorViewModel>(), "Id", "Name");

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

                // Load authors first
                await LoadAuthorsAsync(token);

                // Load book details
                var response = await _apiService.GetAsync<BookDto>($"/api/v1/books/{id}", token);
                
                _logger.LogInformation("Book edit response - Success: {Success}, Data: {Data}", 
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
                _logger.LogError(ex, "Error loading edit book page for ID: {BookId}", id);
                TempData["Error"] = "An error occurred while loading the book";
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

                // Create update DTO
                var updateDto = new CreateBookViewModel
                {
                    Title = Book.Title,
                    ISBN = Book.ISBN,
                    PublicationYear = Book.PublicationYear,
                    AuthorId = Book.AuthorId
                };

                var response = await _apiService.PutAsync<BookViewModel>($"/api/v1/books/{Book.Id}", updateDto, token);
                
                if (response.Success)
                {
                    TempData["Success"] = "Book updated successfully!";
                    return RedirectToPage("./Index");
                }
                else
                {
                    TempData["Error"] = response.Message ?? "Failed to update book";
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
                _logger.LogError(ex, "Error updating book with ID: {BookId}", Book.Id);
                TempData["Error"] = "An error occurred while updating the book";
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
                _logger.LogError(ex, "Error loading authors after failed update");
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
                    Authors = new SelectList(response.Data, "Id", "Name", Book.AuthorId);
                }
                else
                {
                    _logger.LogWarning("Failed to load authors: {Message}", response.Message);
                    Authors = new SelectList(new List<AuthorViewModel>(), "Id", "Name", Book.AuthorId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading authors");
                Authors = new SelectList(new List<AuthorViewModel>(), "Id", "Name", Book.AuthorId);
            }
        }
    }
}
