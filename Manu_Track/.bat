@echo off
REM Reset Database Script for Windows Command Prompt
REM This script removes the existing manutrack_db database and recreates it from migrations

setlocal enabledelayedexpansion

set SQLSERVER=DESKTOP-SU6NP4G\SQLEXPRESS
set DBNAME=manutrack_db

echo.
echo Dropping existing database: %DBNAME%
echo.

sqlcmd -S %SQLSERVER% -E -Q "ALTER DATABASE [%DBNAME%] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [%DBNAME%];"

if %errorlevel% equ 0 (
    echo Database dropped successfully
) else (
    echo Error dropping database. It may not exist or there are active connections.
)

echo.
echo Applying migrations to create fresh database...
echo.

dotnet ef database update -p Manu_Track.csproj

if %errorlevel% equ 0 (
    echo.
    echo Database created successfully from migrations
    echo Note: Default users will be seeded automatically on application startup
    echo.
    echo Database reset complete!
) else (
    echo Error applying migrations
    pause
    exit /b 1
)

pause
