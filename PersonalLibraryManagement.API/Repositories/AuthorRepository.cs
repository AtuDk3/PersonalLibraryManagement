using Microsoft.EntityFrameworkCore;
using PersonalLibraryManagement.API.Data;
using PersonalLibraryManagement.API.Models;

namespace PersonalLibraryManagement.API.Repositories
{
    /// <summary>
    /// Repository implementation for Author operations
    /// </summary>
    public class AuthorRepository : IAuthorRepository
    {
        private readonly LibraryDbContext _context;
        private readonly ILogger<AuthorRepository> _logger;

        public AuthorRepository(LibraryDbContext context, ILogger<AuthorRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Author>> GetAllAsync()
        {
            try
            {
                _logger.LogInformation("Retrieving all authors");
                return await _context.Authors
                    .Include(a => a.Books)
                    .OrderBy(a => a.Name)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all authors");
                throw;
            }
        }

        public async Task<Author?> GetByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("Retrieving author with ID: {AuthorId}", id);
                return await _context.Authors
                    .Include(a => a.Books)
                    .FirstOrDefaultAsync(a => a.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving author with ID: {AuthorId}", id);
                throw;
            }
        }

        public async Task<Author?> GetByNameAsync(string name)
        {
            try
            {
                _logger.LogInformation("Retrieving author with name: {AuthorName}", name);
                return await _context.Authors
                    .Include(a => a.Books)
                    .FirstOrDefaultAsync(a => a.Name.ToLower() == name.ToLower());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving author with name: {AuthorName}", name);
                throw;
            }
        }

        public async Task<Author> AddAsync(Author author)
        {
            try
            {
                _logger.LogInformation("Adding new author: {AuthorName}", author.Name);
                author.CreatedAt = DateTime.UtcNow;
                author.UpdatedAt = DateTime.UtcNow;

                _context.Authors.Add(author);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Successfully added author with ID: {AuthorId}", author.Id);
                return author;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding author: {AuthorName}", author.Name);
                throw;
            }
        }

        public async Task<Author> UpdateAsync(Author author)
        {
            try
            {
                _logger.LogInformation("Updating author with ID: {AuthorId}", author.Id);
                author.UpdatedAt = DateTime.UtcNow;

                _context.Authors.Update(author);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Successfully updated author with ID: {AuthorId}", author.Id);
                return author;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating author with ID: {AuthorId}", author.Id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                _logger.LogInformation("Deleting author with ID: {AuthorId}", id);
                var author = await _context.Authors.FindAsync(id);
                if (author == null)
                {
                    _logger.LogWarning("Author with ID: {AuthorId} not found for deletion", id);
                    return false;
                }

                _context.Authors.Remove(author);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Successfully deleted author with ID: {AuthorId}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting author with ID: {AuthorId}", id);
                throw;
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            try
            {
                return await _context.Authors.AnyAsync(a => a.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if author exists with ID: {AuthorId}", id);
                throw;
            }
        }

        public async Task<(IEnumerable<Author> Authors, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize)
        {
            try
            {
                _logger.LogInformation("Retrieving authors - Page: {PageNumber}, Size: {PageSize}", pageNumber, pageSize);

                var query = _context.Authors
                    .Include(a => a.Books)
                    .OrderBy(a => a.Name);

                var totalCount = await query.CountAsync();
                var authors = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return (authors, totalCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving paged authors - Page: {PageNumber}, Size: {PageSize}", pageNumber, pageSize);
                throw;
            }
        }

        public async Task<IEnumerable<Author>> SearchByNameAsync(string searchTerm)
        {
            try
            {
                _logger.LogInformation("Searching authors with term: {SearchTerm}", searchTerm);
                return await _context.Authors
                    .Include(a => a.Books)
                    .Where(a => a.Name.ToLower().Contains(searchTerm.ToLower()))
                    .OrderBy(a => a.Name)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching authors with term: {SearchTerm}", searchTerm);
                throw;
            }
        }
    }
}
