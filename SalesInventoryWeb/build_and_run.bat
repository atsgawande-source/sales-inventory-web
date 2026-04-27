@echo off
echo ========================================
echo Sales Inventory Web App - Starting
echo ========================================
echo.

REM Check if dotnet is available
where dotnet >nul 2>nul
if errorlevel 1 (
    echo ERROR: dotnet not found!
    echo Please install .NET 8 SDK from: https://dotnet.microsoft.com/download
    echo After installation, open a NEW PowerShell window and try again.
    pause
    exit /b 1
)

echo [1/2] Restoring packages...
dotnet restore

echo [2/2] Starting server...
echo.
echo ================================
echo App starting... Open browser to:
echo http://localhost:5000
echo ================================
echo.

dotnet run

pause