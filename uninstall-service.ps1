# WebKnocker Service Uninstallation Script
# Run this script as Administrator

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "WebKnocker Service Uninstallation" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check for administrator privileges
$isAdmin = ([Security.Principal.WindowsPrincipal] [Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $isAdmin) {
    Write-Host "ERROR: This script must be run as Administrator!" -ForegroundColor Red
    Write-Host "Right-click PowerShell and select 'Run as Administrator'" -ForegroundColor Yellow
    Read-Host "Press Enter to exit"
    exit 1
}

# Check if service exists
$serviceName = "WebKnocker"
$service = Get-Service -Name $serviceName -ErrorAction SilentlyContinue

if (-not $service) {
    Write-Host "Service is not installed." -ForegroundColor Yellow
    Read-Host "Press Enter to exit"
    exit 0
}

# Stop service
Write-Host "Stopping service..." -ForegroundColor Yellow
Stop-Service -Name $serviceName -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 2

# Remove service
Write-Host "Removing service..." -ForegroundColor Yellow
sc.exe delete $serviceName | Out-Null

if ($LASTEXITCODE -eq 0) {
    Write-Host "Service uninstalled successfully!" -ForegroundColor Green
} else {
    Write-Host "ERROR: Failed to uninstall service!" -ForegroundColor Red
}

# Ask about firewall rules
Write-Host ""
$removeRules = Read-Host "Do you want to remove firewall rules? (Y/N)"

if ($removeRules -eq "Y" -or $removeRules -eq "y") {
    Write-Host "Removing firewall rules..." -ForegroundColor Yellow
    
    netsh advfirewall firewall delete rule name="!!!-WebKnocker-Allow" 2>&1 | Out-Null
    netsh advfirewall firewall delete rule name="!!!-WebKnocker-Block" 2>&1 | Out-Null
    
    Write-Host "Firewall rules removed." -ForegroundColor Green
}

Write-Host ""
Read-Host "Press Enter to exit"
