# WebKnocker Service Installation Script
# Run this script as Administrator

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "WebKnocker Service Installation" -ForegroundColor Cyan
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

if ($service) {
    Write-Host "Service already installed!" -ForegroundColor Yellow
    $reinstall = Read-Host "Do you want to reinstall? (Y/N)"
    
    if ($reinstall -ne "Y" -and $reinstall -ne "y") {
        Write-Host "Installation cancelled." -ForegroundColor Yellow
        Read-Host "Press Enter to exit"
        exit 0
    }
    
    Write-Host "Stopping service..." -ForegroundColor Yellow
    Stop-Service -Name $serviceName -Force -ErrorAction SilentlyContinue
    Start-Sleep -Seconds 2
    
    Write-Host "Removing old service..." -ForegroundColor Yellow
    sc.exe delete $serviceName | Out-Null
    Start-Sleep -Seconds 2
}

# Install service
Write-Host "Installing service..." -ForegroundColor Green
$exePath = Join-Path $PSScriptRoot "WebKnocker.exe"

if (-not (Test-Path $exePath)) {
    Write-Host "ERROR: WebKnocker.exe not found in current directory!" -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}

$result = sc.exe create $serviceName binPath= "$exePath" start= auto DisplayName= "WebKnocker Port Knocker"

if ($LASTEXITCODE -eq 0) {
    Write-Host "Service installed successfully!" -ForegroundColor Green
    Write-Host ""
    Write-Host "Starting service..." -ForegroundColor Green
    
    Start-Service -Name $serviceName -ErrorAction SilentlyContinue
    
    if ($?) {
        Write-Host "Service started successfully!" -ForegroundColor Green
        Write-Host ""
        Write-Host "You can access WebKnocker at: http://localhost:5000" -ForegroundColor Cyan
        Write-Host ""
        Write-Host "Service Status:" -ForegroundColor Yellow
        Get-Service -Name $serviceName | Format-Table -AutoSize
    } else {
        Write-Host "Warning: Service installed but failed to start." -ForegroundColor Yellow
        Write-Host "Please check the logs for errors." -ForegroundColor Yellow
    }
} else {
    Write-Host "ERROR: Failed to install service!" -ForegroundColor Red
}

Write-Host ""
Read-Host "Press Enter to exit"
