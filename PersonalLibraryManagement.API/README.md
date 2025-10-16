# Personal Library Management Web Application

A comprehensive ASP.NET Core 8 Web API for managing personal library collections with books and authors.

## Features

- **User Authentication**: JWT-based authentication with ASP.NET Core Identity
- **Book Management**: Full CRUD operations for books with filtering and pagination
- **Author Management**: Full CRUD operations for authors
- **Database Relationships**: Many-to-One relationship between Books and Authors
- **API Documentation**: Swagger/OpenAPI documentation with authentication support
- **Logging**: Comprehensive request/response logging and exception handling
- **Validation**: Data validation with proper error responses

## Technology Stack

- **Framework**: ASP.NET Core 8.0
- **Database**: SQL Server with Entity Framework Core
- **Authentication**: ASP.NET Core Identity with JWT Bearer tokens
- **Documentation**: Swagger/OpenAPI
- **Architecture**: Repository pattern with service layer

## Getting Started

### Prerequisites

- .NET 8.0 SDK
- SQL Server (LocalDB is used by default)
- Visual Studio 2022 or VS Code

### Installation

1. Clone the repository
2. Navigate to the project directory:
   ```bash
   cd PersonalLibraryManagement.API
   ```

3. Restore packages:
   ```bash
   dotnet restore
   ```

4. Update the connection string in `appsettings.json` if needed:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PersonalLibraryManagementDb;Trusted_Connection=true;MultipleActiveResultSets=true"
     }
   }
   ```

5. Build the project:
   ```bash
   dotnet build
   ```

6. Run the application:
   ```bash
   dotnet run
   ```

7. Open your browser and navigate to `https://localhost:7000` (or the port shown in the console)

## API Endpoints

### Authentication

- `POST /api/v1/auth/register` - Register a new user
- `POST /api/v1/auth/login` - Login and get JWT token

### Books

- `GET /api/v1/books` - Get all books (paginated)
- `GET /api/v1/books/{id}` - Get book by ID
- `POST /api/v1/books` - Create a new book
- `PUT /api/v1/books/{id}` - Update a book
- `DELETE /api/v1/books/{id}` - Delete a book
- `GET /api/v1/books/filter` - Filter books by title, author, or publication year
- `GET /api/v1/books/search` - Search books by title
- `GET /api/v1/books/by-author/{authorId}` - Get books by author

### Authors

- `GET /api/v1/authors` - Get all authors (paginated)
- `GET /api/v1/authors/{id}` - Get author by ID
- `POST /api/v1/authors` - Create a new author
- `PUT /api/v1/authors/{id}` - Update an author
- `DELETE /api/v1/authors/{id}` - Delete an author
- `GET /api/v1/authors/search` - Search authors by name

## Authentication

The API uses JWT Bearer token authentication. To access protected endpoints:

1. Register a new user or use the default admin account:
   - Email: `admin@library.com`
   - Password: `Admin123!`

2. Login to get a JWT token:
   ```json
   POST /api/v1/auth/login
   {
     "email": "admin@library.com",
     "password": "Admin123!"
   }
   ```

3. Include the token in the Authorization header:
   ```
   Authorization: Bearer <your-jwt-token>
   ```

## Data Models

### Book
- `Id` (int) - Primary key
- `Title` (string, required) - Book title
- `ISBN` (string, optional, unique) - International Standard Book Number
- `PublicationYear` (int, optional) - Year of publication
- `AuthorId` (int, required) - Foreign key to Author
- `Author` (Author) - Navigation property
- `CreatedAt` (DateTime) - Creation timestamp
- `UpdatedAt` (DateTime) - Last update timestamp

### Author
- `Id` (int) - Primary key
- `Name` (string, required, unique) - Author name
- `Books` (ICollection<Book>) - Navigation property to books
- `CreatedAt` (DateTime) - Creation timestamp
- `UpdatedAt` (DateTime) - Last update timestamp

## Sample Requests

### Create an Author
```json
POST /api/v1/authors
{
  "name": "J.K. Rowling"
}
```

### Create a Book
```json
POST /api/v1/books
{
  "title": "Harry Potter and the Philosopher's Stone",
  "isbn": "978-0747532699",
  "publicationYear": 1997,
  "authorId": 1
}
```

### Filter Books
```
GET /api/v1/books/filter?title=Harry&authorId=1&pageNumber=1&pageSize=10
```

## Database Seeding

The application automatically seeds the database with sample data:
- 5 sample authors (J.K. Rowling, George Orwell, Harper Lee, F. Scott Fitzgerald, Jane Austen)
- 5 sample books with proper author relationships
- Default admin user for testing

## Error Handling

The API provides standardized error responses:
```json
{
  "success": false,
  "message": "Error description",
  "errors": ["Detailed error messages"],
  "timestamp": "2024-01-01T00:00:00Z"
}
```

## Logging

The application includes comprehensive logging:
- Request/response logging with timing information
- Exception logging with stack traces
- Structured logging with correlation IDs

## Testing

You can test the API using:
- Swagger UI (available at the root URL when running in development)
- Postman
- Any HTTP client

## Configuration

Key configuration settings in `appsettings.json`:
- `ConnectionStrings.DefaultConnection` - Database connection string
- `JwtSettings.SecretKey` - JWT signing key (change in production!)
- `JwtSettings.ExpiryInMinutes` - Token expiration time

## Security Notes

- Change the JWT SecretKey in production
- Use HTTPS in production
- Implement proper CORS policies for production
- Consider implementing rate limiting
- Use environment-specific connection strings

## License

This project is created for educational purposes as part of a Personal Library Management assignment.
