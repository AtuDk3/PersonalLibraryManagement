# Script to test database connection and verify setup

param(
    [string]$ServerName = "localhost",
    [string]$DatabaseName = "PersonalLibraryManagementDb"
)

Write-Host "Testing Personal Library Management Database Connection..." -ForegroundColor Green
Write-Host "Server: $ServerName" -ForegroundColor Cyan
Write-Host "Database: $DatabaseName" -ForegroundColor Cyan
Write-Host ""

# Test basic SQL Server connection
Write-Host "1. Testing SQL Server connection..." -ForegroundColor Yellow
try {
    $connectionString = "Server=$ServerName;Integrated Security=true;TrustServerCertificate=true;"
    $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
    $connection.Open()
    $connection.Close()
    Write-Host "   ✓ SQL Server connection successful" -ForegroundColor Green
}
catch {
    Write-Host "   ✗ SQL Server connection failed: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# Test database connection
Write-Host "2. Testing database connection..." -ForegroundColor Yellow
try {
    $connectionString = "Server=$ServerName;Database=$DatabaseName;Integrated Security=true;TrustServerCertificate=true;"
    $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
    $connection.Open()
    $connection.Close()
    Write-Host "   ✓ Database connection successful" -ForegroundColor Green
}
catch {
    Write-Host "   ✗ Database connection failed: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "   Please run setup-database.ps1 first" -ForegroundColor Yellow
    exit 1
}

# Check if tables exist
Write-Host "3. Checking database tables..." -ForegroundColor Yellow
try {
    $connectionString = "Server=$ServerName;Database=$DatabaseName;Integrated Security=true;TrustServerCertificate=true;"
    $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
    $connection.Open()
    
    $query = @"
SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME
"@
    
    $command = New-Object System.Data.SqlClient.SqlCommand($query, $connection)
    $reader = $command.ExecuteReader()
    
    $tables = @()
    while ($reader.Read()) {
        $tables += $reader["TABLE_NAME"]
    }
    $reader.Close()
    $connection.Close()
    
    if ($tables.Count -gt 0) {
        Write-Host "   ✓ Found $($tables.Count) tables:" -ForegroundColor Green
        foreach ($table in $tables) {
            Write-Host "     - $table" -ForegroundColor White
        }
    } else {
        Write-Host "   ⚠ No tables found. Database may need migration." -ForegroundColor Yellow
    }
}
catch {
    Write-Host "   ✗ Error checking tables: $($_.Exception.Message)" -ForegroundColor Red
}

# Check if data exists
Write-Host "4. Checking seed data..." -ForegroundColor Yellow
try {
    $connectionString = "Server=$ServerName;Database=$DatabaseName;Integrated Security=true;TrustServerCertificate=true;"
    $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
    $connection.Open()
    
    # Check Authors
    $authorQuery = "SELECT COUNT(*) as AuthorCount FROM Authors"
    $command = New-Object System.Data.SqlClient.SqlCommand($authorQuery, $connection)
    $authorCount = $command.ExecuteScalar()
    
    # Check Books
    $bookQuery = "SELECT COUNT(*) as BookCount FROM Books"
    $command = New-Object System.Data.SqlClient.SqlCommand($bookQuery, $connection)
    $bookCount = $command.ExecuteScalar()
    
    # Check Users
    $userQuery = "SELECT COUNT(*) as UserCount FROM AspNetUsers"
    $command = New-Object System.Data.SqlClient.SqlCommand($userQuery, $connection)
    $userCount = $command.ExecuteScalar()
    
    $connection.Close()
    
    Write-Host "   ✓ Data summary:" -ForegroundColor Green
    Write-Host "     - Authors: $authorCount" -ForegroundColor White
    Write-Host "     - Books: $bookCount" -ForegroundColor White
    Write-Host "     - Users: $userCount" -ForegroundColor White
    
    if ($authorCount -eq 0 -or $bookCount -eq 0) {
        Write-Host "   ⚠ Database may need seeding. Run the application to seed data." -ForegroundColor Yellow
    }
}
catch {
    Write-Host "   ✗ Error checking data: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""
Write-Host "🎉 Database connection test completed!" -ForegroundColor Green
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Cyan
Write-Host "1. If tables are missing, run: .\setup-database.ps1" -ForegroundColor White
Write-Host "2. If data is missing, run the API application to seed data" -ForegroundColor White
Write-Host "3. Start the application: dotnet run --project PersonalLibraryManagement.API" -ForegroundColor White
