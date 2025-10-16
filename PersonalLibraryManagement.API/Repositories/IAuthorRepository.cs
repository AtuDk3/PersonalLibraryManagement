using PersonalLibraryManagement.API.Models;

namespace PersonalLibraryManagement.API.Repositories
{
    /// <summary>
    /// Repository interface for Author operations
    /// </summary>
    public interface IAuthorRepository
    {
        /// <summary>
        /// Get all authors
        /// </summary>
        /// <returns>Collection of authors</returns>
        Task<IEnumerable<Author>> GetAllAsync();

        /// <summary>
        /// Get author by ID
        /// </summary>
        /// <param name="id">Author ID</param>
        /// <returns>Author if found, null otherwise</returns>
        Task<Author?> GetByIdAsync(int id);

        /// <summary>
        /// Get author by name
        /// </summary>
        /// <param name="name">Author name</param>
        /// <returns>Author if found, null otherwise</returns>
        Task<Author?> GetByNameAsync(string name);

        /// <summary>
        /// Add a new author
        /// </summary>
        /// <param name="author">Author to add</param>
        /// <returns>Added author</returns>
        Task<Author> AddAsync(Author author);

        /// <summary>
        /// Update an existing author
        /// </summary>
        /// <param name="author">Author to update</param>
        /// <returns>Updated author</returns>
        Task<Author> UpdateAsync(Author author);

        /// <summary>
        /// Delete an author
        /// </summary>
        /// <param name="id">Author ID to delete</param>
        /// <returns>True if deleted, false otherwise</returns>
        Task<bool> DeleteAsync(int id);

        /// <summary>
        /// Check if author exists
        /// </summary>
        /// <param name="id">Author ID</param>
        /// <returns>True if exists, false otherwise</returns>
        Task<bool> ExistsAsync(int id);

        /// <summary>
        /// Get authors with pagination
        /// </summary>
        /// <param name="pageNumber">Page number</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>Paginated authors</returns>
        Task<(IEnumerable<Author> Authors, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize);

        /// <summary>
        /// Search authors by name
        /// </summary>
        /// <param name="searchTerm">Search term</param>
        /// <returns>Matching authors</returns>
        Task<IEnumerable<Author>> SearchByNameAsync(string searchTerm);
    }
}
