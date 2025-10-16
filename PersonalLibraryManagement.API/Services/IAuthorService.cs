using PersonalLibraryManagement.API.DTOs;

namespace PersonalLibraryManagement.API.Services
{
    /// <summary>
    /// Service interface for Author operations
    /// </summary>
    public interface IAuthorService
    {
        /// <summary>
        /// Get all authors with pagination
        /// </summary>
        /// <param name="pageNumber">Page number</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>Paginated authors</returns>
        Task<PagedApiResponse<IEnumerable<AuthorDto>>> GetAllAuthorsAsync(int pageNumber = 1, int pageSize = 10);

        /// <summary>
        /// Get author by ID
        /// </summary>
        /// <param name="id">Author ID</param>
        /// <returns>Author details</returns>
        Task<ApiResponse<AuthorDto>> GetAuthorByIdAsync(int id);

        /// <summary>
        /// Create a new author
        /// </summary>
        /// <param name="createAuthorDto">Author creation data</param>
        /// <returns>Created author</returns>
        Task<ApiResponse<AuthorDto>> CreateAuthorAsync(CreateAuthorDto createAuthorDto);

        /// <summary>
        /// Update an existing author
        /// </summary>
        /// <param name="id">Author ID</param>
        /// <param name="updateAuthorDto">Author update data</param>
        /// <returns>Updated author</returns>
        Task<ApiResponse<AuthorDto>> UpdateAuthorAsync(int id, UpdateAuthorDto updateAuthorDto);

        /// <summary>
        /// Delete an author
        /// </summary>
        /// <param name="id">Author ID</param>
        /// <returns>Success status</returns>
        Task<ApiResponse<bool>> DeleteAuthorAsync(int id);

        /// <summary>
        /// Search authors by name
        /// </summary>
        /// <param name="searchTerm">Search term</param>
        /// <returns>Matching authors</returns>
        Task<ApiResponse<IEnumerable<AuthorDto>>> SearchAuthorsAsync(string searchTerm);
    }
}
