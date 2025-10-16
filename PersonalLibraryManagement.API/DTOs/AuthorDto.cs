using System.ComponentModel.DataAnnotations;

namespace PersonalLibraryManagement.API.DTOs
{
    /// <summary>
    /// Data Transfer Object for Author creation
    /// </summary>
    public class CreateAuthorDto
    {
        /// <summary>
        /// Name of the author
        /// </summary>
        [Required(ErrorMessage = "Author name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Author name must be between 2 and 100 characters")]
        public string Name { get; set; } = string.Empty;
    }

    /// <summary>
    /// Data Transfer Object for Author updates
    /// </summary>
    public class UpdateAuthorDto
    {
        /// <summary>
        /// Name of the author
        /// </summary>
        [Required(ErrorMessage = "Author name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Author name must be between 2 and 100 characters")]
        public string Name { get; set; } = string.Empty;
    }

    /// <summary>
    /// Data Transfer Object for Author responses
    /// </summary>
    public class AuthorDto
    {
        /// <summary>
        /// Unique identifier for the author
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Name of the author
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Number of books by this author
        /// </summary>
        public int BookCount { get; set; }

        /// <summary>
        /// Date when the author record was created
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Date when the author record was last updated
        /// </summary>
        public DateTime UpdatedAt { get; set; }
    }
}
