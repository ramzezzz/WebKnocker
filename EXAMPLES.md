# Примеры использования WebKnocker

## Через веб-браузер

Просто откройте `http://localhost:5000` и введите пароль.

## Через PowerShell

### Отправка запроса с паролем

```powershell
# Базовый пример
$password = "YourSecurePassword123"
$body = @{
    password = $password
} | ConvertTo-Json

$response = Invoke-WebRequest -Uri "http://localhost:5000" -Method Post -Body $body -ContentType "application/json"
Write-Host $response.StatusCode
```

## Через curl

### Linux/Mac
```bash
curl -X POST http://localhost:5000 \
  -H "Content-Type: application/json" \
  -d '{"password":"YourSecurePassword123"}'
```

### Windows (cmd)
```cmd
curl -X POST http://localhost:5000 ^
  -H "Content-Type: application/json" ^
  -d "{\"password\":\"YourSecurePassword123\"}"
```

## Интеграция в скрипты

### PowerShell скрипт для автоматического доступа

```powershell
# knock.ps1
param(
    [string]$Server = "localhost:5000",
    [string]$Password = "YourSecurePassword123"
)

Write-Host "Knocking on $Server..." -ForegroundColor Cyan

try {
    $uri = "http://$Server"
    $response = Invoke-WebRequest -Uri $uri -Method Get -TimeoutSec 5
    
    if ($response.StatusCode -eq 200) {
        Write-Host "? Access granted! Your IP has been added to the whitelist." -ForegroundColor Green
    }
} catch {
    Write-Host "? Failed to knock: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}
```

Использование:
```powershell
.\knock.ps1 -Server "myserver.com:5000" -Password "MyPassword"
```

### Bash скрипт (Linux)

```bash
#!/bin/bash
# knock.sh

SERVER="${1:-localhost:5000}"
PASSWORD="${2:-YourSecurePassword123}"

echo "Knocking on $SERVER..."

RESPONSE=$(curl -s -o /dev/null -w "%{http_code}" "http://$SERVER")

if [ "$RESPONSE" = "200" ]; then
    echo "? Access granted!"
else
    echo "? Failed to knock (HTTP $RESPONSE)"
    exit 1
fi
```

Использование:
```bash
chmod +x knock.sh
./knock.sh myserver.com:5000 MyPassword
```

## Проверка доступа после knocking

### PowerShell - проверка RDP доступа
```powershell
$server = "192.168.1.100"
$port = 3389

$tcpClient = New-Object System.Net.Sockets.TcpClient
try {
    $tcpClient.Connect($server, $port)
    Write-Host "? Port $port is accessible on $server" -ForegroundColor Green
    $tcpClient.Close()
} catch {
    Write-Host "? Port $port is not accessible on $server" -ForegroundColor Red
}
```

### Bash - проверка SSH доступа
```bash
#!/bin/bash
SERVER="192.168.1.100"
PORT="22"

nc -zv $SERVER $PORT
if [ $? -eq 0 ]; then
    echo "? Port $PORT is accessible"
else
    echo "? Port $PORT is not accessible"
fi
```

## Автоматизация через Task Scheduler (Windows)

Создайте задачу для автоматического knocking при входе:

```powershell
# Создание задачи
$action = New-ScheduledTaskAction -Execute "PowerShell.exe" `
    -Argument "-File C:\Path\To\knock.ps1 -Server myserver.com:5000 -Password MyPassword"

$trigger = New-ScheduledTaskTrigger -AtLogOn

$principal = New-ScheduledTaskPrincipal -UserId "$env:USERNAME" -RunLevel Highest

Register-ScheduledTask -TaskName "WebKnocker Auto Knock" `
    -Action $action `
    -Trigger $trigger `
    -Principal $principal `
    -Description "Automatically knock on WebKnocker at logon"
```

## Мониторинг логов

### PowerShell - мониторинг в реальном времени
```powershell
Get-Content -Path "webknocker.log" -Wait -Tail 20 | ForEach-Object {
    if ($_ -match "SUCCESS") {
        Write-Host $_ -ForegroundColor Green
    } elseif ($_ -match "FAILED") {
        Write-Host $_ -ForegroundColor Red
    } else {
        Write-Host $_
    }
}
```

### PowerShell - анализ логов
```powershell
# Подсчет успешных входов
$successCount = (Select-String -Path "webknocker.log" -Pattern "SUCCESS" | Measure-Object).Count
Write-Host "Total successful attempts: $successCount" -ForegroundColor Green

