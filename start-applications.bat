@echo off
echo Starting Personal Library Management System...
echo.

echo Starting API Backend...
start "API Backend" cmd /k "cd PersonalLibraryManagement.API && dotnet run"

timeout /t 3 /nobreak > nul

echo Starting Web Frontend...
start "Web Frontend" cmd /k "cd PersonalLibraryManagement.Web && dotnet run"

echo.
echo Both applications are starting...
echo API will be available at: https://localhost:7175
echo Web UI will be available at: https://localhost:7000
echo.
echo Press any key to exit...
pause > nul
