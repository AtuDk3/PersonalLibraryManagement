using System.ComponentModel.DataAnnotations;

namespace PersonalLibraryManagement.Web.Models
{
    public class BookViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Book title is required")]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Book title must be between 1 and 200 characters")]
        public string Title { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "ISBN must not exceed 20 characters")]
        public string? ISBN { get; set; }

        [Range(1000, 2100, ErrorMessage = "Publication year must be between 1000 and 2100")]
        public int? PublicationYear { get; set; }

        [Required(ErrorMessage = "Author is required")]
        public int AuthorId { get; set; }

        public string AuthorName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class CreateBookViewModel
    {
        [Required(ErrorMessage = "Book title is required")]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Book title must be between 1 and 200 characters")]
        public string Title { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "ISBN must not exceed 20 characters")]
        public string? ISBN { get; set; }

        [Range(1000, 2100, ErrorMessage = "Publication year must be between 1000 and 2100")]
        public int? PublicationYear { get; set; }

        [Required(ErrorMessage = "Author is required")]
        public int AuthorId { get; set; }
    }

    public class BookListViewModel
    {
        public List<BookViewModel> Books { get; set; } = new List<BookViewModel>();
        public List<AuthorViewModel> Authors { get; set; } = new List<AuthorViewModel>();
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }
        public string? SearchTerm { get; set; }
        public string? FilterTitle { get; set; }
        public int? FilterAuthorId { get; set; }
        public int? FilterYear { get; set; }
    }

    public class BookDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? ISBN { get; set; }
        public int? PublicationYear { get; set; }
        public int AuthorId { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public AuthorDto Author { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class AuthorDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int BookCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
