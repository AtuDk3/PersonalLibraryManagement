using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalLibraryManagement.API.DTOs;
using PersonalLibraryManagement.API.Services;

namespace PersonalLibraryManagement.API.Controllers
{
    /// <summary>
    /// Controller for managing authors
    /// </summary>
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class AuthorsController : ControllerBase
    {
        private readonly IAuthorService _authorService;
        private readonly ILogger<AuthorsController> _logger;

        public AuthorsController(IAuthorService authorService, ILogger<AuthorsController> logger)
        {
            _authorService = authorService;
            _logger = logger;
        }

        /// <summary>
        /// Get all authors with pagination
        /// </summary>
        /// <param name="pageNumber">Page number (default: 1)</param>
        /// <param name="pageSize">Page size (default: 10)</param>
        /// <returns>Paginated list of authors</returns>
        [HttpGet]
        [ProducesResponseType(typeof(PagedApiResponse<IEnumerable<AuthorDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PagedApiResponse<IEnumerable<AuthorDto>>>> GetAuthors(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                _logger.LogInformation("Getting authors - Page: {PageNumber}, Size: {PageSize}", pageNumber, pageSize);

                if (pageNumber < 1) pageNumber = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 10;

                var result = await _authorService.GetAllAuthorsAsync(pageNumber, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting authors");
                return StatusCode(500, ApiResponse<object>.ErrorResult("An error occurred while retrieving authors"));
            }
        }

        /// <summary>
        /// Get an author by ID
        /// </summary>
        /// <param name="id">Author ID</param>
        /// <returns>Author details</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<AuthorDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<AuthorDto>>> GetAuthor(int id)
        {
            try
            {
                _logger.LogInformation("Getting author with ID: {AuthorId}", id);

                var result = await _authorService.GetAuthorByIdAsync(id);
                if (!result.Success)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting author with ID: {AuthorId}", id);
                return StatusCode(500, ApiResponse<object>.ErrorResult("An error occurred while retrieving the author"));
            }
        }

        /// <summary>
        /// Create a new author
        /// </summary>
        /// <param name="createAuthorDto">Author creation data</param>
        /// <returns>Created author</returns>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<AuthorDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<AuthorDto>>> CreateAuthor([FromBody] CreateAuthorDto createAuthorDto)
        {
            try
            {
                _logger.LogInformation("Creating new author: {AuthorName}", createAuthorDto.Name);

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return BadRequest(ApiResponse<object>.ErrorResult("Validation failed", errors));
                }

                var result = await _authorService.CreateAuthorAsync(createAuthorDto);
                if (!result.Success)
                {
                    return BadRequest(result);
                }

                return CreatedAtAction(nameof(GetAuthor), new { id = result.Data!.Id }, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating author: {AuthorName}", createAuthorDto.Name);
                return StatusCode(500, ApiResponse<object>.ErrorResult("An error occurred while creating the author"));
            }
        }

        /// <summary>
        /// Update an existing author
        /// </summary>
        /// <param name="id">Author ID</param>
        /// <param name="updateAuthorDto">Author update data</param>
        /// <returns>Updated author</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<AuthorDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<AuthorDto>>> UpdateAuthor(int id, [FromBody] UpdateAuthorDto updateAuthorDto)
        {
            try
            {
                _logger.LogInformation("Updating author with ID: {AuthorId}", id);

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return BadRequest(ApiResponse<object>.ErrorResult("Validation failed", errors));
                }

                var result = await _authorService.UpdateAuthorAsync(id, updateAuthorDto);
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
                _logger.LogError(ex, "Error updating author with ID: {AuthorId}", id);
                return StatusCode(500, ApiResponse<object>.ErrorResult("An error occurred while updating the author"));
            }
        }

        /// <summary>
        /// Delete an author
        /// </summary>
        /// <param name="id">Author ID</param>
        /// <returns>Success status</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteAuthor(int id)
        {
            try
            {
                _logger.LogInformation("Deleting author with ID: {AuthorId}", id);

                var result = await _authorService.DeleteAuthorAsync(id);
                if (!result.Success)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting author with ID: {AuthorId}", id);
                return StatusCode(500, ApiResponse<object>.ErrorResult("An error occurred while deleting the author"));
            }
        }

        /// <summary>
        /// Search authors by name
        /// </summary>
        /// <param name="searchTerm">Search term</param>
        /// <returns>Matching authors</returns>
        [HttpGet("search")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<AuthorDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<AuthorDto>>>> SearchAuthors([FromQuery] string searchTerm)
        {
            try
            {
                _logger.LogInformation("Searching authors with term: {SearchTerm}", searchTerm);

                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    return BadRequest(ApiResponse<object>.ErrorResult("Search term is required"));
                }

                var result = await _authorService.SearchAuthorsAsync(searchTerm);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching authors with term: {SearchTerm}", searchTerm);
                return StatusCode(500, ApiResponse<object>.ErrorResult("An error occurred while searching authors"));
            }
        }
    }
}
