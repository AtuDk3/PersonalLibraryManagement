Write-Host "Testing Personal Library Management System..." -ForegroundColor Green
Write-Host ""

# Test API endpoints
Write-Host "Testing API endpoints..." -ForegroundColor Yellow

try {
    # Test API health
    $apiResponse = Invoke-RestMethod -Uri "https://localhost:7175/swagger/v1/swagger.json" -Method Get -SkipCertificateCheck
    Write-Host "✅ API is running and accessible" -ForegroundColor Green
} catch {
    Write-Host "❌ API is not accessible. Make sure it's running on https://localhost:7175" -ForegroundColor Red
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
}

try {
    # Test Web application
    $webResponse = Invoke-WebRequest -Uri "https://localhost:7000" -Method Get -SkipCertificateCheck
    if ($webResponse.StatusCode -eq 200) {
        Write-Host "✅ Web application is running and accessible" -ForegroundColor Green
    }
} catch {
    Write-Host "❌ Web application is not accessible. Make sure it's running on https://localhost:7000" -ForegroundColor Red
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""
Write-Host "Application URLs:" -ForegroundColor Cyan
Write-Host "API Documentation: https://localhost:7175" -ForegroundColor White
Write-Host "Web Application: https://localhost:7000" -ForegroundColor White
Write-Host ""
Write-Host "Default Admin Credentials:" -ForegroundColor Cyan
Write-Host "Email: admin@library.com" -ForegroundColor White
Write-Host "Password: Admin123!" -ForegroundColor White
Write-Host ""
Write-Host "Press any key to exit..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
