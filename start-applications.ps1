Write-Host "Starting Personal Library Management System..." -ForegroundColor Green
Write-Host ""

Write-Host "Starting API Backend..." -ForegroundColor Yellow
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd PersonalLibraryManagement.API; dotnet run"

Start-Sleep -Seconds 3

Write-Host "Starting Web Frontend..." -ForegroundColor Yellow
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd PersonalLibraryManagement.Web; dotnet run"

Write-Host ""
Write-Host "Both applications are starting..." -ForegroundColor Green
Write-Host "API will be available at: https://localhost:7175" -ForegroundColor Cyan
Write-Host "Web UI will be available at: https://localhost:7000" -ForegroundColor Cyan
Write-Host ""
Write-Host "Press any key to exit..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
