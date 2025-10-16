using PersonalLibraryManagement.API.Models;

namespace PersonalLibraryManagement.API.Repositories
{
    /// <summary>
    /// Repository interface for Book operations
    /// </summary>
    public interface IBookRepository
    {
        /// <summary>
        /// Get all books
        /// </summary>
        /// <returns>Collection of books</returns>
        Task<IEnumerable<Book>> GetAllAsync();

        /// <summary>
        /// Get book by ID
        /// </summary>
        /// <param name="id">Book ID</param>
        /// <returns>Book if found, null otherwise</returns>
        Task<Book?> GetByIdAsync(int id);

        /// <summary>
        /// Get book by ISBN
        /// </summary>
        /// <param name="isbn">Book ISBN</param>
        /// <returns>Book if found, null otherwise</returns>
        Task<Book?> GetByIsbnAsync(string isbn);

        /// <summary>
        /// Add a new book
        /// </summary>
        /// <param name="book">Book to add</param>
        /// <returns>Added book</returns>
        Task<Book> AddAsync(Book book);

        /// <summary>
        /// Update an existing book
        /// </summary>
        /// <param name="book">Book to update</param>
        /// <returns>Updated book</returns>
        Task<Book> UpdateAsync(Book book);

        /// <summary>
        /// Delete a book
        /// </summary>
        /// <param name="id">Book ID to delete</param>
        /// <returns>True if deleted, false otherwise</returns>
        Task<bool> DeleteAsync(int id);

        /// <summary>
        /// Check if book exists
        /// </summary>
        /// <param name="id">Book ID</param>
        /// <returns>True if exists, false otherwise</returns>
        Task<bool> ExistsAsync(int id);

        /// <summary>
        /// Check if ISBN exists
        /// </summary>
        /// <param name="isbn">ISBN to check</param>
        /// <param name="excludeId">Book ID to exclude from check (for updates)</param>
        /// <returns>True if exists, false otherwise</returns>
        Task<bool> IsbnExistsAsync(string isbn, int? excludeId = null);

        /// <summary>
        /// Get books with pagination
        /// </summary>
        /// <param name="pageNumber">Page number</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>Paginated books</returns>
        Task<(IEnumerable<Book> Books, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize);

        /// <summary>
        /// Search books by title
        /// </summary>
        /// <param name="searchTerm">Search term</param>
        /// <returns>Matching books</returns>
        Task<IEnumerable<Book>> SearchByTitleAsync(string searchTerm);

        /// <summary>
        /// Get books by author
        /// </summary>
        /// <param name="authorId">Author ID</param>
        /// <returns>Books by the author</returns>
        Task<IEnumerable<Book>> GetByAuthorAsync(int authorId);

        /// <summary>
        /// Filter books by multiple criteria
        /// </summary>
        /// <param name="title">Title filter (optional)</param>
        /// <param name="authorId">Author ID filter (optional)</param>
        /// <param name="publicationYear">Publication year filter (optional)</param>
        /// <param name="pageNumber">Page number</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>Filtered and paginated books</returns>
        Task<(IEnumerable<Book> Books, int TotalCount)> FilterAsync(
            string? title = null,
            int? authorId = null,
            int? publicationYear = null,
            int pageNumber = 1,
            int pageSize = 10);
    }
}
