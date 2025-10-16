using PersonalLibraryManagement.API.DTOs;
using PersonalLibraryManagement.API.Models;
using PersonalLibraryManagement.API.Repositories;

namespace PersonalLibraryManagement.API.Services
{
    /// <summary>
    /// Service implementation for Author operations
    /// </summary>
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _authorRepository;
        private readonly ILogger<AuthorService> _logger;

        public AuthorService(IAuthorRepository authorRepository, ILogger<AuthorService> logger)
        {
            _authorRepository = authorRepository;
            _logger = logger;
        }

        public async Task<PagedApiResponse<IEnumerable<AuthorDto>>> GetAllAuthorsAsync(int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                _logger.LogInformation("Getting all authors - Page: {PageNumber}, Size: {PageSize}", pageNumber, pageSize);

                var (authors, totalCount) = await _authorRepository.GetPagedAsync(pageNumber, pageSize);
                var authorDtos = authors.Select(MapToAuthorDto);

                var pagination = new PaginationInfo
                {
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalCount = totalCount
                };

                return PagedApiResponse<IEnumerable<AuthorDto>>.SuccessResult(authorDtos, pagination);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all authors");
                return new PagedApiResponse<IEnumerable<AuthorDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving authors",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<AuthorDto>> GetAuthorByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("Getting author by ID: {AuthorId}", id);

                var author = await _authorRepository.GetByIdAsync(id);
                if (author == null)
                {
                    return ApiResponse<AuthorDto>.ErrorResult($"Author with ID {id} not found");
                }

                var authorDto = MapToAuthorDto(author);
                return ApiResponse<AuthorDto>.SuccessResult(authorDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting author by ID: {AuthorId}", id);
                return ApiResponse<AuthorDto>.ErrorResult("An error occurred while retrieving the author", new List<string> { ex.Message });
            }
        }

        public async Task<ApiResponse<AuthorDto>> CreateAuthorAsync(CreateAuthorDto createAuthorDto)
        {
            try
            {
                _logger.LogInformation("Creating new author: {AuthorName}", createAuthorDto.Name);

                // Check if author with same name already exists
                var existingAuthor = await _authorRepository.GetByNameAsync(createAuthorDto.Name);
                if (existingAuthor != null)
                {
                    return ApiResponse<AuthorDto>.ErrorResult($"An author with the name '{createAuthorDto.Name}' already exists");
                }

                var author = new Author
                {
                    Name = createAuthorDto.Name
                };

                var createdAuthor = await _authorRepository.AddAsync(author);
                var authorDto = MapToAuthorDto(createdAuthor);

                _logger.LogInformation("Successfully created author with ID: {AuthorId}", createdAuthor.Id);
                return ApiResponse<AuthorDto>.SuccessResult(authorDto, "Author created successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating author: {AuthorName}", createAuthorDto.Name);
                return ApiResponse<AuthorDto>.ErrorResult("An error occurred while creating the author", new List<string> { ex.Message });
            }
        }

        public async Task<ApiResponse<AuthorDto>> UpdateAuthorAsync(int id, UpdateAuthorDto updateAuthorDto)
        {
            try
            {
                _logger.LogInformation("Updating author with ID: {AuthorId}", id);

                var existingAuthor = await _authorRepository.GetByIdAsync(id);
                if (existingAuthor == null)
                {
                    return ApiResponse<AuthorDto>.ErrorResult($"Author with ID {id} not found");
                }

                // Check if another author with same name already exists
                var authorWithSameName = await _authorRepository.GetByNameAsync(updateAuthorDto.Name);
                if (authorWithSameName != null && authorWithSameName.Id != id)
                {
                    return ApiResponse<AuthorDto>.ErrorResult($"An author with the name '{updateAuthorDto.Name}' already exists");
                }

                existingAuthor.Name = updateAuthorDto.Name;

                var updatedAuthor = await _authorRepository.UpdateAsync(existingAuthor);
                var authorDto = MapToAuthorDto(updatedAuthor);

                _logger.LogInformation("Successfully updated author with ID: {AuthorId}", id);
                return ApiResponse<AuthorDto>.SuccessResult(authorDto, "Author updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating author with ID: {AuthorId}", id);
                return ApiResponse<AuthorDto>.ErrorResult("An error occurred while updating the author", new List<string> { ex.Message });
            }
        }

        public async Task<ApiResponse<bool>> DeleteAuthorAsync(int id)
        {
            try
            {
                _logger.LogInformation("Deleting author with ID: {AuthorId}", id);

                var deleted = await _authorRepository.DeleteAsync(id);
                if (!deleted)
                {
                    return ApiResponse<bool>.ErrorResult($"Author with ID {id} not found");
                }

                _logger.LogInformation("Successfully deleted author with ID: {AuthorId}", id);
                return ApiResponse<bool>.SuccessResult(true, "Author deleted successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting author with ID: {AuthorId}", id);
                return ApiResponse<bool>.ErrorResult("An error occurred while deleting the author", new List<string> { ex.Message });
            }
        }

        public async Task<ApiResponse<IEnumerable<AuthorDto>>> SearchAuthorsAsync(string searchTerm)
        {
            try
            {
                _logger.LogInformation("Searching authors with term: {SearchTerm}", searchTerm);

                var authors = await _authorRepository.SearchByNameAsync(searchTerm);
                var authorDtos = authors.Select(MapToAuthorDto);

                return ApiResponse<IEnumerable<AuthorDto>>.SuccessResult(authorDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching authors with term: {SearchTerm}", searchTerm);
                return ApiResponse<IEnumerable<AuthorDto>>.ErrorResult("An error occurred while searching authors", new List<string> { ex.Message });
            }
        }

        private static AuthorDto MapToAuthorDto(Author author)
        {
            return new AuthorDto
            {
                Id = author.Id,
                Name = author.Name,
                BookCount = author.Books.Count,
                CreatedAt = author.CreatedAt,
                UpdatedAt = author.UpdatedAt
            };
        }
    }
}
