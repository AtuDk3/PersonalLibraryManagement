# Build and test the API

Write-Host "🔨 Building and Testing Personal Library Management API..." -ForegroundColor Green
Write-Host ""

# Step 1: Build the project
Write-Host "1. Building the project..." -ForegroundColor Yellow
try {
    dotnet build PersonalLibraryManagement.API --verbosity quiet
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

# Step 2: Start API in background
Write-Host "2. Starting API server..." -ForegroundColor Yellow
$apiJob = Start-Job -ScriptBlock {
    Set-Location $using:PWD
    dotnet run --project PersonalLibraryManagement.API --verbosity quiet
}

# Wait for API to start
Write-Host "   Waiting for API to start..." -ForegroundColor Yellow
Start-Sleep -Seconds 15

# Step 3: Test filter endpoint
Write-Host "3. Testing filter endpoint..." -ForegroundColor Yellow
try {
    & ".\quick-test-filter.ps1"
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
Stop-Job $apiJob -Force
Remove-Job $apiJob -Force
Write-Host "   ✓ API server stopped" -ForegroundColor Green

Write-Host ""
Write-Host "🎉 Build and test completed!" -ForegroundColor Green
