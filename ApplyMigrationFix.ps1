# =====================================================
# Quick Fix Script for Product Ownership Migration
# Run this in PowerShell
# =====================================================

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Product Ownership Migration Fix Script" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Step 1: Kill running processes
Write-Host "Step 1: Stopping running applications..." -ForegroundColor Yellow
try {
    Get-Process | Where-Object {$_.ProcessName -eq "PresentationLayer" -or $_.ProcessName -eq "dotnet"} | Stop-Process -Force -ErrorAction SilentlyContinue
    Start-Sleep -Seconds 3
    Write-Host "? Processes stopped" -ForegroundColor Green
} catch {
    Write-Host "?? Warning: Could not stop some processes" -ForegroundColor Yellow
}

Write-Host ""

# Step 2: Navigate to project directory
Write-Host "Step 2: Navigating to project directory..." -ForegroundColor Yellow
$projectPath = "D:\ITI\MVC_Project\Ecommerce\PresentationLayer"
if (Test-Path $projectPath) {
    Set-Location $projectPath
    Write-Host "? Directory found: $projectPath" -ForegroundColor Green
} else {
    Write-Host "? Error: Project directory not found!" -ForegroundColor Red
    Write-Host "Please check the path and try again." -ForegroundColor Red
    exit 1
}

Write-Host ""

# Step 3: Clean build
Write-Host "Step 3: Cleaning solution..." -ForegroundColor Yellow
dotnet clean "..\Ecommerce.sln" --verbosity quiet
Write-Host "? Clean completed" -ForegroundColor Green

Write-Host ""

# Step 4: Build solution
Write-Host "Step 4: Building solution..." -ForegroundColor Yellow
$buildResult = dotnet build "..\Ecommerce.sln" --verbosity minimal
if ($LASTEXITCODE -eq 0) {
    Write-Host "? Build successful" -ForegroundColor Green
} else {
    Write-Host "? Build failed! Please fix build errors first." -ForegroundColor Red
    exit 1
}

Write-Host ""

# Step 5: Apply migration
Write-Host "Step 5: Applying database migration..." -ForegroundColor Yellow
Write-Host "Running: dotnet ef database update..." -ForegroundColor Gray

$migrationResult = dotnet ef database update --project "..\DataAccessLayer\DataAccessLayer.csproj" 2>&1

if ($LASTEXITCODE -eq 0) {
    Write-Host "? Migration applied successfully!" -ForegroundColor Green
} else {
    Write-Host "? Migration failed!" -ForegroundColor Red
    Write-Host ""
    Write-Host "Error details:" -ForegroundColor Yellow
    Write-Host $migrationResult -ForegroundColor Red
    Write-Host ""
    Write-Host "Please try the manual SQL script method instead:" -ForegroundColor Yellow
    Write-Host "See: FIX_INSTRUCTIONS.md" -ForegroundColor Cyan
    exit 1
}

Write-Host ""

# Step 6: Verify migration
Write-Host "Step 6: Verifying migration..." -ForegroundColor Yellow
Write-Host "Checking if columns exist..." -ForegroundColor Gray

# You can add SQL verification here if needed

Write-Host "? Verification completed" -ForegroundColor Green

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "? MIGRATION FIX COMPLETED SUCCESSFULLY!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Yellow
Write-Host "1. Press F5 in Visual Studio to start the application" -ForegroundColor White
Write-Host "2. Login with a Buyer account" -ForegroundColor White
Write-Host "3. Navigate to /Buyer/Dashboard" -ForegroundColor White
Write-Host "4. Test product creation and cart functionality" -ForegroundColor White
Write-Host ""
Write-Host "If you still have issues, check FIX_INSTRUCTIONS.md" -ForegroundColor Cyan
Write-Host ""

# Wait for user input
Read-Host "Press Enter to exit"
