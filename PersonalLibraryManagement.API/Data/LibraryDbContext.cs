using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PersonalLibraryManagement.API.Models;

namespace PersonalLibraryManagement.API.Data
{
    /// <summary>
    /// Database context for the Personal Library Management application
    /// </summary>
    public class LibraryDbContext : IdentityDbContext<ApplicationUser>
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// DbSet for Authors
        /// </summary>
        public DbSet<Author> Authors { get; set; }

        /// <summary>
        /// DbSet for Books
        /// </summary>
        public DbSet<Book> Books { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Author entity
            modelBuilder.Entity<Author>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => e.Name).IsUnique();
            });

            // Configure Book entity
            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.ISBN).HasMaxLength(20);
                
                // Configure unique constraint for ISBN (only if not null)
                entity.HasIndex(e => e.ISBN)
                    .IsUnique()
                    .HasFilter("[ISBN] IS NOT NULL");

                // Configure foreign key relationship
                entity.HasOne(e => e.Author)
                    .WithMany(a => a.Books)
                    .HasForeignKey(e => e.AuthorId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

        }

    }
}
