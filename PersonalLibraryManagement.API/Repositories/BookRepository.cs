using Microsoft.EntityFrameworkCore;
using PersonalLibraryManagement.API.Data;
using PersonalLibraryManagement.API.Models;

namespace PersonalLibraryManagement.API.Repositories
{
    /// <summary>
    /// Repository implementation for Book operations
    /// </summary>
    public class BookRepository : IBookRepository
    {
        private readonly LibraryDbContext _context;
        private readonly ILogger<BookRepository> _logger;

        public BookRepository(LibraryDbContext context, ILogger<BookRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            try
            {
                _logger.LogInformation("Retrieving all books");
                return await _context.Books
                    .Include(b => b.Author)
                    .OrderBy(b => b.Title)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all books");
                throw;
            }
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("Retrieving book with ID: {BookId}", id);
                return await _context.Books
                    .Include(b => b.Author)
                    .FirstOrDefaultAsync(b => b.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving book with ID: {BookId}", id);
                throw;
            }
        }

        public async Task<Book?> GetByIsbnAsync(string isbn)
        {
            try
            {
                _logger.LogInformation("Retrieving book with ISBN: {ISBN}", isbn);
                return await _context.Books
                    .Include(b => b.Author)
                    .FirstOrDefaultAsync(b => b.ISBN == isbn);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving book with ISBN: {ISBN}", isbn);
                throw;
            }
        }

        public async Task<Book> AddAsync(Book book)
        {
            try
            {
                _logger.LogInformation("Adding new book: {BookTitle}", book.Title);
                book.CreatedAt = DateTime.UtcNow;
                book.UpdatedAt = DateTime.UtcNow;

                _context.Books.Add(book);
                await _context.SaveChangesAsync();

                // Reload the book with Author navigation property
                var reloadedBook = await _context.Books
                    .Include(b => b.Author)
                    .FirstOrDefaultAsync(b => b.Id == book.Id);

                _logger.LogInformation("Successfully added book with ID: {BookId}", book.Id);
                return reloadedBook ?? book;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding book: {BookTitle}", book.Title);
                throw;
            }
        }

        public async Task<Book> UpdateAsync(Book book)
        {
            try
            {
                _logger.LogInformation("Updating book with ID: {BookId}", book.Id);
                book.UpdatedAt = DateTime.UtcNow;

                _context.Books.Update(book);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Successfully updated book with ID: {BookId}", book.Id);
                return book;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating book with ID: {BookId}", book.Id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                _logger.LogInformation("Deleting book with ID: {BookId}", id);
                var book = await _context.Books.FindAsync(id);
                if (book == null)
                {
                    _logger.LogWarning("Book with ID: {BookId} not found for deletion", id);
                    return false;
                }

                _context.Books.Remove(book);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Successfully deleted book with ID: {BookId}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting book with ID: {BookId}", id);
                throw;
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            try
            {
                return await _context.Books.AnyAsync(b => b.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if book exists with ID: {BookId}", id);
                throw;
            }
        }

        public async Task<bool> IsbnExistsAsync(string isbn, int? excludeId = null)
        {
            try
            {
                var query = _context.Books.Where(b => b.ISBN == isbn);
                if (excludeId.HasValue)
                {
                    query = query.Where(b => b.Id != excludeId.Value);
                }
                return await query.AnyAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if ISBN exists: {ISBN}", isbn);
                throw;
            }
        }

        public async Task<(IEnumerable<Book> Books, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize)
        {
            try
            {
                _logger.LogInformation("Retrieving books - Page: {PageNumber}, Size: {PageSize}", pageNumber, pageSize);

                var query = _context.Books
                    .Include(b => b.Author)
                    .OrderBy(b => b.Title);

                var totalCount = await query.CountAsync();
                var books = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return (books, totalCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving paged books - Page: {PageNumber}, Size: {PageSize}", pageNumber, pageSize);
                throw;
            }
        }

        public async Task<IEnumerable<Book>> SearchByTitleAsync(string searchTerm)
        {
            try
            {
                _logger.LogInformation("Searching books with title term: {SearchTerm}", searchTerm);
                return await _context.Books
                    .Include(b => b.Author)
                    .Where(b => b.Title.ToLower().Contains(searchTerm.ToLower()))
                    .OrderBy(b => b.Title)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching books with title term: {SearchTerm}", searchTerm);
                throw;
            }
        }

        public async Task<IEnumerable<Book>> GetByAuthorAsync(int authorId)
        {
            try
            {
                _logger.LogInformation("Retrieving books by author ID: {AuthorId}", authorId);
                return await _context.Books
                    .Include(b => b.Author)
                    .Where(b => b.AuthorId == authorId)
                    .OrderBy(b => b.Title)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving books by author ID: {AuthorId}", authorId);
                throw;
            }
        }

        public async Task<(IEnumerable<Book> Books, int TotalCount)> FilterAsync(
            string? title = null,
            int? authorId = null,
            int? publicationYear = null,
            int pageNumber = 1,
            int pageSize = 10)
        {
            try
            {
                _logger.LogInformation("Filtering books - Title: {Title}, AuthorId: {AuthorId}, Year: {Year}, Page: {PageNumber}, Size: {PageSize}",
                    title, authorId, publicationYear, pageNumber, pageSize);

                var query = _context.Books
                    .Include(b => b.Author)
                    .AsQueryable();

                // Apply filters
                if (!string.IsNullOrWhiteSpace(title))
                {
                    query = query.Where(b => b.Title.ToLower().Contains(title.ToLower()));
                }

                if (authorId.HasValue)
                {
                    query = query.Where(b => b.AuthorId == authorId.Value);
                }

                if (publicationYear.HasValue)
                {
                    query = query.Where(b => b.PublicationYear == publicationYear.Value);
                }

                query = query.OrderBy(b => b.Title);

                var totalCount = await query.CountAsync();
                var books = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return (books, totalCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error filtering books");
                throw;
            }
        }
    }
}
