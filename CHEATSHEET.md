# WebKnocker - Шпаргалка Администратора

## ? Быстрый старт

### 1?? Установка
```bash
# Запустите от имени администратора
install-service.bat
```

### 2?? Настройка
Измените пароль в `appsettings.json`:
```json
"Password": "ВАШ_ПАРОЛЬ"
```

### 3?? Доступ
Откройте: `http://localhost:5000`

---

## ?? Основные команды

### Служба Windows
```bash
# Статус
sc query WebKnocker

# Запуск
sc start WebKnocker

# Остановка
sc stop WebKnocker

# Удаление
uninstall-service.bat
```

### Firewall правила
```bash
# Просмотр разрешенных IP
netsh advfirewall firewall show rule name="!!!-WebKnocker-Allow"

# Просмотр заблокированных IP
netsh advfirewall firewall show rule name="!!!-WebKnocker-Block"

# Удаление правил
netsh advfirewall firewall delete rule name="!!!-WebKnocker-Allow"
netsh advfirewall firewall delete rule name="!!!-WebKnocker-Block"
```

### Логи
```powershell
# Просмотр последних записей
Get-Content webknocker.log -Tail 20

# Мониторинг в реальном времени
Get-Content webknocker.log -Wait -Tail 10

# Поиск блокировок
Select-String -Path webknocker.log -Pattern "blocked"
```

---

## ?? Настройки (appsettings.json)

```json
{
  "WebKnocker": {
    "Password": "пароль_для_входа",
    "TargetPort": 3389,              // Порт для защиты
    "AllowRuleName": "имя_правила",
    "BlockRuleName": "имя_правила_блокировки",
    "MaxAttempts": 5,                // Попыток до блокировки
    "LogFilePath": "путь_к_логу"
  }
}
```

---

## ?? Типичные проблемы

### ? "Access Denied" при управлении Firewall
**Решение**: Запустите приложение от администратора
```bash
# PowerShell
Start-Process WebKnocker.exe -Verb RunAs
```

### ? Служба не запускается
**Решение**: Проверьте логи Windows
```powershell
Get-EventLog -LogName Application -Source WebKnocker -Newest 10
```

### ? Не определяется IP клиента
**Решение**: Проверьте за прокси ли вы
```json
"ForwardedHeaders": {
  "ForwardedHeaders": "XForwardedFor"
}
```

### ? Порт 5000 занят
**Решение**: Измените порт
```json
"Urls": "http://localhost:8080"
```

---

## ?? Рекомендации безопасности

### ? ОБЯЗАТЕЛЬНО
- [ ] Изменить пароль по умолчанию
- [ ] Использовать сложный пароль (12+ символов)
- [ ] Запускать с правами администратора
- [ ] Регулярно проверять логи

### ?? РЕКОМЕНДУЕТСЯ
- [ ] Использовать HTTPS в продакшене
- [ ] Ограничить доступ к веб-интерфейсу
- [ ] Настроить автоматическое резервное копирование логов
- [ ] Регулярно обновлять .NET Runtime

### ?? НЕ ДЕЛАТЬ
- [ ] Оставлять пароль по умолчанию
- [ ] Открывать WebKnocker в интернет без защиты
- [ ] Запускать без прав администратора
- [ ] Игнорировать логи

---

## ?? Мониторинг

### Статистика использования
```powershell
# Успешные входы
(Select-String -Path webknocker.log -Pattern "SUCCESS").Count

# Неудачные попытки
(Select-String -Path webknocker.log -Pattern "FAILED").Count

# Заблокированные IP
Select-String -Path webknocker.log -Pattern "IP blocked"
```

### Список разрешенных IP (PowerShell)
```powershell
$rule = Get-NetFirewallRule -DisplayName "!!!-WebKnocker-Allow"
$rule | Get-NetFirewallAddressFilter | Select-Object RemoteAddress
```

### Список заблокированных IP (PowerShell)
```powershell
$rule = Get-NetFirewallRule -DisplayName "!!!-WebKnocker-Block"
$rule | Get-NetFirewallAddressFilter | Select-Object RemoteAddress
```

---

## ?? Обслуживание

### Ежедневно
- Проверить статус службы
- Просмотреть новые записи в логах

### Еженедельно
- Проверить список заблокированных IP
- Очистить старые записи при необходимости
- Проверить размер лог-файла

### Ежемесячно
- Сменить пароль (опционально)
- Архивировать логи
- Проверить обновления .NET
- Проверить правила Firewall

### Архивация логов
```powershell
# Создать архив
$date = Get-Date -Format "yyyyMMdd"
Copy-Item webknocker.log "archive\webknocker-$date.log"
Clear-Content webknocker.log
```

---

## ?? Аварийные процедуры

### Полный сброс
```bash
# 1. Остановить службу
sc stop WebKnocker

# 2. Удалить правила
netsh advfirewall firewall delete rule name="!!!-WebKnocker-Allow"
netsh advfirewall firewall delete rule name="!!!-WebKnocker-Block"

# 3. Очистить логи
del webknocker.log

# 4. Запустить службу
sc start WebKnocker
```

### Разблокировать конкретный IP
```powershell
# PowerShell
$ip = "192.168.1.100"
$rule = Get-NetFirewallRule -DisplayName "!!!-WebKnocker-Block"
$filter = $rule | Get-NetFirewallAddressFilter
$newIps = $filter.RemoteAddress | Where-Object { $_ -ne $ip }
Set-NetFirewallRule -DisplayName "!!!-WebKnocker-Block" -RemoteAddress $newIps
```

### Экстренный доступ (обход WebKnocker)
```bash
# Добавить свой IP напрямую
netsh advfirewall firewall add rule name="Emergency-Access" dir=in action=allow protocol=TCP localport=3389 remoteip=ВАШ_IP
```

---

## ?? Контакты и поддержка

### Документация
- ?? [README.md](README.md) - Полная документация
- ?? [QUICKSTART.md](QUICKSTART.md) - Быстрый старт
- ?? [EXAMPLES.md](EXAMPLES.md) - Примеры использования
- ?? [CONFIGURATIONS.md](CONFIGURATIONS.md) - Примеры конфигураций
- ? [FEATURES.md](FEATURES.md) - Возможности

### Логи Windows
```powershell
# Event Viewer
eventvwr.msc

# Путь: Windows Logs ? Application
# Источник: WebKnocker
```

---

## ?? Чек-лист установки

- [ ] Установлен .NET 8.0 Runtime
- [ ] Приложение запущено от администратора
- [ ] Изменен пароль в appsettings.json
- [ ] Служба установлена и запущена
- [ ] Доступ к http://localhost:5000 работает
- [ ] Успешная аутентификация создала правило Allow
- [ ] Логи записываются в файл
- [ ] Firewall правила созданы корректно

---

**?? Сохраните эту шпаргалку для быстрого доступа!**

Распечатайте и держите под рукой для экстренных случаев.
