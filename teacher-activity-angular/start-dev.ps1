# Teacher Activity Management - Development Startup Script
# This script helps start both the Angular frontend and provides instructions for the backend

Write-Host "🚀 Teacher Activity Management - Development Setup" -ForegroundColor Green
Write-Host "==================================================" -ForegroundColor Green

# Check if Node.js is installed
try {
    $nodeVersion = node --version
    Write-Host "✅ Node.js found: $nodeVersion" -ForegroundColor Green
} catch {
    Write-Host "❌ Node.js not found. Please install Node.js from https://nodejs.org/" -ForegroundColor Red
    exit 1
}

# Check if Angular CLI is installed
try {
    $ngVersion = npx ng version --json | ConvertFrom-Json
    Write-Host "✅ Angular CLI found: $($ngVersion.Angular)" -ForegroundColor Green
} catch {
    Write-Host "❌ Angular CLI not found. Installing..." -ForegroundColor Yellow
    npm install -g @angular/cli
}

# Install dependencies if node_modules doesn't exist
if (-not (Test-Path "node_modules")) {
    Write-Host "📦 Installing dependencies..." -ForegroundColor Yellow
    npm install
}

# Check if backend is running
Write-Host "`n🔍 Checking backend connection..." -ForegroundColor Yellow
try {
    $response = Invoke-WebRequest -Uri "https://localhost:7001/api/teacher-activity/test" -Method GET -TimeoutSec 5
    if ($response.StatusCode -eq 200) {
        Write-Host "✅ Backend is running and accessible" -ForegroundColor Green
    } else {
        Write-Host "⚠️  Backend responded with status: $($response.StatusCode)" -ForegroundColor Yellow
    }
} catch {
    Write-Host "❌ Backend is not running or not accessible" -ForegroundColor Red
    Write-Host "`n📋 To start the backend:" -ForegroundColor Cyan
    Write-Host "   1. Open a new terminal" -ForegroundColor White
    Write-Host "   2. Navigate to the RtcWebApi folder" -ForegroundColor White
    Write-Host "   3. Run: dotnet run" -ForegroundColor White
    Write-Host "   4. Ensure the API is running on https://localhost:7001" -ForegroundColor White
}

Write-Host "`n🎯 Starting Angular development server..." -ForegroundColor Green
Write-Host "   The application will be available at: http://localhost:4200" -ForegroundColor Cyan
Write-Host "   Press Ctrl+C to stop the server" -ForegroundColor Yellow

# Start the Angular development server
npm start
