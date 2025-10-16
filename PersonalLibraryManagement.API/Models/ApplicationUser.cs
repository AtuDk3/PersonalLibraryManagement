using Microsoft.AspNetCore.Identity;

namespace PersonalLibraryManagement.API.Models
{
    /// <summary>
    /// Represents a user in the application
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        /// <summary>
        /// First name of the user
        /// </summary>
        public string? FirstName { get; set; }

        /// <summary>
        /// Last name of the user
        /// </summary>
        public string? LastName { get; set; }

        /// <summary>
        /// Date when the user account was created
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Date when the user account was last updated
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
