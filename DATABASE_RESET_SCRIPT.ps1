# Database Reset Script for Manu_Track
# Execute this script to perform a complete database reset

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Manu_Track Database Reset Script" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

Write-Host ""
Write-Host "Step 1: Stopping the application..." -ForegroundColor Yellow
Write-Host "Please stop your Manu_Track application before proceeding." -ForegroundColor Green
Read-Host "Press Enter to continue after you've stopped the application"

Write-Host ""
Write-Host "Step 2: Removing existing database..." -ForegroundColor Yellow
dotnet ef database drop --force --project .\Manu_Track\Manu_Track.csproj
if ($LASTEXITCODE -eq 0) {
    Write-Host "? Database dropped successfully" -ForegroundColor Green
} else {
    Write-Host "? Failed to drop database" -ForegroundColor Red
    Read-Host "Press Enter to continue"
}

Write-Host ""
Write-Host "Step 3: Creating fresh initial migration..." -ForegroundColor Yellow
dotnet ef migrations add InitialCreate --project .\Manu_Track\Manu_Track.csproj
if ($LASTEXITCODE -eq 0) {
    Write-Host "? Initial migration created successfully" -ForegroundColor Green
} else {
    Write-Host "? Failed to create migration" -ForegroundColor Red
    Read-Host "Press Enter to continue"
}

Write-Host ""
Write-Host "Step 4: Updating database with new migration..." -ForegroundColor Yellow
dotnet ef database update --project .\Manu_Track\Manu_Track.csproj
if ($LASTEXITCODE -eq 0) {
    Write-Host "? Database updated successfully" -ForegroundColor Green
} else {
    Write-Host "? Failed to update database" -ForegroundColor Red
    Read-Host "Press Enter to continue"
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Database Reset Complete!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Next Steps:" -ForegroundColor Yellow
Write-Host "1. Start your Manu_Track application" -ForegroundColor White
Write-Host "2. The database will be fresh and ready to use" -ForegroundColor White
Write-Host ""
Read-Host "Press Enter to exit"
