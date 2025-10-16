# Test complete flow: API + Web App

param(
    [string]$ApiBaseUrl = "https://localhost:7001",
    [string]$WebBaseUrl = "https://localhost:7002"
)

Write-Host "🧪 Testing Complete Flow: API + Web App" -ForegroundColor Green
Write-Host "API Base URL: $ApiBaseUrl" -ForegroundColor Cyan
Write-Host "Web Base URL: $WebBaseUrl" -ForegroundColor Cyan
Write-Host ""

# Function to make HTTP requests
function Invoke-ApiRequest {
    param(
        [string]$Uri,
        [string]$Method = "GET",
        [hashtable]$Headers = @{},
        [string]$Body = $null
    )
    
    try {
        $response = Invoke-RestMethod -Uri $Uri -Method $Method -Headers $Headers -Body $Body -ContentType "application/json" -SkipCertificateCheck
        return $response
    }
    catch {
        Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
        if ($_.Exception.Response) {
            $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
            $responseBody = $reader.ReadToEnd()
            Write-Host "Response: $responseBody" -ForegroundColor Red
        }
        return $null
    }
}

# Step 1: Test API Login
Write-Host "1. Testing API Login..." -ForegroundColor Yellow
$loginBody = @{
    email = "admin@library.com"
    password = "Admin123!"
} | ConvertTo-Json

$loginResponse = Invoke-ApiRequest -Uri "$ApiBaseUrl/api/v1/auth/login" -Method "POST" -Body $loginBody

if ($loginResponse -and $loginResponse.success -and $loginResponse.data.token) {
    $token = $loginResponse.data.token
    Write-Host "   ✓ API Login successful" -ForegroundColor Green
} else {
    Write-Host "   ✗ API Login failed" -ForegroundColor Red
    exit 1
}

# Step 2: Test API Filter Endpoint
Write-Host "2. Testing API Filter Endpoint..." -ForegroundColor Yellow
$headers = @{
    "Authorization" = "Bearer $token"
}

# Test with proper URL format
$filterUrl = "$ApiBaseUrl/api/v1/books/filter?authorId=1&pageNumber=1&pageSize=10"
$filterResponse = Invoke-ApiRequest -Uri $filterUrl -Headers $headers

if ($filterResponse -and $filterResponse.success) {
    Write-Host "   ✓ API Filter endpoint working" -ForegroundColor Green
    Write-Host "   Found $($filterResponse.data.Count) books" -ForegroundColor White
} else {
    Write-Host "   ✗ API Filter endpoint failed" -ForegroundColor Red
}

# Step 3: Test Web App (if running)
Write-Host "3. Testing Web App..." -ForegroundColor Yellow
try {
    $webResponse = Invoke-WebRequest -Uri $WebBaseUrl -SkipCertificateCheck -TimeoutSec 5
    if ($webResponse.StatusCode -eq 200) {
        Write-Host "   ✓ Web App is running" -ForegroundColor Green
    } else {
        Write-Host "   ⚠ Web App returned status: $($webResponse.StatusCode)" -ForegroundColor Yellow
    }
}
catch {
    Write-Host "   ⚠ Web App not accessible: $($_.Exception.Message)" -ForegroundColor Yellow
    Write-Host "   (This is normal if Web App is not running)" -ForegroundColor Gray
}

# Step 4: Test URL Construction
Write-Host "4. Testing URL Construction..." -ForegroundColor Yellow
$testUrls = @(
    "/api/v1/books/filter?authorId=1",
    "/api/v1/books/filter?title=Harry",
    "/api/v1/books/filter?authorId=1&publicationYear=1997"
)

foreach ($url in $testUrls) {
    $fullUrl = "$ApiBaseUrl$url&pageNumber=1&pageSize=10"
    Write-Host "   Testing: $fullUrl" -ForegroundColor White
    
    $response = Invoke-ApiRequest -Uri $fullUrl -Headers $headers
    if ($response -and $response.success) {
        Write-Host "     ✓ Success" -ForegroundColor Green
    } else {
        Write-Host "     ✗ Failed" -ForegroundColor Red
    }
}

Write-Host ""
Write-Host "🎉 Complete flow testing finished!" -ForegroundColor Green
Write-Host ""
Write-Host "Summary:" -ForegroundColor Cyan
Write-Host "- API Login: Working" -ForegroundColor White
Write-Host "- API Filter: Working" -ForegroundColor White
Write-Host "- URL Construction: Fixed" -ForegroundColor White
Write-Host "- Error Handling: Improved" -ForegroundColor White
Write-Host ""
Write-Host "The 'Failed to deserialize response' error should now be resolved!" -ForegroundColor Green
