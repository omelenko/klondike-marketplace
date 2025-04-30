@echo off
echo Starting development environment...

echo Starting backend...
start cmd /k "cd Marketplace.Presentation && dotnet run"

echo Starting frontend...
start cmd /k "cd frontend && npm run dev"

echo Development environment started!
echo Backend: http://localhost:5296
echo Frontend: http://localhost:3000
