using PersonalLibraryManagement.API.DTOs;

namespace PersonalLibraryManagement.API.Services
{
    /// <summary>
    /// Service interface for Book operations
    /// </summary>
    public interface IBookService
    {
        /// <summary>
        /// Get all books with pagination
        /// </summary>
        /// <param name="pageNumber">Page number</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>Paginated books</returns>
        Task<PagedApiResponse<List<BookListDto>>> GetAllBooksAsync(int pageNumber = 1, int pageSize = 10);

        /// <summary>
        /// Get book by ID
        /// </summary>
        /// <param name="id">Book ID</param>
        /// <returns>Book details</returns>
        Task<ApiResponse<BookDto>> GetBookByIdAsync(int id);

        /// <summary>
        /// Create a new book
        /// </summary>
        /// <param name="createBookDto">Book creation data</param>
        /// <returns>Created book</returns>
        Task<ApiResponse<BookDto>> CreateBookAsync(CreateBookDto createBookDto);

        /// <summary>
        /// Update an existing book
        /// </summary>
        /// <param name="id">Book ID</param>
        /// <param name="updateBookDto">Book update data</param>
        /// <returns>Updated book</returns>
        Task<ApiResponse<BookDto>> UpdateBookAsync(int id, UpdateBookDto updateBookDto);

        /// <summary>
        /// Delete a book
        /// </summary>
        /// <param name="id">Book ID</param>
        /// <returns>Success status</returns>
        Task<ApiResponse<bool>> DeleteBookAsync(int id);

        /// <summary>
        /// Filter books by multiple criteria
        /// </summary>
        /// <param name="title">Title filter</param>
        /// <param name="authorId">Author ID filter</param>
        /// <param name="publicationYear">Publication year filter</param>
        /// <param name="pageNumber">Page number</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>Filtered books</returns>
        Task<PagedApiResponse<List<BookListDto>>> FilterBooksAsync(
            string? title = null,
            int? authorId = null,
            int? publicationYear = null,
            int pageNumber = 1,
            int pageSize = 10);

        /// <summary>
        /// Search books by title
        /// </summary>
        /// <param name="searchTerm">Search term</param>
        /// <returns>Matching books</returns>
        Task<ApiResponse<List<BookListDto>>> SearchBooksAsync(string searchTerm);

        /// <summary>
        /// Get books by author
        /// </summary>
        /// <param name="authorId">Author ID</param>
        /// <returns>Books by author</returns>
        Task<ApiResponse<List<BookListDto>>> GetBooksByAuthorAsync(int authorId);
    }
}
