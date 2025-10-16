using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalLibraryManagement.API.DTOs;
using PersonalLibraryManagement.API.Services;

namespace PersonalLibraryManagement.API.Controllers
{
    /// <summary>
    /// Controller for managing books
    /// </summary>
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;
        private readonly ILogger<BooksController> _logger;

        public BooksController(IBookService bookService, ILogger<BooksController> logger)
        {
            _bookService = bookService;
            _logger = logger;
        }

        /// <summary>
        /// Get all books with pagination
        /// </summary>
        /// <param name="pageNumber">Page number (default: 1)</param>
        /// <param name="pageSize">Page size (default: 10)</param>
        /// <returns>Paginated list of books</returns>
        [HttpGet]
        [ProducesResponseType(typeof(PagedApiResponse<List<BookListDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PagedApiResponse<List<BookListDto>>>> GetBooks(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                _logger.LogInformation("Getting books - Page: {PageNumber}, Size: {PageSize}", pageNumber, pageSize);

                if (pageNumber < 1) pageNumber = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 10;

                var result = await _bookService.GetAllBooksAsync(pageNumber, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting books");
                return StatusCode(500, ApiResponse<object>.ErrorResult("An error occurred while retrieving books"));
            }
        }

        /// <summary>
        /// Get a book by ID
        /// </summary>
        /// <param name="id">Book ID</param>
        /// <returns>Book details</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<BookDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<BookDto>>> GetBook(int id)
        {
            try
            {
                _logger.LogInformation("Getting book with ID: {BookId}", id);

                var result = await _bookService.GetBookByIdAsync(id);
                if (!result.Success)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting book with ID: {BookId}", id);
                return StatusCode(500, ApiResponse<object>.ErrorResult("An error occurred while retrieving the book"));
            }
        }

        /// <summary>
        /// Create a new book
        /// </summary>
        /// <param name="createBookDto">Book creation data</param>
        /// <returns>Created book</returns>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<BookDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<BookDto>>> CreateBook([FromBody] CreateBookDto createBookDto)
        {
            try
            {
                _logger.LogInformation("Creating new book: {BookTitle}", createBookDto.Title);

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return BadRequest(ApiResponse<object>.ErrorResult("Validation failed", errors));
                }

                var result = await _bookService.CreateBookAsync(createBookDto);
                if (!result.Success)
                {
                    return BadRequest(result);
                }

                return CreatedAtAction(nameof(GetBook), new { id = result.Data!.Id }, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating book: {BookTitle}", createBookDto.Title);
                return StatusCode(500, ApiResponse<object>.ErrorResult("An error occurred while creating the book"));
            }
        }

        /// <summary>
        /// Update an existing book
        /// </summary>
        /// <param name="id">Book ID</param>
        /// <param name="updateBookDto">Book update data</param>
        /// <returns>Updated book</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<BookDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<BookDto>>> UpdateBook(int id, [FromBody] UpdateBookDto updateBookDto)
        {
            try
            {
                _logger.LogInformation("Updating book with ID: {BookId}", id);

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return BadRequest(ApiResponse<object>.ErrorResult("Validation failed", errors));
                }

                var result = await _bookService.UpdateBookAsync(id, updateBookDto);
                if (!result.Success)
                {
                    if (result.Message.Contains("not found"))
                        return NotFound(result);
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating book with ID: {BookId}", id);
                return StatusCode(500, ApiResponse<object>.ErrorResult("An error occurred while updating the book"));
            }
        }

        /// <summary>
        /// Delete a book
        /// </summary>
        /// <param name="id">Book ID</param>
        /// <returns>Success status</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteBook(int id)
        {
            try
            {
                _logger.LogInformation("Deleting book with ID: {BookId}", id);

                var result = await _bookService.DeleteBookAsync(id);
                if (!result.Success)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting book with ID: {BookId}", id);
                return StatusCode(500, ApiResponse<object>.ErrorResult("An error occurred while deleting the book"));
            }
        }

        /// <summary>
        /// Filter books by multiple criteria
        /// </summary>
        /// <param name="title">Title filter (optional)</param>
        /// <param name="authorId">Author ID filter (optional)</param>
        /// <param name="publicationYear">Publication year filter (optional)</param>
        /// <param name="pageNumber">Page number (default: 1)</param>
        /// <param name="pageSize">Page size (default: 10)</param>
        /// <returns>Filtered and paginated books</returns>
        [HttpGet("filter")]
        [ProducesResponseType(typeof(PagedApiResponse<List<BookListDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PagedApiResponse<List<BookListDto>>>> FilterBooks(
            [FromQuery] string? title = null,
            [FromQuery] int? authorId = null,
            [FromQuery] int? publicationYear = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                _logger.LogInformation("Filtering books - Title: {Title}, AuthorId: {AuthorId}, Year: {Year}", title, authorId, publicationYear);

                if (pageNumber < 1) pageNumber = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 10;

                var result = await _bookService.FilterBooksAsync(title, authorId, publicationYear, pageNumber, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error filtering books");
                return StatusCode(500, ApiResponse<object>.ErrorResult("An error occurred while filtering books"));
            }
        }

        /// <summary>
        /// Search books by title
        /// </summary>
        /// <param name="searchTerm">Search term</param>
        /// <returns>Matching books</returns>
        [HttpGet("search")]
        [ProducesResponseType(typeof(ApiResponse<List<BookListDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<List<BookListDto>>>> SearchBooks([FromQuery] string searchTerm)
        {
            try
            {
                _logger.LogInformation("Searching books with term: {SearchTerm}", searchTerm);

                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    return BadRequest(ApiResponse<object>.ErrorResult("Search term is required"));
                }

                var result = await _bookService.SearchBooksAsync(searchTerm);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching books with term: {SearchTerm}", searchTerm);
                return StatusCode(500, ApiResponse<object>.ErrorResult("An error occurred while searching books"));
            }
        }

        /// <summary>
        /// Get books by author
        /// </summary>
        /// <param name="authorId">Author ID</param>
        /// <returns>Books by the specified author</returns>
        [HttpGet("by-author/{authorId}")]
        [ProducesResponseType(typeof(ApiResponse<List<BookListDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<List<BookListDto>>>> GetBooksByAuthor(int authorId)
        {
            try
            {
                _logger.LogInformation("Getting books by author ID: {AuthorId}", authorId);

                var result = await _bookService.GetBooksByAuthorAsync(authorId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting books by author ID: {AuthorId}", authorId);
                return StatusCode(500, ApiResponse<object>.ErrorResult("An error occurred while retrieving books by author"));
            }
        }
    }
}
