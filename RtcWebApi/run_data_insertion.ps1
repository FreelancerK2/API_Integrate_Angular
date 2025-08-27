# PowerShell script to insert sample data into RtcWebApi database
# This script uses sqlcmd to execute the SQL insertion script

Write-Host "Starting data insertion for RtcWebApi database..." -ForegroundColor Green

# Path to the SQL script
$sqlScriptPath = Join-Path $PSScriptRoot "quick_data_insert.sql"

# Check if the SQL script exists
if (-not (Test-Path $sqlScriptPath)) {
    Write-Host "Error: SQL script not found at $sqlScriptPath" -ForegroundColor Red
    exit 1
}

# Execute the SQL script using sqlcmd
try {
    Write-Host "Executing SQL script..." -ForegroundColor Yellow
    sqlcmd -S "(localdb)\MSSQLLocalDB" -d "RtcWebApiDevDb" -i $sqlScriptPath
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "Data insertion completed successfully!" -ForegroundColor Green
        Write-Host "Sample data has been inserted into all tables." -ForegroundColor Green
    } else {
        Write-Host "Error: SQL script execution failed with exit code $LASTEXITCODE" -ForegroundColor Red
    }
} catch {
    Write-Host "Error executing SQL script: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "Press any key to continue..." -ForegroundColor Cyan
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
