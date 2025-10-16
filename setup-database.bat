@echo off
echo Setting up Personal Library Management Database...
echo.

REM Check if PowerShell is available
powershell -Command "Get-Host" >nul 2>&1
if %errorlevel% neq 0 (
    echo Error: PowerShell is not available or not in PATH
    pause
    exit /b 1
)

REM Run the PowerShell script
echo Running database setup script...
powershell -ExecutionPolicy Bypass -File "setup-database.ps1"

if %errorlevel% equ 0 (
    echo.
    echo Database setup completed successfully!
    echo You can now run the application.
) else (
    echo.
    echo Database setup failed. Please check the error messages above.
)

echo.
pause
