# Database Reset Script
# This script drops the existing database so migrations can be reapplied

$serverInstance = "DESKTOP-SU6NP4G\SQLEXPRESS"
$databaseName = "db_manutrack"

Write-Host "Attempting to drop database: $databaseName on $serverInstance" -ForegroundColor Yellow

try {
    # Using SqlServer module (PowerShell)
    $sqlQuery = @"
    IF DB_ID('$databaseName') IS NOT NULL
    BEGIN
        ALTER DATABASE [$databaseName] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
        DROP DATABASE [$databaseName];
        PRINT 'Database $databaseName dropped successfully';
    END
    ELSE
    BEGIN
        PRINT 'Database $databaseName does not exist';
    END
"@

    # Execute the query using sqlcmd
    & sqlcmd -S $serverInstance -E -Q $sqlQuery

    Write-Host "Database reset complete!" -ForegroundColor Green
    Write-Host "Next step: Run your Manu_Track application to auto-apply migrations" -ForegroundColor Cyan
}
catch {
    Write-Host "Error: $_" -ForegroundColor Red
    Write-Host "Make sure SQL Server is running and you have administrative rights" -ForegroundColor Yellow
}
