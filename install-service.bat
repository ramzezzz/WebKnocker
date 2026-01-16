@echo off
echo ========================================
echo WebKnocker Service Installation
echo ========================================
echo.

net session >nul 2>&1
if %errorLevel% neq 0 (
    echo ERROR: This script must be run as Administrator!
    echo Right-click and select "Run as administrator"
    pause
    exit /b 1
)

echo Checking if service already exists...
sc query WebKnocker >nul 2>&1
if %errorLevel% equ 0 (
    echo Service already installed!
    echo Do you want to reinstall? (Y/N)
    set /p choice=
    if /i "%choice%" neq "Y" (
        echo Installation cancelled.
        pause
        exit /b 0
    )
    
    echo Stopping service...
    sc stop WebKnocker
    timeout /t 2 /nobreak >nul
    
    echo Removing old service...
    sc delete WebKnocker
    timeout /t 2 /nobreak >nul
)

echo Installing service...
set "exePath=%~dp0WebKnocker.exe"
sc create WebKnocker binPath="%exePath%" start=auto DisplayName="WebKnocker Port Knocker"

if %errorLevel% equ 0 (
    echo Service installed successfully!
    echo.
    echo Starting service...
    sc start WebKnocker
    
    if %errorLevel% equ 0 (
        echo Service started successfully!
        echo.
        echo You can access WebKnocker at: http://localhost:5000
    ) else (
        echo Warning: Service installed but failed to start.
        echo Please check the logs for errors.
    )
) else (
    echo ERROR: Failed to install service!
)

echo.
pause
