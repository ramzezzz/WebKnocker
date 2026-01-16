# Remove all WebKnocker firewall rules
# Must be run as Administrator

Write-Host "Removing WebKnocker firewall rules..." -ForegroundColor Yellow
Write-Host ""

try {
    netsh advfirewall firewall delete rule name="!!!-WebKnocker-Allow" 2>$null
    netsh advfirewall firewall delete rule name="!!!-WebKnocker-Block" 2>$null
    netsh advfirewall firewall delete rule name="!!!-WebKnocker-DenyAll" 2>$null
    netsh advfirewall firewall delete rule name="!!!-WebKnocker-WebAccess" 2>$null
    
    Write-Host ""
    Write-Host "Done! All WebKnocker firewall rules have been removed." -ForegroundColor Green
}
catch {
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""
Read-Host "Press Enter to exit"
