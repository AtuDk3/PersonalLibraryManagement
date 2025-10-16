using PersonalLibraryManagement.API.DTOs;
using PersonalLibraryManagement.API.Models;
using PersonalLibraryManagement.API.Repositories;

namespace PersonalLibraryManagement.API.Services
{
    /// <summary>
    /// Service implementation for Book operations
    /// </summary>
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IAuthorRepository _authorRepository;
        private readonly ILogger<BookService> _logger;

        public BookService(
            IBookRepository bookRepository,
            IAuthorRepository authorRepository,
            ILogger<BookService> logger)
        {
            _bookRepository = bookRepository;
            _authorRepository = authorRepository;
            _logger = logger;
        }

        public async Task<PagedApiResponse<List<BookListDto>>> GetAllBooksAsync(int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                _logger.LogInformation("Getting all books - Page: {PageNumber}, Size: {PageSize}", pageNumber, pageSize);

                var (books, totalCount) = await _bookRepository.GetPagedAsync(pageNumber, pageSize);
                var bookDtos = books.Select(MapToBookListDto).ToList();

                var pagination = new PaginationInfo
                {
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalCount = totalCount
                };

                return PagedApiResponse<List<BookListDto>>.SuccessResult(bookDtos, pagination);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all books");
                return new PagedApiResponse<List<BookListDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving books",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<BookDto>> GetBookByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("Getting book by ID: {BookId}", id);

                var book = await _bookRepository.GetByIdAsync(id);
                if (book == null)
                {
                    return ApiResponse<BookDto>.ErrorResult($"Book with ID {id} not found");
                }

                var bookDto = MapToBookDto(book);
                return ApiResponse<BookDto>.SuccessResult(bookDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting book by ID: {BookId}", id);
                return ApiResponse<BookDto>.ErrorResult("An error occurred while retrieving the book", new List<string> { ex.Message });
            }
        }

        public async Task<ApiResponse<BookDto>> CreateBookAsync(CreateBookDto createBookDto)
        {
            try
            {
                _logger.LogInformation("Creating new book: {BookTitle}", createBookDto.Title);

                // Validate author exists
                var authorExists = await _authorRepository.ExistsAsync(createBookDto.AuthorId);
                if (!authorExists)
                {
                    return ApiResponse<BookDto>.ErrorResult($"Author with ID {createBookDto.AuthorId} not found");
                }

                // Check ISBN uniqueness if provided
                if (!string.IsNullOrWhiteSpace(createBookDto.ISBN))
                {
                    var isbnExists = await _bookRepository.IsbnExistsAsync(createBookDto.ISBN);
                    if (isbnExists)
                    {
                        return ApiResponse<BookDto>.ErrorResult($"A book with ISBN {createBookDto.ISBN} already exists");
                    }
                }

                var book = new Book
                {
                    Title = createBookDto.Title,
                    ISBN = createBookDto.ISBN,
                    PublicationYear = createBookDto.PublicationYear,
                    AuthorId = createBookDto.AuthorId
                };

                var createdBook = await _bookRepository.AddAsync(book);
                var bookDto = MapToBookDto(createdBook);

                _logger.LogInformation("Successfully created book with ID: {BookId}", createdBook.Id);
                return ApiResponse<BookDto>.SuccessResult(bookDto, "Book created successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating book: {BookTitle}", createBookDto.Title);
                return ApiResponse<BookDto>.ErrorResult("An error occurred while creating the book", new List<string> { ex.Message });
            }
        }

        public async Task<ApiResponse<BookDto>> UpdateBookAsync(int id, UpdateBookDto updateBookDto)
        {
            try
            {
                _logger.LogInformation("Updating book with ID: {BookId}", id);

                var existingBook = await _bookRepository.GetByIdAsync(id);
                if (existingBook == null)
                {
                    return ApiResponse<BookDto>.ErrorResult($"Book with ID {id} not found");
                }

                // Validate author exists
                var authorExists = await _authorRepository.ExistsAsync(updateBookDto.AuthorId);
                if (!authorExists)
                {
                    return ApiResponse<BookDto>.ErrorResult($"Author with ID {updateBookDto.AuthorId} not found");
                }

                // Check ISBN uniqueness if provided
                if (!string.IsNullOrWhiteSpace(updateBookDto.ISBN))
                {
                    var isbnExists = await _bookRepository.IsbnExistsAsync(updateBookDto.ISBN, id);
                    if (isbnExists)
                    {
                        return ApiResponse<BookDto>.ErrorResult($"A book with ISBN {updateBookDto.ISBN} already exists");
                    }
                }

                existingBook.Title = updateBookDto.Title;
                existingBook.ISBN = updateBookDto.ISBN;
                existingBook.PublicationYear = updateBookDto.PublicationYear;
                existingBook.AuthorId = updateBookDto.AuthorId;

                var updatedBook = await _bookRepository.UpdateAsync(existingBook);
                var bookDto = MapToBookDto(updatedBook);

                _logger.LogInformation("Successfully updated book with ID: {BookId}", id);
                return ApiResponse<BookDto>.SuccessResult(bookDto, "Book updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating book with ID: {BookId}", id);
                return ApiResponse<BookDto>.ErrorResult("An error occurred while updating the book", new List<string> { ex.Message });
            }
        }

