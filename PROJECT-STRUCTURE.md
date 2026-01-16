# Структура проекта WebKnocker

```
WebKnocker/
?
??? ?? Program.cs                          # Точка входа приложения
?   ??? Проверка установки службы
?   ??? Интерактивная установка службы (клавиша 'I')
?   ??? Настройка Windows Service
?   ??? Регистрация DI сервисов
?   ??? Конфигурация Blazor Server
?
??? ?? WebKnocker.csproj                   # Файл проекта
?   ??? Ссылка на Microsoft.Extensions.Hosting.WindowsServices
?
??? ?? Models/
?   ??? ?? WebKnockerSettings.cs           # Модель настроек приложения
?       ??? Password
?       ??? TargetPort
?       ??? AllowRuleName
?       ??? BlockRuleName
?       ??? MaxAttempts
?       ??? LogFilePath
?
??? ?? Services/
?   ??? ?? AuthenticationService.cs        # Сервис аутентификации
?   ?   ??? ValidatePassword()             # Проверка пароля
?   ?   ??? GetRemainingAttempts()         # Оставшиеся попытки
?   ?   ??? RecordAttempt()                # Запись попытки
?   ?   ??? IsBlocked()                    # Проверка блокировки
?   ?
?   ??? ?? FirewallService.cs              # Сервис управления Firewall
?   ?   ??? AddIpToAllowRuleAsync()        # Добавить IP в whitelist
?   ?   ??? AddIpToBlockRuleAsync()        # Добавить IP в blacklist
?   ?   ??? GetRuleIpsAsync()              # Получить список IP
?   ?   ??? CreateAllowRuleAsync()         # Создать правило Allow
?   ?   ??? CreateBlockRuleAsync()         # Создать правило Block
?   ?   ??? AddIpToExistingRuleAsync()     # Добавить IP к существующему
?   ?
?   ??? ?? KnockerLogService.cs            # Сервис логирования
?   ?   ??? LogAttemptAsync()              # Запись события в лог
?   ?
?   ??? ?? WindowsServiceInstaller.cs      # Сервис установки Windows Service
?       ??? InstallServiceAsync()          # Установка службы
?       ??? UninstallServiceAsync()        # Удаление службы
?       ??? IsServiceInstalledAsync()      # Проверка установки
?
??? ?? Components/
?   ??? ?? App.razor                       # Корневой компонент приложения
?   ??? ?? Routes.razor                    # Маршрутизация
?   ??? ?? _Imports.razor                  # Глобальные using директивы
?   ?
?   ??? ?? Pages/
?   ?   ??? ?? Home.razor                  # Главная страница (страница входа)
?   ?   ?   ??? Форма ввода пароля
?   ?   ?   ??? Обработка аутентификации
?   ?   ?   ??? Получение IP клиента
?   ?   ?   ??? Управление Firewall
?   ?   ?   ??? Отображение сообщений
?   ?   ?   ??? CSS стили (градиентный дизайн)
?   ?   ?
?   ?   ??? ?? Error.razor                 # Страница ошибок
?   ?
?   ??? ?? Layout/
?       ??? ?? MainLayout.razor            # Основной layout
?       ??? ?? MainLayout.razor.css        # Стили layout
?
??? ?? wwwroot/                            # Статические файлы
?
??? ?? appsettings.json                    # Конфигурация по умолчанию
?   ??? Настройки WebKnocker
?
??? ?? appsettings.Production.json         # Production конфигурация
?   ??? Настройки для продакшена
?
??? ?? install-service.bat                 # Скрипт установки службы (Batch)
?   ??? Проверка прав администратора
?   ??? Проверка существующей службы
?   ??? Установка и запуск
?
??? ?? uninstall-service.bat              # Скрипт удаления службы (Batch)
?   ??? Остановка службы
?   ??? Удаление службы
?   ??? Опционально удаление правил Firewall
?
??? ?? install-service.ps1                # Скрипт установки службы (PowerShell)
?   ??? То же что .bat, но для PowerShell
?
??? ?? uninstall-service.ps1              # Скрипт удаления службы (PowerShell)
?   ??? То же что .bat, но для PowerShell
?
??? ?? Документация/
    ??? ?? README.md                       # Полная документация
    ?   ??? Описание проекта
    ?   ??? Возможности
    ?   ??? Требования
    ?   ??? Конфигурация
    ?   ??? Установка
    ?   ??? Использование
    ?   ??? Устранение неполадок
    ?
    ??? ?? QUICKSTART.md                   # Быстрый старт
    ?   ??? Минимальная конфигурация
    ?   ??? Быстрая установка
    ?   ??? Основные команды
    ?
    ??? ?? EXAMPLES.md                     # Примеры использования
    ?   ??? Использование через браузер
    ?   ??? PowerShell скрипты
    ?   ??? Bash скрипты
    ?   ??? Автоматизация
    ?   ??? Мониторинг логов
    ?   ??? Управление правилами
    ?   ??? Резервное копирование
    ?
    ??? ?? CONFIGURATIONS.md               # Примеры конфигураций
    ?   ??? RDP (по умолчанию)
    ?   ??? SSH Server
    ?   ??? Web Server
    ?   ??? SQL Server
    ?   ??? Высокая безопасность
    ?   ??? Development
    ?   ??? Production
    ?   ??? За прокси
    ?   ??? HTTPS
    ?   ??? Переменные окружения
    ?
    ??? ?? FEATURES.md                     # Возможности и changelog
    ?   ??? Список возможностей
    ?   ??? Технические детали
    ?   ??? Системные требования
    ?   ??? Производительность
    ?   ??? Рекомендации безопасности
    ?   ??? История версий
    ?
    ??? ?? CHEATSHEET.md                   # Шпаргалка администратора
        ??? Быстрый старт
        ??? Основные команды
        ??? Настройки
        ??? Типичные проблемы
        ??? Рекомендации безопасности
        ??? Мониторинг
        ??? Обслуживание
        ??? Аварийные процедуры
        ??? Чек-лист установки
```

