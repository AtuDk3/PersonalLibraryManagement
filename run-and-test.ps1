# Script to run the API and test the filter endpoint

param(
    [switch]$SkipBuild = $false
)

Write-Host "🚀 Running Personal Library Management API and Testing Filter Endpoint..." -ForegroundColor Green
Write-Host ""

# Step 1: Build the project
if (-not $SkipBuild) {
    Write-Host "1. Building the project..." -ForegroundColor Yellow
    try {
        dotnet build PersonalLibraryManagement.API
        if ($LASTEXITCODE -eq 0) {
            Write-Host "   ✓ Build successful" -ForegroundColor Green
        } else {
            Write-Host "   ✗ Build failed" -ForegroundColor Red
            exit 1
        }
    }
    catch {
        Write-Host "   ✗ Build error: $($_.Exception.Message)" -ForegroundColor Red
        exit 1
    }
}

# Step 2: Start the API in background
Write-Host "2. Starting API server..." -ForegroundColor Yellow
$apiJob = Start-Job -ScriptBlock {
    Set-Location $using:PWD
    dotnet run --project PersonalLibraryManagement.API
}

# Wait for API to start
Write-Host "   Waiting for API to start..." -ForegroundColor Yellow
Start-Sleep -Seconds 10

# Check if API is running
$apiRunning = $false
for ($i = 1; $i -le 10; $i++) {
    try {
        $response = Invoke-RestMethod -Uri "https://localhost:7001/swagger/index.html" -Method "GET" -SkipCertificateCheck -TimeoutSec 5
        $apiRunning = $true
        break
    }
    catch {
        Write-Host "   Attempt $i/10: API not ready yet..." -ForegroundColor Yellow
        Start-Sleep -Seconds 3
    }
}

if ($apiRunning) {
    Write-Host "   ✓ API is running" -ForegroundColor Green
} else {
    Write-Host "   ✗ API failed to start" -ForegroundColor Red
    Stop-Job $apiJob
    Remove-Job $apiJob
    exit 1
}

# Step 3: Test the filter endpoint
Write-Host "3. Testing filter endpoint..." -ForegroundColor Yellow
try {
    & ".\test-filter-endpoint.ps1"
    if ($LASTEXITCODE -eq 0) {
        Write-Host "   ✓ Filter endpoint test passed" -ForegroundColor Green
    } else {
        Write-Host "   ✗ Filter endpoint test failed" -ForegroundColor Red
    }
}
catch {
    Write-Host "   ✗ Test error: $($_.Exception.Message)" -ForegroundColor Red
}

# Step 4: Cleanup
Write-Host "4. Stopping API server..." -ForegroundColor Yellow
Stop-Job $apiJob
Remove-Job $apiJob
Write-Host "   ✓ API server stopped" -ForegroundColor Green

Write-Host ""
Write-Host "🎉 Testing completed!" -ForegroundColor Green
Write-Host ""
Write-Host "To run the API manually:" -ForegroundColor Cyan
Write-Host "  dotnet run --project PersonalLibraryManagement.API" -ForegroundColor White
Write-Host ""
Write-Host "To test the filter endpoint manually:" -ForegroundColor Cyan
Write-Host "  .\test-filter-endpoint.ps1" -ForegroundColor White
