using System.ComponentModel.DataAnnotations;

namespace PersonalLibraryManagement.API.DTOs
{
    /// <summary>
    /// Data Transfer Object for Book creation
    /// </summary>
    public class CreateBookDto
    {
        /// <summary>
        /// Title of the book
        /// </summary>
        [Required(ErrorMessage = "Book title is required")]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Book title must be between 1 and 200 characters")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// International Standard Book Number (optional but must be unique if provided)
        /// </summary>
        [StringLength(20, ErrorMessage = "ISBN must not exceed 20 characters")]
        public string? ISBN { get; set; }

        /// <summary>
        /// Year the book was published
        /// </summary>
        [Range(1000, 2100, ErrorMessage = "Publication year must be between 1000 and 2100")]
        public int? PublicationYear { get; set; }

        /// <summary>
        /// ID of the author
        /// </summary>
        [Required(ErrorMessage = "Author ID is required")]
        public int AuthorId { get; set; }
    }

    /// <summary>
    /// Data Transfer Object for Book updates
    /// </summary>
    public class UpdateBookDto
    {
        /// <summary>
        /// Title of the book
        /// </summary>
        [Required(ErrorMessage = "Book title is required")]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Book title must be between 1 and 200 characters")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// International Standard Book Number (optional but must be unique if provided)
        /// </summary>
        [StringLength(20, ErrorMessage = "ISBN must not exceed 20 characters")]
        public string? ISBN { get; set; }

        /// <summary>
        /// Year the book was published
        /// </summary>
        [Range(1000, 2100, ErrorMessage = "Publication year must be between 1000 and 2100")]
        public int? PublicationYear { get; set; }

        /// <summary>
        /// ID of the author
        /// </summary>
        [Required(ErrorMessage = "Author ID is required")]
        public int AuthorId { get; set; }
    }

    /// <summary>
    /// Data Transfer Object for Book responses
    /// </summary>
    public class BookDto
    {
        /// <summary>
        /// Unique identifier for the book
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Title of the book
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// International Standard Book Number
        /// </summary>
        public string? ISBN { get; set; }

        /// <summary>
        /// Year the book was published
        /// </summary>
        public int? PublicationYear { get; set; }

        /// <summary>
        /// Author ID
        /// </summary>
        public int AuthorId { get; set; }

        /// <summary>
        /// Author name
        /// </summary>
        public string AuthorName { get; set; } = string.Empty;

        /// <summary>
        /// Author information
        /// </summary>
        public AuthorDto Author { get; set; } = null!;

        /// <summary>
        /// Date when the book record was created
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Date when the book record was last updated
        /// </summary>
        public DateTime UpdatedAt { get; set; }
    }

    /// <summary>
    /// Data Transfer Object for Book list responses (without full author details)
    /// </summary>
    public class BookListDto
    {
        /// <summary>
        /// Unique identifier for the book
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Title of the book
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// International Standard Book Number
        /// </summary>
        public string? ISBN { get; set; }

        /// <summary>
        /// Year the book was published
        /// </summary>
        public int? PublicationYear { get; set; }

        /// <summary>
        /// Author name
        /// </summary>
        public string AuthorName { get; set; } = string.Empty;

        /// <summary>
        /// Date when the book record was created
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
