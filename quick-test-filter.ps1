# Quick test script for filter endpoint

param(
    [string]$ApiBaseUrl = "https://localhost:7001"
)

Write-Host "🔍 Quick Test for Filter Endpoint" -ForegroundColor Green
Write-Host "API Base URL: $ApiBaseUrl" -ForegroundColor Cyan
Write-Host ""

# Test 1: Basic filter endpoint
Write-Host "1. Testing basic filter endpoint..." -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "$ApiBaseUrl/api/v1/books/filter" -Method "GET" -SkipCertificateCheck -TimeoutSec 10
    Write-Host "   ✓ Filter endpoint is working!" -ForegroundColor Green
    Write-Host "   Response type: $($response.GetType().Name)" -ForegroundColor White
    Write-Host "   Success: $($response.success)" -ForegroundColor White
    if ($response.data) {
        Write-Host "   Data count: $($response.data.Count)" -ForegroundColor White
    }
} catch {
    Write-Host "   ✗ Filter endpoint failed: $($_.Exception.Message)" -ForegroundColor Red
    if ($_.Exception.Response) {
        $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
        $responseBody = $reader.ReadToEnd()
        Write-Host "   Response body: $responseBody" -ForegroundColor Red
    }
}

Write-Host ""
Write-Host "🎉 Quick test completed!" -ForegroundColor Green
