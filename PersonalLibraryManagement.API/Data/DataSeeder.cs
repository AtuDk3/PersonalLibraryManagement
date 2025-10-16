using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PersonalLibraryManagement.API.Models;

namespace PersonalLibraryManagement.API.Data
{
    /// <summary>
    /// Service for seeding initial data into the database
    /// </summary>
    public static class DataSeeder
    {
        /// <summary>
        /// Seeds the database with initial data
        /// </summary>
        /// <param name="context">Database context</param>
        /// <param name="userManager">User manager for creating users</param>
        /// <param name="logger">Logger for logging operations</param>
        public static async Task SeedAsync(LibraryDbContext context, UserManager<ApplicationUser> userManager, ILogger logger)
        {
            try
            {
                // Ensure database is created
                await context.Database.EnsureCreatedAsync();
                logger.LogInformation("Database ensured created");

                // Seed authors if not exists
                await SeedAuthorsAsync(context, logger);

                // Seed books if not exists
                await SeedBooksAsync(context, logger);

                // Seed default admin user
                await SeedAdminUserAsync(userManager, logger);

                await context.SaveChangesAsync();
                logger.LogInformation("Database seeding completed successfully");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while seeding the database");
                throw;
            }
        }

        /// <summary>
        /// Seeds authors data
        /// </summary>
        private static async Task SeedAuthorsAsync(LibraryDbContext context, ILogger logger)
        {
            if (await context.Authors.AnyAsync())
            {
                logger.LogInformation("Authors already exist, skipping author seeding");
                return;
            }

            var authors = new List<Author>
            {
                new Author { Name = "J.K. Rowling", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Author { Name = "George Orwell", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Author { Name = "Harper Lee", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Author { Name = "F. Scott Fitzgerald", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Author { Name = "Jane Austen", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Author { Name = "Mark Twain", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Author { Name = "Charles Dickens", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Author { Name = "Ernest Hemingway", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Author { Name = "Virginia Woolf", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Author { Name = "Toni Morrison", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Author { Name = "Gabriel García Márquez", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Author { Name = "Maya Angelou", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Author { Name = "Chimamanda Ngozi Adichie", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Author { Name = "Kazuo Ishiguro", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Author { Name = "Margaret Atwood", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            };

            await context.Authors.AddRangeAsync(authors);
            await context.SaveChangesAsync();
            logger.LogInformation($"Seeded {authors.Count} authors");
        }

        /// <summary>
        /// Seeds books data
        /// </summary>
        private static async Task SeedBooksAsync(LibraryDbContext context, ILogger logger)
        {
            if (await context.Books.AnyAsync())
            {
                logger.LogInformation("Books already exist, skipping book seeding");
                return;
            }

            // Get authors for foreign key relationships
            var authors = await context.Authors.ToListAsync();
            var authorDict = authors.ToDictionary(a => a.Name, a => a.Id);

            var books = new List<Book>
            {
                // J.K. Rowling books
                new Book { Title = "Harry Potter and the Philosopher's Stone", ISBN = "978-0747532699", PublicationYear = 1997, AuthorId = authorDict["J.K. Rowling"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Book { Title = "Harry Potter and the Chamber of Secrets", ISBN = "978-0747538493", PublicationYear = 1998, AuthorId = authorDict["J.K. Rowling"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Book { Title = "Harry Potter and the Prisoner of Azkaban", ISBN = "978-0747542155", PublicationYear = 1999, AuthorId = authorDict["J.K. Rowling"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

                // George Orwell books
                new Book { Title = "1984", ISBN = "978-0451524935", PublicationYear = 1949, AuthorId = authorDict["George Orwell"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Book { Title = "Animal Farm", ISBN = "978-0451526342", PublicationYear = 1945, AuthorId = authorDict["George Orwell"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

                // Harper Lee books
                new Book { Title = "To Kill a Mockingbird", ISBN = "978-0061120084", PublicationYear = 1960, AuthorId = authorDict["Harper Lee"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Book { Title = "Go Set a Watchman", ISBN = "978-0062409850", PublicationYear = 2015, AuthorId = authorDict["Harper Lee"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

                // F. Scott Fitzgerald books
                new Book { Title = "The Great Gatsby", ISBN = "978-0743273565", PublicationYear = 1925, AuthorId = authorDict["F. Scott Fitzgerald"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Book { Title = "This Side of Paradise", ISBN = "978-0743273566", PublicationYear = 1920, AuthorId = authorDict["F. Scott Fitzgerald"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

                // Jane Austen books
                new Book { Title = "Pride and Prejudice", ISBN = "978-0141439518", PublicationYear = 1813, AuthorId = authorDict["Jane Austen"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Book { Title = "Sense and Sensibility", ISBN = "978-0141439662", PublicationYear = 1811, AuthorId = authorDict["Jane Austen"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Book { Title = "Emma", ISBN = "978-0141439587", PublicationYear = 1815, AuthorId = authorDict["Jane Austen"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

                // Mark Twain books
                new Book { Title = "The Adventures of Tom Sawyer", ISBN = "978-0486400778", PublicationYear = 1876, AuthorId = authorDict["Mark Twain"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Book { Title = "Adventures of Huckleberry Finn", ISBN = "978-0486400779", PublicationYear = 1884, AuthorId = authorDict["Mark Twain"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

                // Charles Dickens books
                new Book { Title = "A Tale of Two Cities", ISBN = "978-0486406510", PublicationYear = 1859, AuthorId = authorDict["Charles Dickens"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Book { Title = "Great Expectations", ISBN = "978-0486406511", PublicationYear = 1861, AuthorId = authorDict["Charles Dickens"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Book { Title = "Oliver Twist", ISBN = "978-0486406512", PublicationYear = 1838, AuthorId = authorDict["Charles Dickens"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

                // Ernest Hemingway books
                new Book { Title = "The Old Man and the Sea", ISBN = "978-0684801223", PublicationYear = 1952, AuthorId = authorDict["Ernest Hemingway"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Book { Title = "For Whom the Bell Tolls", ISBN = "978-0684801224", PublicationYear = 1940, AuthorId = authorDict["Ernest Hemingway"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

                // Virginia Woolf books
                new Book { Title = "Mrs. Dalloway", ISBN = "978-0156628709", PublicationYear = 1925, AuthorId = authorDict["Virginia Woolf"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Book { Title = "To the Lighthouse", ISBN = "978-0156907392", PublicationYear = 1927, AuthorId = authorDict["Virginia Woolf"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

                // Toni Morrison books
                new Book { Title = "Beloved", ISBN = "978-1400033416", PublicationYear = 1987, AuthorId = authorDict["Toni Morrison"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Book { Title = "The Bluest Eye", ISBN = "978-0307278449", PublicationYear = 1970, AuthorId = authorDict["Toni Morrison"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

                // Gabriel García Márquez books
                new Book { Title = "One Hundred Years of Solitude", ISBN = "978-0060883287", PublicationYear = 1967, AuthorId = authorDict["Gabriel García Márquez"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Book { Title = "Love in the Time of Cholera", ISBN = "978-0307389732", PublicationYear = 1985, AuthorId = authorDict["Gabriel García Márquez"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

                // Maya Angelou books
                new Book { Title = "I Know Why the Caged Bird Sings", ISBN = "978-0345514400", PublicationYear = 1969, AuthorId = authorDict["Maya Angelou"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Book { Title = "Gather Together in My Name", ISBN = "978-0345514401", PublicationYear = 1974, AuthorId = authorDict["Maya Angelou"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

                // Chimamanda Ngozi Adichie books
                new Book { Title = "Half of a Yellow Sun", ISBN = "978-0307271075", PublicationYear = 2006, AuthorId = authorDict["Chimamanda Ngozi Adichie"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Book { Title = "Americanah", ISBN = "978-0307271082", PublicationYear = 2013, AuthorId = authorDict["Chimamanda Ngozi Adichie"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

                // Kazuo Ishiguro books
                new Book { Title = "The Remains of the Day", ISBN = "978-0571258246", PublicationYear = 1989, AuthorId = authorDict["Kazuo Ishiguro"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Book { Title = "Never Let Me Go", ISBN = "978-0571258253", PublicationYear = 2005, AuthorId = authorDict["Kazuo Ishiguro"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

                // Margaret Atwood books
                new Book { Title = "The Handmaid's Tale", ISBN = "978-0385490818", PublicationYear = 1985, AuthorId = authorDict["Margaret Atwood"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Book { Title = "Alias Grace", ISBN = "978-0385490819", PublicationYear = 1996, AuthorId = authorDict["Margaret Atwood"], CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            };

            await context.Books.AddRangeAsync(books);
            await context.SaveChangesAsync();
            logger.LogInformation($"Seeded {books.Count} books");
        }

        /// <summary>
        /// Seeds default admin user
        /// </summary>
        private static async Task SeedAdminUserAsync(UserManager<ApplicationUser> userManager, ILogger logger)
        {
            var adminEmail = "admin@library.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "Admin",
                    LastName = "User",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "Admin123!");
                if (result.Succeeded)
                {
                    logger.LogInformation("Default admin user created successfully");
                }
                else
                {
                    logger.LogError("Failed to create default admin user: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
            else
            {
                logger.LogInformation("Admin user already exists");
            }
        }
    }
}
