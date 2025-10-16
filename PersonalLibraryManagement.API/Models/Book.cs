using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PersonalLibraryManagement.API.Models
{
    /// <summary>
    /// Represents a book in the library system
    /// </summary>
    public class Book
    {
        /// <summary>
        /// Unique identifier for the book
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Title of the book
        /// </summary>
        [Required]
        [StringLength(200, MinimumLength = 1)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// International Standard Book Number (optional but must be unique if provided)
        /// </summary>
        [StringLength(20)]
        public string? ISBN { get; set; }

        /// <summary>
        /// Year the book was published
        /// </summary>
        [Range(1000, 2100, ErrorMessage = "Publication year must be between 1000 and 2100")]
        public int? PublicationYear { get; set; }

        /// <summary>
        /// Foreign key to the Author table
        /// </summary>
        [Required]
        public int AuthorId { get; set; }

        /// <summary>
        /// Navigation property to the Author
        /// </summary>
        [ForeignKey("AuthorId")]
        [JsonIgnore]
        public virtual Author Author { get; set; } = null!;

        /// <summary>
        /// Date when the book record was created
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Date when the book record was last updated
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
