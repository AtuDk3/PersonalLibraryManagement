# Script to setup SQL Server database for Personal Library Management Application
# This script will create the database and run migrations

param(
    [string]$ServerName = "localhost",
    [string]$DatabaseName = "PersonalLibraryManagementDb",
    [string]$DevDatabaseName = "PersonalLibraryManagementDb_Dev"
)

Write-Host "Setting up Personal Library Management Database..." -ForegroundColor Green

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

# Create databases if they don't exist
Write-Host "Creating databases..." -ForegroundColor Yellow

$createDbScript = @"
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = '$DatabaseName')
BEGIN
    CREATE DATABASE [$DatabaseName]
    PRINT 'Database $DatabaseName created successfully'
END
ELSE
BEGIN
    PRINT 'Database $DatabaseName already exists'
END

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = '$DevDatabaseName')
BEGIN
    CREATE DATABASE [$DevDatabaseName]
    PRINT 'Database $DevDatabaseName created successfully'
END
ELSE
BEGIN
    PRINT 'Database $DevDatabaseName already exists'
END
"@

try {
    $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
    $connection.Open()
    $command = New-Object System.Data.SqlClient.SqlCommand($createDbScript, $connection)
    $command.ExecuteNonQuery()
    $connection.Close()
    Write-Host "✓ Databases created/verified successfully" -ForegroundColor Green
}
catch {
    Write-Host "✗ Error creating databases: $($_.Exception.Message)" -ForegroundColor Red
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

# Check if Entity Framework tools are installed
Write-Host "Checking Entity Framework tools..." -ForegroundColor Yellow
try {
    $efVersion = dotnet ef --version 2>$null
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✓ Entity Framework tools found: $efVersion" -ForegroundColor Green
    } else {
        Write-Host "Installing Entity Framework tools..." -ForegroundColor Yellow
        dotnet tool install --global dotnet-ef --version 8.0.0
        if ($LASTEXITCODE -eq 0) {
            Write-Host "✓ Entity Framework tools installed successfully" -ForegroundColor Green
        } else {
            Write-Host "✗ Failed to install Entity Framework tools" -ForegroundColor Red
            exit 1
        }
    }
}
catch {
    Write-Host "✗ Error checking/installing Entity Framework tools: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# Add Entity Framework packages if not already added
Write-Host "Ensuring Entity Framework packages are installed..." -ForegroundColor Yellow
$packages = @(
    "Microsoft.EntityFrameworkCore.SqlServer",
    "Microsoft.EntityFrameworkCore.Tools",
    "Microsoft.EntityFrameworkCore.Design"
)

foreach ($package in $packages) {
    try {
        dotnet add package $package --version 8.0.0
        if ($LASTEXITCODE -eq 0) {
            Write-Host "✓ Package $package added/verified" -ForegroundColor Green
        } else {
            Write-Host "⚠ Package $package may already be installed" -ForegroundColor Yellow
        }
    }
    catch {
        Write-Host "⚠ Error adding package $package: $($_.Exception.Message)" -ForegroundColor Yellow
    }
}

# Create initial migration
Write-Host "Creating initial migration..." -ForegroundColor Yellow
try {
    dotnet ef migrations add InitialCreate
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✓ Initial migration created successfully" -ForegroundColor Green
    } else {
        Write-Host "✗ Failed to create initial migration" -ForegroundColor Red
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

Write-Host "`n🎉 Database setup completed successfully!" -ForegroundColor Green
Write-Host "`nNext steps:" -ForegroundColor Cyan
Write-Host "1. Run the API project: dotnet run --project PersonalLibraryManagement.API" -ForegroundColor White
Write-Host "2. Run the Web project: dotnet run --project PersonalLibraryManagement.Web" -ForegroundColor White
Write-Host "3. The database will be automatically seeded with sample data when the API starts" -ForegroundColor White
Write-Host "`nDatabase Information:" -ForegroundColor Cyan
Write-Host "- Production Database: $DatabaseName" -ForegroundColor White
Write-Host "- Development Database: $DevDatabaseName" -ForegroundColor White
Write-Host "- Server: $ServerName" -ForegroundColor White
