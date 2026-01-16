@echo off
echo ========================================
echo WebKnocker Service Uninstallation
echo ========================================
echo.

net session >nul 2>&1
if %errorLevel% neq 0 (
    echo ERROR: This script must be run as Administrator!
    echo Right-click and select "Run as administrator"
    pause
    exit /b 1
)

echo Checking if service exists...
sc query WebKnocker >nul 2>&1
if %errorLevel% neq 0 (
    echo Service is not installed.
    pause
    exit /b 0
)

echo Stopping service...
sc stop WebKnocker
timeout /t 2 /nobreak >nul

echo Removing service...
sc delete WebKnocker

if %errorLevel% equ 0 (
    echo Service uninstalled successfully!
) else (
    echo ERROR: Failed to uninstall service!
)

echo.
echo Do you want to remove firewall rules? (Y/N)
set /p choice=
if /i "%choice%" equ "Y" (
    echo Removing firewall rules...
    netsh advfirewall firewall delete rule name="!!!-WebKnocker-Allow" >nul 2>&1
    netsh advfirewall firewall delete rule name="!!!-WebKnocker-Block" >nul 2>&1
    echo Firewall rules removed.
)

echo.
pause