        public async Task<ApiResponse<bool>> DeleteBookAsync(int id)
        {
            try
            {
                _logger.LogInformation("Deleting book with ID: {BookId}", id);

                var deleted = await _bookRepository.DeleteAsync(id);
                if (!deleted)
                {
                    return ApiResponse<bool>.ErrorResult($"Book with ID {id} not found");
                }

                _logger.LogInformation("Successfully deleted book with ID: {BookId}", id);
                return ApiResponse<bool>.SuccessResult(true, "Book deleted successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting book with ID: {BookId}", id);
                return ApiResponse<bool>.ErrorResult("An error occurred while deleting the book", new List<string> { ex.Message });
            }
        }

        public async Task<PagedApiResponse<List<BookListDto>>> FilterBooksAsync(
            string? title = null,
            int? authorId = null,
            int? publicationYear = null,
            int pageNumber = 1,
            int pageSize = 10)
        {
            try
            {
                _logger.LogInformation("Filtering books - Title: {Title}, AuthorId: {AuthorId}, Year: {Year}", title, authorId, publicationYear);

                var (books, totalCount) = await _bookRepository.FilterAsync(title, authorId, publicationYear, pageNumber, pageSize);
                var bookDtos = books.Select(MapToBookListDto).ToList();

                var pagination = new PaginationInfo
                {
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalCount = totalCount
                };

                return PagedApiResponse<List<BookListDto>>.SuccessResult(bookDtos, pagination);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error filtering books");
                return new PagedApiResponse<List<BookListDto>>
                {
                    Success = false,
                    Message = "An error occurred while filtering books",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<List<BookListDto>>> SearchBooksAsync(string searchTerm)
        {
            try
            {
                _logger.LogInformation("Searching books with term: {SearchTerm}", searchTerm);

                var books = await _bookRepository.SearchByTitleAsync(searchTerm);
                var bookDtos = books.Select(MapToBookListDto).ToList();

                return ApiResponse<List<BookListDto>>.SuccessResult(bookDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching books with term: {SearchTerm}", searchTerm);
                return ApiResponse<List<BookListDto>>.ErrorResult("An error occurred while searching books", new List<string> { ex.Message });
            }
        }

        public async Task<ApiResponse<List<BookListDto>>> GetBooksByAuthorAsync(int authorId)
        {
            try
            {
                _logger.LogInformation("Getting books by author ID: {AuthorId}", authorId);

                var books = await _bookRepository.GetByAuthorAsync(authorId);
                var bookDtos = books.Select(MapToBookListDto).ToList();

                return ApiResponse<List<BookListDto>>.SuccessResult(bookDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting books by author ID: {AuthorId}", authorId);
                return ApiResponse<List<BookListDto>>.ErrorResult("An error occurred while retrieving books by author", new List<string> { ex.Message });
            }
        }

        private static BookDto MapToBookDto(Book book)
        {
            if (book == null)
            {
                throw new ArgumentNullException(nameof(book));
            }

            return new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                ISBN = book.ISBN,
                PublicationYear = book.PublicationYear,
                AuthorId = book.AuthorId,
                AuthorName = book.Author?.Name ?? "Unknown Author",
                Author = book.Author != null ? new AuthorDto
                {
                    Id = book.Author.Id,
                    Name = book.Author.Name,
                    BookCount = book.Author.Books?.Count ?? 0,
                    CreatedAt = book.Author.CreatedAt,
                    UpdatedAt = book.Author.UpdatedAt
                } : new AuthorDto
                {
                    Id = book.AuthorId,
                    Name = "Unknown Author",
                    BookCount = 0,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                CreatedAt = book.CreatedAt,
                UpdatedAt = book.UpdatedAt
            };
        }

        private static BookListDto MapToBookListDto(Book book)
        {
            return new BookListDto
            {
                Id = book.Id,
                Title = book.Title,
                ISBN = book.ISBN,
                PublicationYear = book.PublicationYear,
                AuthorName = book.Author?.Name ?? "Unknown Author",
                CreatedAt = book.CreatedAt
            };
        }
    }
}
