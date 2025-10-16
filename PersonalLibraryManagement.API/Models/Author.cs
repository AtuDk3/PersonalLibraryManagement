using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PersonalLibraryManagement.API.Models
{
    /// <summary>
    /// Represents an author in the library system
    /// </summary>
    public class Author
    {
        /// <summary>
        /// Unique identifier for the author
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Name of the author
        /// </summary>
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Collection of books written by this author
        /// </summary>
        [JsonIgnore]
        public virtual ICollection<Book> Books { get; set; } = new List<Book>();

        /// <summary>
        /// Date when the author record was created
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Date when the author record was last updated
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
