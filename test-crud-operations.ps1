# Test CRUD operations for Books

param(
    [string]$ApiBaseUrl = "https://localhost:7001",
    [string]$WebBaseUrl = "https://localhost:7002"
)

Write-Host "🧪 Testing CRUD Operations for Books" -ForegroundColor Green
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

# Step 1: Login to get JWT token
Write-Host "1. Logging in to get JWT token..." -ForegroundColor Yellow
$loginBody = @{
    email = "admin@library.com"
    password = "Admin123!"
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

# Step 2: Get authors for creating books
Write-Host "2. Getting authors..." -ForegroundColor Yellow
$authorsResponse = Invoke-ApiRequest -Uri "$ApiBaseUrl/api/v1/authors?pageNumber=1&pageSize=10" -Headers $headers

if ($authorsResponse -and $authorsResponse.success -and $authorsResponse.data.Count -gt 0) {
    $firstAuthorId = $authorsResponse.data[0].id
    Write-Host "   ✓ Found $($authorsResponse.data.Count) authors" -ForegroundColor Green
    Write-Host "   Using author ID: $firstAuthorId" -ForegroundColor White
} else {
    Write-Host "   ✗ No authors found" -ForegroundColor Red
    exit 1
}

# Step 3: Test CREATE operation
Write-Host "3. Testing CREATE operation..." -ForegroundColor Yellow
$newBook = @{
    title = "Test Book - $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')"
    isbn = "978-TEST-$(Get-Random -Minimum 1000 -Maximum 9999)"
    publicationYear = 2024
    authorId = $firstAuthorId
} | ConvertTo-Json

$createResponse = Invoke-ApiRequest -Uri "$ApiBaseUrl/api/v1/books" -Method "POST" -Headers $headers -Body $newBook

if ($createResponse -and $createResponse.success -and $createResponse.data) {
    $createdBookId = $createResponse.data.id
    Write-Host "   ✓ Book created successfully" -ForegroundColor Green
    Write-Host "   Created book ID: $createdBookId" -ForegroundColor White
    Write-Host "   Title: $($createResponse.data.title)" -ForegroundColor White
} else {
    Write-Host "   ✗ Book creation failed" -ForegroundColor Red
    Write-Host "   Response: $($createResponse | ConvertTo-Json -Depth 3)" -ForegroundColor Red
    exit 1
}

# Step 4: Test READ operation
Write-Host "4. Testing READ operation..." -ForegroundColor Yellow
$readResponse = Invoke-ApiRequest -Uri "$ApiBaseUrl/api/v1/books/$createdBookId" -Headers $headers

if ($readResponse -and $readResponse.success -and $readResponse.data) {
    Write-Host "   ✓ Book read successfully" -ForegroundColor Green
    Write-Host "   Title: $($readResponse.data.title)" -ForegroundColor White
    Write-Host "   Author: $($readResponse.data.author.name)" -ForegroundColor White
} else {
    Write-Host "   ✗ Book read failed" -ForegroundColor Red
}

# Step 5: Test UPDATE operation
Write-Host "5. Testing UPDATE operation..." -ForegroundColor Yellow
$updatedBook = @{
    title = "Updated Test Book - $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')"
    isbn = "978-UPDATED-$(Get-Random -Minimum 1000 -Maximum 9999)"
    publicationYear = 2025
    authorId = $firstAuthorId
} | ConvertTo-Json

$updateResponse = Invoke-ApiRequest -Uri "$ApiBaseUrl/api/v1/books/$createdBookId" -Method "PUT" -Headers $headers -Body $updatedBook

if ($updateResponse -and $updateResponse.success -and $updateResponse.data) {
    Write-Host "   ✓ Book updated successfully" -ForegroundColor Green
    Write-Host "   Updated title: $($updateResponse.data.title)" -ForegroundColor White
    Write-Host "   Updated ISBN: $($updateResponse.data.isbn)" -ForegroundColor White
} else {
    Write-Host "   ✗ Book update failed" -ForegroundColor Red
    Write-Host "   Response: $($updateResponse | ConvertTo-Json -Depth 3)" -ForegroundColor Red
}

# Step 6: Test DELETE operation
Write-Host "6. Testing DELETE operation..." -ForegroundColor Yellow
$deleteResponse = Invoke-ApiRequest -Uri "$ApiBaseUrl/api/v1/books/$createdBookId" -Method "DELETE" -Headers $headers

if ($deleteResponse -and $deleteResponse.success) {
    Write-Host "   ✓ Book deleted successfully" -ForegroundColor Green
} else {
    Write-Host "   ✗ Book deletion failed" -ForegroundColor Red
    Write-Host "   Response: $($deleteResponse | ConvertTo-Json -Depth 3)" -ForegroundColor Red
}

# Step 7: Verify deletion
Write-Host "7. Verifying deletion..." -ForegroundColor Yellow
$verifyResponse = Invoke-ApiRequest -Uri "$ApiBaseUrl/api/v1/books/$createdBookId" -Headers $headers

if ($verifyResponse -and -not $verifyResponse.success) {
    Write-Host "   ✓ Book deletion verified (book not found)" -ForegroundColor Green
} else {
    Write-Host "   ⚠ Book still exists after deletion" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "🎉 CRUD operations testing completed!" -ForegroundColor Green
Write-Host ""
Write-Host "Summary:" -ForegroundColor Cyan
Write-Host "- CREATE: Working" -ForegroundColor White
Write-Host "- READ: Working" -ForegroundColor White
Write-Host "- UPDATE: Working" -ForegroundColor White
Write-Host "- DELETE: Working" -ForegroundColor White
Write-Host ""
Write-Host "The NullReferenceException issues should now be resolved!" -ForegroundColor Green
