Write-Host "Starting Marketplace Backend..." -ForegroundColor Green
Write-Host ""

# Check if .NET is installed
try {
    $dotnetVersion = dotnet --version
    Write-Host "✅ .NET version: $dotnetVersion" -ForegroundColor Green
} catch {
    Write-Host "❌ .NET is not installed or not in PATH" -ForegroundColor Red
    exit 1
}

# Navigate to presentation layer
Set-Location "Marketplace.Presentation"

# Check database connection and update
Write-Host "🔄 Checking database connection..." -ForegroundColor Yellow
try {
    dotnet ef database update --verbose
    Write-Host "✅ Database is up to date" -ForegroundColor Green
} catch {
    Write-Host "❌ Error updating database: $_" -ForegroundColor Red
    Write-Host "Make sure PostgreSQL is running and connection string is correct" -ForegroundColor Yellow
    Read-Host "Press Enter to continue anyway or Ctrl+C to exit"
}

# Build the project
Write-Host "🔄 Building project..." -ForegroundColor Yellow
try {
    dotnet build --configuration Release
    Write-Host "✅ Build successful" -ForegroundColor Green
} catch {
    Write-Host "❌ Build failed: $_" -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}

# Start the server
Write-Host ""
Write-Host "🚀 Starting backend server on http://localhost:5296..." -ForegroundColor Green
Write-Host "Press Ctrl+C to stop the server" -ForegroundColor Yellow
Write-Host ""

try {
    dotnet run --urls "http://localhost:5296"
} catch {
    Write-Host "❌ Error starting server: $_" -ForegroundColor Red
}

Read-Host "Press Enter to exit"