# Подсчет неудачных попыток
$failedCount = (Select-String -Path "webknocker.log" -Pattern "FAILED" | Measure-Object).Count
Write-Host "Total failed attempts: $failedCount" -ForegroundColor Red

# Список заблокированных IP
Select-String -Path "webknocker.log" -Pattern "IP blocked" | ForEach-Object {
    if ($_ -match "IP: ([\d\.]+)") {
        Write-Host "Blocked IP: $($Matches[1])" -ForegroundColor Yellow
    }
}
```

## Просмотр правил Firewall

### PowerShell - список разрешенных IP
```powershell
$ruleName = "!!!-WebKnocker-Allow"
$rule = Get-NetFirewallRule -DisplayName $ruleName -ErrorAction SilentlyContinue

if ($rule) {
    $addressFilter = $rule | Get-NetFirewallAddressFilter
    Write-Host "Allowed IPs:" -ForegroundColor Green
    $addressFilter.RemoteAddress | ForEach-Object {
        Write-Host "  $_" -ForegroundColor Cyan
    }
} else {
    Write-Host "Allow rule not found" -ForegroundColor Yellow
}
```

### PowerShell - список заблокированных IP
```powershell
$ruleName = "!!!-WebKnocker-Block"
$rule = Get-NetFirewallRule -DisplayName $ruleName -ErrorAction SilentlyContinue

if ($rule) {
    $addressFilter = $rule | Get-NetFirewallAddressFilter
    Write-Host "Blocked IPs:" -ForegroundColor Red
    $addressFilter.RemoteAddress | ForEach-Object {
        Write-Host "  $_" -ForegroundColor Yellow
    }
} else {
    Write-Host "Block rule not found (no IPs blocked yet)" -ForegroundColor Green
}
```

## Ручное управление правилами

### Добавить IP в whitelist вручную
```powershell
$ruleName = "!!!-WebKnocker-Allow"
$newIP = "192.168.1.200"

$rule = Get-NetFirewallRule -DisplayName $ruleName -ErrorAction SilentlyContinue
if ($rule) {
    $addressFilter = $rule | Get-NetFirewallAddressFilter
    $currentIPs = $addressFilter.RemoteAddress
    $newIPs = $currentIPs + $newIP
    
    Set-NetFirewallRule -DisplayName $ruleName -RemoteAddress $newIPs
    Write-Host "IP $newIP added to allow list" -ForegroundColor Green
} else {
    Write-Host "Rule not found" -ForegroundColor Red
}
```

### Удалить IP из blacklist
```powershell
$ruleName = "!!!-WebKnocker-Block"
$ipToRemove = "192.168.1.200"

$rule = Get-NetFirewallRule -DisplayName $ruleName -ErrorAction SilentlyContinue
if ($rule) {
    $addressFilter = $rule | Get-NetFirewallAddressFilter
    $currentIPs = $addressFilter.RemoteAddress
    $newIPs = $currentIPs | Where-Object { $_ -ne $ipToRemove }
    
    Set-NetFirewallRule -DisplayName $ruleName -RemoteAddress $newIPs
    Write-Host "IP $ipToRemove removed from block list" -ForegroundColor Green
} else {
    Write-Host "Rule not found" -ForegroundColor Red
}
```

## Резервное копирование конфигурации

```powershell
# Экспорт правил Firewall
netsh advfirewall firewall show rule name="!!!-WebKnocker-Allow" > webknocker-allow-rule.txt
netsh advfirewall firewall show rule name="!!!-WebKnocker-Block" > webknocker-block-rule.txt

# Копирование логов
Copy-Item -Path "webknocker.log" -Destination "backup\webknocker-$(Get-Date -Format 'yyyyMMdd').log"
```

## Полная очистка

```powershell
# Удаление всех правил и сброс
Write-Host "Removing firewall rules..." -ForegroundColor Yellow
netsh advfirewall firewall delete rule name="!!!-WebKnocker-Allow"
netsh advfirewall firewall delete rule name="!!!-WebKnocker-Block"

# Архивирование логов
if (Test-Path "webknocker.log") {
    Move-Item -Path "webknocker.log" -Destination "webknocker.log.old" -Force
}

Write-Host "Cleanup complete!" -ForegroundColor Green
```
