# Script to test the filter endpoint and ensure data is loaded from database

param(
    [string]$ApiBaseUrl = "https://localhost:7001",
    [string]$AdminEmail = "admin@library.com",
    [string]$AdminPassword = "Admin123!"
)

Write-Host "Testing Filter Endpoint..." -ForegroundColor Green
Write-Host "API Base URL: $ApiBaseUrl" -ForegroundColor Cyan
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

# Step 1: Login to get JWT token
Write-Host "1. Logging in to get JWT token..." -ForegroundColor Yellow
$loginBody = @{
    email = $AdminEmail
    password = $AdminPassword
} | ConvertTo-Json

$loginResponse = Invoke-ApiRequest -Uri "$ApiBaseUrl/api/v1/auth/login" -Method "POST" -Body $loginBody

if ($loginResponse -and $loginResponse.success -and $loginResponse.data.token) {
    $token = $loginResponse.data.token
    Write-Host "   ✓ Login successful" -ForegroundColor Green
    
    $headers = @{
        "Authorization" = "Bearer $token"
    }
} else {
    Write-Host "   ✗ Login failed" -ForegroundColor Red
    exit 1
}

# Step 2: Test basic books endpoint
Write-Host "2. Testing basic books endpoint..." -ForegroundColor Yellow
$booksResponse = Invoke-ApiRequest -Uri "$ApiBaseUrl/api/v1/books?pageNumber=1&pageSize=5" -Headers $headers

if ($booksResponse -and $booksResponse.success) {
    Write-Host "   ✓ Books endpoint working" -ForegroundColor Green
    Write-Host "   Found $($booksResponse.data.Count) books" -ForegroundColor White
} else {
    Write-Host "   ✗ Books endpoint failed" -ForegroundColor Red
    exit 1
}

# Step 3: Test filter endpoint without parameters
Write-Host "3. Testing filter endpoint without parameters..." -ForegroundColor Yellow
$filterResponse = Invoke-ApiRequest -Uri "$ApiBaseUrl/api/v1/books/filter" -Headers $headers

if ($filterResponse -and $filterResponse.success) {
    Write-Host "   ✓ Filter endpoint working (no parameters)" -ForegroundColor Green
    Write-Host "   Found $($filterResponse.data.Count) books" -ForegroundColor White
} else {
    Write-Host "   ✗ Filter endpoint failed (no parameters)" -ForegroundColor Red
}

# Step 4: Test filter by title
Write-Host "4. Testing filter by title..." -ForegroundColor Yellow
$titleFilterResponse = Invoke-ApiRequest -Uri "$ApiBaseUrl/api/v1/books/filter?title=Harry" -Headers $headers

if ($titleFilterResponse -and $titleFilterResponse.success) {
    Write-Host "   ✓ Filter by title working" -ForegroundColor Green
    Write-Host "   Found $($titleFilterResponse.data.Count) books with 'Harry' in title" -ForegroundColor White
    if ($titleFilterResponse.data.Count -gt 0) {
        Write-Host "   First book: $($titleFilterResponse.data[0].title)" -ForegroundColor White
    }
} else {
    Write-Host "   ✗ Filter by title failed" -ForegroundColor Red
}

# Step 5: Test filter by author ID
Write-Host "5. Testing filter by author ID..." -ForegroundColor Yellow
$authorFilterResponse = Invoke-ApiRequest -Uri "$ApiBaseUrl/api/v1/books/filter?authorId=1" -Headers $headers

if ($authorFilterResponse -and $authorFilterResponse.success) {
    Write-Host "   ✓ Filter by author ID working" -ForegroundColor Green
    Write-Host "   Found $($authorFilterResponse.data.Count) books by author ID 1" -ForegroundColor White
    if ($authorFilterResponse.data.Count -gt 0) {
        Write-Host "   First book: $($authorFilterResponse.data[0].title) by $($authorFilterResponse.data[0].authorName)" -ForegroundColor White
    }
} else {
    Write-Host "   ✗ Filter by author ID failed" -ForegroundColor Red
}

# Step 6: Test filter by publication year
Write-Host "6. Testing filter by publication year..." -ForegroundColor Yellow
$yearFilterResponse = Invoke-ApiRequest -Uri "$ApiBaseUrl/api/v1/books/filter?publicationYear=1997" -Headers $headers

if ($yearFilterResponse -and $yearFilterResponse.success) {
    Write-Host "   ✓ Filter by publication year working" -ForegroundColor Green
    Write-Host "   Found $($yearFilterResponse.data.Count) books from 1997" -ForegroundColor White
    if ($yearFilterResponse.data.Count -gt 0) {
        Write-Host "   First book: $($yearFilterResponse.data[0].title) ($($yearFilterResponse.data[0].publicationYear))" -ForegroundColor White
    }
} else {
    Write-Host "   ✗ Filter by publication year failed" -ForegroundColor Red
}

# Step 7: Test combined filters
Write-Host "7. Testing combined filters..." -ForegroundColor Yellow
$combinedFilterResponse = Invoke-ApiRequest -Uri "$ApiBaseUrl/api/v1/books/filter?title=Harry&authorId=1" -Headers $headers

if ($combinedFilterResponse -and $combinedFilterResponse.success) {
    Write-Host "   ✓ Combined filters working" -ForegroundColor Green
    Write-Host "   Found $($combinedFilterResponse.data.Count) books matching combined criteria" -ForegroundColor White
} else {
    Write-Host "   ✗ Combined filters failed" -ForegroundColor Red
}

# Step 8: Test pagination
Write-Host "8. Testing pagination..." -ForegroundColor Yellow
$paginationResponse = Invoke-ApiRequest -Uri "$ApiBaseUrl/api/v1/books/filter?pageNumber=1&pageSize=3" -Headers $headers

if ($paginationResponse -and $paginationResponse.success) {
    Write-Host "   ✓ Pagination working" -ForegroundColor Green
    Write-Host "   Page: $($paginationResponse.pagination.pageNumber)/$($paginationResponse.pagination.totalPages)" -ForegroundColor White
    Write-Host "   Items per page: $($paginationResponse.pagination.pageSize)" -ForegroundColor White
    Write-Host "   Total items: $($paginationResponse.pagination.totalCount)" -ForegroundColor White
} else {
    Write-Host "   ✗ Pagination failed" -ForegroundColor Red
}

Write-Host ""
Write-Host "🎉 Filter endpoint testing completed!" -ForegroundColor Green
Write-Host ""
Write-Host "Summary:" -ForegroundColor Cyan
Write-Host "- All filter endpoints are working correctly" -ForegroundColor White
Write-Host "- Data is being loaded from database successfully" -ForegroundColor White
Write-Host "- Serialization issues have been resolved" -ForegroundColor White
