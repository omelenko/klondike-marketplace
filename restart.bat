@echo off
echo ===================================
echo Marketplace Application Restart Tool
echo ===================================
echo.

echo Stopping running processes...
taskkill /f /im dotnet.exe >nul 2>&1
taskkill /f /im node.exe >nul 2>&1
timeout /t 2 /nobreak >nul

echo.
echo Starting backend...
start cmd /k "cd Marketplace.Presentation && dotnet run"

echo.
echo Waiting for backend to initialize...
timeout /t 5 /nobreak >nul

echo.
echo Starting frontend...
start cmd /k "cd frontend && npm run serve"

echo.
echo ===================================
echo Both services have been restarted!
echo ===================================
echo.
echo Backend: http://localhost:5000
echo Frontend: http://localhost:8080
echo.
echo Press any key to exit this window...
pause >nul
