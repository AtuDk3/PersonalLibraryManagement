# Script to reset the Personal Library Management Database
# This script will drop and recreate the database

param(
    [string]$ServerName = "localhost",
    [string]$DatabaseName = "PersonalLibraryManagementDb",
    [string]$DevDatabaseName = "PersonalLibraryManagementDb_Dev",
    [switch]$Force
)

Write-Host "Resetting Personal Library Management Database..." -ForegroundColor Red

if (-not $Force) {
    $confirmation = Read-Host "Are you sure you want to reset the database? This will delete all data. (y/N)"
    if ($confirmation -ne 'y' -and $confirmation -ne 'Y') {
        Write-Host "Operation cancelled." -ForegroundColor Yellow
        exit 0
    }
}

# Check if SQL Server is running
Write-Host "Checking SQL Server connection..." -ForegroundColor Yellow
try {
    $connectionString = "Server=$ServerName;Integrated Security=true;TrustServerCertificate=true;"
    $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
    $connection.Open()
    $connection.Close()
    Write-Host "✓ SQL Server connection successful" -ForegroundColor Green
}
catch {
    Write-Host "✗ Cannot connect to SQL Server. Please ensure SQL Server is running and accessible." -ForegroundColor Red
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# Drop and recreate databases
Write-Host "Dropping and recreating databases..." -ForegroundColor Yellow

$resetDbScript = @"
-- Close existing connections
ALTER DATABASE [$DatabaseName] SET SINGLE_USER WITH ROLLBACK IMMEDIATE
ALTER DATABASE [$DevDatabaseName] SET SINGLE_USER WITH ROLLBACK IMMEDIATE

-- Drop databases
IF EXISTS (SELECT name FROM sys.databases WHERE name = '$DatabaseName')
BEGIN
    DROP DATABASE [$DatabaseName]
    PRINT 'Database $DatabaseName dropped'
END

IF EXISTS (SELECT name FROM sys.databases WHERE name = '$DevDatabaseName')
BEGIN
    DROP DATABASE [$DevDatabaseName]
    PRINT 'Database $DevDatabaseName dropped'
END

-- Create databases
CREATE DATABASE [$DatabaseName]
PRINT 'Database $DatabaseName created'

CREATE DATABASE [$DevDatabaseName]
PRINT 'Database $DevDatabaseName created'
"@

try {
    $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
    $connection.Open()
    $command = New-Object System.Data.SqlClient.SqlCommand($resetDbScript, $connection)
    $command.ExecuteNonQuery()
    $connection.Close()
    Write-Host "✓ Databases reset successfully" -ForegroundColor Green
}
catch {
    Write-Host "✗ Error resetting databases: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# Navigate to API project directory
$apiProjectPath = "PersonalLibraryManagement.API"
if (Test-Path $apiProjectPath) {
    Set-Location $apiProjectPath
    Write-Host "Changed to API project directory: $(Get-Location)" -ForegroundColor Yellow
} else {
    Write-Host "✗ API project directory not found: $apiProjectPath" -ForegroundColor Red
    exit 1
}

# Remove existing migrations
Write-Host "Removing existing migrations..." -ForegroundColor Yellow
$migrationsPath = "Migrations"
if (Test-Path $migrationsPath) {
    Remove-Item -Path $migrationsPath -Recurse -Force
    Write-Host "✓ Existing migrations removed" -ForegroundColor Green
}

# Create new initial migration
Write-Host "Creating new initial migration..." -ForegroundColor Yellow
try {
    dotnet ef migrations add InitialCreate
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✓ New initial migration created successfully" -ForegroundColor Green
    } else {
        Write-Host "✗ Failed to create new initial migration" -ForegroundColor Red
        exit 1
    }
}
catch {
    Write-Host "✗ Error creating migration: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# Update database
Write-Host "Updating database..." -ForegroundColor Yellow
try {
    dotnet ef database update
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✓ Database updated successfully" -ForegroundColor Green
    } else {
        Write-Host "✗ Failed to update database" -ForegroundColor Red
        exit 1
    }
}
catch {
    Write-Host "✗ Error updating database: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# Return to root directory
Set-Location ..

Write-Host "`n🎉 Database reset completed successfully!" -ForegroundColor Green
Write-Host "`nThe database has been reset and will be seeded with fresh data when the API starts." -ForegroundColor Cyan