## ?? Детальное описание ключевых файлов

### Program.cs
**Назначение**: Главная точка входа приложения  
**Функционал**:
- Проверяет наличие установленной службы
- Предлагает установку службы (3 секунды на нажатие 'I')
- Настраивает Windows Service Host
- Регистрирует все DI сервисы
- Конфигурирует Blazor Server
- Настраивает ForwardedHeaders для определения реального IP

**Важно**: Должен запускаться с правами администратора для управления Firewall.

---

### FirewallService.cs
**Назначение**: Управление правилами Windows Firewall  
**Методы**:
- `AddIpToAllowRuleAsync()` - Добавляет IP в разрешающее правило
- `AddIpToBlockRuleAsync()` - Добавляет IP в блокирующее правило
- `GetRuleIpsAsync()` - Получает список IP адресов из правила
- `CreateAllowRuleAsync()` - Создает новое разрешающее правило
- `CreateBlockRuleAsync()` - Создает новое блокирующее правило
- `AddIpToExistingRuleAsync()` - Добавляет IP к существующему правилу

**Технология**: Использует `netsh advfirewall` через Process.Start  
**Требования**: Права администратора

---

### AuthenticationService.cs
**Назначение**: Управление аутентификацией и отслеживание попыток  
**Методы**:
- `ValidatePassword()` - Проверяет пароль
- `GetRemainingAttempts()` - Возвращает оставшиеся попытки для IP
- `RecordAttempt()` - Записывает попытку (успешную/неуспешную)
- `IsBlocked()` - Проверяет, заблокирован ли IP

**Хранилище**: In-memory Dictionary (сбрасывается при перезапуске)  
**Thread-safety**: Использует lock для потокобезопасности

---

### KnockerLogService.cs
**Назначение**: Логирование всех событий  
**Методы**:
- `LogAttemptAsync()` - Асинхронная запись события в файл

**Thread-safety**: Использует SemaphoreSlim  
**Формат**: `[timestamp] STATUS - IP: address - message`

---

### WindowsServiceInstaller.cs
**Назначение**: Установка/удаление Windows Service  
**Методы**:
- `InstallServiceAsync()` - Устанавливает службу через sc.exe
- `UninstallServiceAsync()` - Удаляет службу
- `IsServiceInstalledAsync()` - Проверяет установку

**Технология**: Использует `sc.exe` через Process.Start  
**Требования**: Права администратора

---

### Home.razor
**Назначение**: Главная страница приложения (страница входа)  
**Функционал**:
- Красивая форма ввода пароля
- Обработка аутентификации
- Получение IP адреса клиента
- Вызов FirewallService при успехе
- Отображение оставшихся попыток
- Блокировка при превышении лимита
- Логирование через KnockerLogService

**Дизайн**: Градиентный фон, анимации, responsive  
**Режим**: InteractiveServer (Blazor)

---

## ?? Стек технологий

- **.NET 8.0** - Framework
- **ASP.NET Core** - Web framework
- **Blazor Server** - UI framework
- **Windows Firewall** - netsh advfirewall
- **Windows Service** - Microsoft.Extensions.Hosting.WindowsServices

---

## ?? Безопасность

### Уровень приложения
- Аутентификация по паролю
- Ограничение попыток
- Автоматическая блокировка

### Уровень системы
- Windows Firewall правила
- Требование прав администратора
- ForwardedHeaders для реального IP

### Уровень данных
- In-memory хранилище попыток
- Файловое логирование
- Thread-safe операции

---

## ?? Потоки данных

### Успешная аутентификация
```
User ? Browser ? Blazor ? AuthenticationService (validate)
                    ?
              FirewallService (add IP to allow rule)
                    ?
              KnockerLogService (log success)
                    ?
              User (success message)
```

### Неудачная попытка
```
User ? Browser ? Blazor ? AuthenticationService (validate & record)
                    ?
              KnockerLogService (log failed)
                    ?
              Check MaxAttempts
                    ?
         If exceeded ? FirewallService (add IP to block rule)
                    ?
              User (error message / blocked)
```

---

## ?? Расширяемость

### Легко добавить
- Новые провайдеры логирования (ILogger)
- Базу данных вместо in-memory
- API endpoints
- Дополнительные методы аутентификации
- Email/Telegram уведомления
- Web dashboard

### Точки расширения
- Все сервисы через интерфейсы (DI)
- Настройки через IConfiguration
- Модульная архитектура

---

**?? Все файлы организованы логично и следуют best practices .NET разработки!**
