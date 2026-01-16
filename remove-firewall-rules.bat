@echo off
REM Remove all WebKnocker firewall rules
REM Must be run as Administrator

echo Removing WebKnocker firewall rules...
echo.

netsh advfirewall firewall delete rule name="!!!-WebKnocker-Allow"
netsh advfirewall firewall delete rule name="!!!-WebKnocker-Block"
netsh advfirewall firewall delete rule name="!!!-WebKnocker-DenyAll"
netsh advfirewall firewall delete rule name="!!!-WebKnocker-WebAccess"

echo.
echo Done! All WebKnocker firewall rules have been removed.
echo.
pause
