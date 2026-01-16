# ?? Чек-лист развертывания WebKnocker

## ?? Перед установкой

### Системные требования
- [ ] Windows 10 (1809+) / Windows 11 / Windows Server 2019+
- [ ] .NET 8.0 Runtime установлен
- [ ] Минимум 50 MB свободного места
- [ ] Права администратора
- [ ] Windows Firewall включен

### Проверка системы
```powershell
# Проверка версии Windows
[System.Environment]::OSVersion.Version

# Проверка .NET 8.0
dotnet --list-runtimes | Select-String "8.0"

# Проверка прав администратора
([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)

# Проверка Firewall
Get-NetFirewallProfile | Select-Object Name, Enabled
```

---

## ?? Установка

### Шаг 1: Распаковка
- [ ] Распаковать архив в целевую папку (например, `C:\WebKnocker\`)
- [ ] Убедиться, что все файлы на месте

### Шаг 2: Конфигурация
- [ ] Открыть `appsettings.json`
- [ ] **ОБЯЗАТЕЛЬНО** изменить пароль:
  ```json
  "Password": "ВАШ_НАДЕЖНЫЙ_ПАРОЛЬ_ЗДЕСЬ"
  ```
- [ ] При необходимости изменить целевой порт (по умолчанию 3389)
- [ ] При необходимости изменить MaxAttempts (по умолчанию 5)
- [ ] Сохранить файл

### Шаг 3: Установка службы

#### Вариант A: Автоматическая установка
- [ ] Запустить PowerShell от администратора
- [ ] Перейти в папку с WebKnocker
- [ ] Выполнить: `.\install-service.ps1`
- [ ] Дождаться сообщения об успешной установке

#### Вариант B: Ручная установка
- [ ] Запустить cmd от администратора
- [ ] Перейти в папку с WebKnocker
- [ ] Выполнить: `install-service.bat`
- [ ] Дождаться сообщения об успешной установке

#### Вариант C: Интерактивная установка
- [ ] Запустить `WebKnocker.exe` от администратора
- [ ] В течение 3 секунд нажать клавишу `I`
- [ ] Дождаться завершения установки

### Шаг 4: Проверка установки
- [ ] Проверить статус службы:
  ```powershell
  Get-Service WebKnocker
  ```
- [ ] Статус должен быть "Running"

---

## ? Функциональное тестирование

### Тест 1: Доступность веб-интерфейса
- [ ] Открыть браузер
- [ ] Перейти на `http://localhost:5000`
- [ ] Должна отобразиться страница с формой входа
- [ ] Проверить, что страница загрузилась корректно

### Тест 2: Успешная аутентификация
- [ ] Ввести правильный пароль
- [ ] Нажать "Knock Knock"
- [ ] Должно появиться сообщение "Access Granted!"
- [ ] Должен отобразиться ваш IP адрес

### Тест 3: Проверка правила Firewall
- [ ] Выполнить:
  ```powershell
  netsh advfirewall firewall show rule name="!!!-WebKnocker-Allow"
  ```
- [ ] Правило должно существовать
- [ ] Ваш IP должен быть в списке RemoteIP

### Тест 4: Неправильный пароль
- [ ] Обновить страницу (F5)
- [ ] Ввести неправильный пароль
- [ ] Должно появиться сообщение об ошибке
- [ ] Должно отобразиться "Remaining attempts: 4"

### Тест 5: Блокировка после превышения лимита
- [ ] Ввести неправильный пароль 5 раз подряд
- [ ] После 5-й попытки должно появиться "Access Blocked"
- [ ] Проверить правило блокировки:
  ```powershell
  netsh advfirewall firewall show rule name="!!!-WebKnocker-Block"
  ```

### Тест 6: Логирование
- [ ] Открыть файл `webknocker.log`
- [ ] Проверить наличие записей о попытках входа
- [ ] Проверить формат записей:
  ```
  [timestamp] STATUS - IP: address - message
  ```

---

## ?? Безопасность

### Проверка безопасности
- [ ] Пароль изменен с дефолтного
- [ ] Пароль сложный (12+ символов, спецсимволы, цифры)
- [ ] Служба запущена от System Account
- [ ] Firewall правила созданы корректно
- [ ] Логи защищены от несанкционированного доступа

### Опциональные меры безопасности
- [ ] Настроить HTTPS (для продакшена)
- [ ] Ограничить доступ к веб-интерфейсу через Firewall
- [ ] Настроить регулярное резервное копирование логов
- [ ] Настроить мониторинг службы
- [ ] Документировать пароль в безопасном месте (password manager)

---

## ?? Мониторинг

### Настройка мониторинга
- [ ] Настроить Task Scheduler для проверки статуса службы
- [ ] Настроить алерты при остановке службы
- [ ] Настроить ротацию логов (опционально)
- [ ] Настроить мониторинг размера лог-файла

### PowerShell скрипт для мониторинга
```powershell
# Сохранить как monitor-webknocker.ps1
$service = Get-Service WebKnocker -ErrorAction SilentlyContinue

if ($service -eq $null) {
    Write-Host "? Service not found!" -ForegroundColor Red
} elseif ($service.Status -ne 'Running') {
    Write-Host "?? Service is not running!" -ForegroundColor Yellow
    # Можно добавить автоматический перезапуск
    Start-Service WebKnocker
} else {
    Write-Host "? Service is running" -ForegroundColor Green
}

# Проверка размера логов
$logSize = (Get-Item webknocker.log).Length / 1MB
if ($logSize -gt 100) {
    Write-Host "?? Log file is large: $([math]::Round($logSize, 2)) MB" -ForegroundColor Yellow
}
```

---

## ?? Обслуживание

### Еженедельные задачи
- [ ] Проверить статус службы
- [ ] Просмотреть логи на предмет подозрительной активности
- [ ] Проверить список заблокированных IP
- [ ] Проверить размер лог-файла

### Ежемесячные задачи
- [ ] Архивировать старые логи
- [ ] Проверить обновления .NET Runtime
- [ ] Проверить, что правила Firewall не были изменены
- [ ] Опционально: сменить пароль

### Скрипт архивации логов
```powershell
# Сохранить как archive-logs.ps1
$date = Get-Date -Format "yyyyMMdd-HHmmss"
$archiveDir = "archive"

if (-not (Test-Path $archiveDir)) {
    New-Item -ItemType Directory -Path $archiveDir
}

if (Test-Path "webknocker.log") {
    Copy-Item "webknocker.log" "$archiveDir\webknocker-$date.log"
    Clear-Content "webknocker.log"
    Write-Host "? Logs archived to $archiveDir\webknocker-$date.log"
}
```

---

## ?? Аварийное восстановление

### План действий при сбое

#### Служба не запускается
```powershell
# 1. Проверить логи Windows
Get-EventLog -LogName Application -Source WebKnocker -Newest 10

# 2. Проверить конфигурацию
Test-Json -Path appsettings.json

# 3. Переустановить службу
.\uninstall-service.ps1
.\install-service.ps1
```

#### Firewall правила повреждены
```powershell
# 1. Удалить старые правила
netsh advfirewall firewall delete rule name="!!!-WebKnocker-Allow"
netsh advfirewall firewall delete rule name="!!!-WebKnocker-Block"

# 2. Перезапустить службу
Restart-Service WebKnocker

# 3. Выполнить тестовую аутентификацию
```

#### Полный сброс
```powershell
# Выполнить полный сброс
.\uninstall-service.ps1
Remove-Item webknocker.log -Force
netsh advfirewall firewall delete rule name="!!!-WebKnocker-Allow"
netsh advfirewall firewall delete rule name="!!!-WebKnocker-Block"
.\install-service.ps1
```

---

## ?? Документация

### Файлы документации
- [ ] README.md прочитан
- [ ] QUICKSTART.md прочитан
- [ ] CHEATSHEET.md распечатан для быстрого доступа
- [ ] Пароль задокументирован в безопасном месте

### Контакты
- [ ] Записаны контакты администратора
- [ ] Записано расположение резервных копий
- [ ] Записаны учетные данные для доступа

---

## ? Финальная проверка

### Перед запуском в продакшен
- [ ] Все тесты пройдены успешно
- [ ] Пароль изменен и безопасен
- [ ] Служба работает стабильно
- [ ] Логирование работает
- [ ] Firewall правила созданы
- [ ] Мониторинг настроен
- [ ] Документация подготовлена
- [ ] План аварийного восстановления готов
- [ ] Резервные копии настроены
- [ ] Все заинтересованные лица уведомлены

### Подписи
```
Установлено: _________ (дата)
Установил: _________ (имя)
Проверено: _________ (дата)
Проверил: _________ (имя)
```

---

## ?? Готово!

Если все пункты отмечены ?, WebKnocker готов к использованию!

### Быстрый доступ
- **Веб-интерфейс**: http://localhost:5000
- **Логи**: `webknocker.log`
- **Служба**: `Get-Service WebKnocker`
- **Правила**: `netsh advfirewall firewall show rule name="!!!-WebKnocker-Allow"`

---

**?? В случае проблем обращайтесь к [CHEATSHEET.md](CHEATSHEET.md)**
