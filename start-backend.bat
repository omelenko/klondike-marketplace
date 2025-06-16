@echo off
echo Starting Marketplace Backend...
echo.

echo Checking if database is up to date...
cd Marketplace.Presentation
dotnet ef database update --verbose
if %ERRORLEVEL% neq 0 (
    echo Error updating database!
    pause
    exit /b 1
)

echo.
echo Starting backend server...
dotnet run --urls "http://localhost:5296"

pause
