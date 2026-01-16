# Защита порта по умолчанию

## Как это работает

WebKnocker использует встроенную политику Windows Firewall "**Block all inbound connections by default**" для защиты порта. При запуске автоматически создаётся Allow правило с **localhost (127.0.0.1)** для обеспечения локального доступа.

### Создаваемые правила Firewall:

1. **!!!-WebKnocker-Allow** (создаётся при старте с 127.0.0.1)
   - Изначально содержит **localhost (127.0.0.1)** - локальные подключения разрешены
   - При авторизации добавляются IP авторизованных пользователей
   - Разрешает подключения к защищаемому порту **только** для указанных IP
   - Действие: Allow для конкретных IP

2. **!!!-WebKnocker-WebAccess** (создаётся при старте)
   - Разрешает **ВСЕМ** доступ к веб-интерфейсу (порт 5000 по умолчанию)
   - Но заблокированные IP не смогут подключиться (Block правило имеет приоритет)
   - Действие: Allow

3. **!!!-WebKnocker-Block** (создаётся при превышении попыток)
   - Блокирует **ВСЕ порты** для конкретных IP, превысивших лимит попыток
   - Блокирует и веб-интерфейс, и защищаемый порт
   - Действие: Block для конкретных IP

### ?? Важно: DenyAll правило НЕ создаётся!

**Почему?** В Windows Firewall правила Block всегда имеют приоритет над Allow. Если создать DenyAll правило, оно заблокирует доступ даже для IP в Allow списке.

**Решение:** 
- Используем стандартную политику Windows Firewall (Block all inbound by default)
- Создаём Allow правило с localhost (127.0.0.1) для локального доступа
- При авторизации добавляем IP пользователей в Allow правило
- Только явно разрешённые IP получают доступ

## Порядок применения правил

Windows Firewall применяет правила в следующем порядке:

1. **Block правила** (!!!-WebKnocker-Block) - НАИВЫСШИЙ ПРИОРИТЕТ
   - Если IP в чёрном списке ? блокировка ВСЕХ портов
   
2. **Allow правила** (!!!-WebKnocker-Allow, !!!-WebKnocker-WebAccess)
   - Если IP в Allow списке ? доступ разрешён
   
3. **Политика по умолчанию** (Windows Firewall default policy)
   - Если нет ни Allow, ни Block ? блокировка

### Примеры доступа:

| IP адрес | Статус | Доступ к веб (5000) | Доступ к RDP (3389) |
|----------|--------|---------------------|---------------------|
| 127.0.0.1 | Localhost | ? Разрешён | ? Разрешён (по умолчанию) |
| 192.168.1.100 | Обычный | ? Разрешён (WebAccess) | ? Заблокирован (нет в Allow) |
| 192.168.1.101 | Авторизован | ? Разрешён (WebAccess) | ? Разрешён (в Allow) |
| 192.168.1.102 | В Block списке | ? Заблокирован (Block) | ? Заблокирован (Block) |

## Проверка правил

### Проверить все правила WebKnocker:
```cmd
netsh advfirewall firewall show rule name=all | findstr "WebKnocker"
```

### Проверить Allow правило (должен быть localhost + авторизованные IP):
```cmd
netsh advfirewall firewall show rule name="!!!-WebKnocker-Allow" verbose
```

Вывод должен содержать:
```
RemoteIP: 127.0.0.1,192.168.1.101,192.168.1.105
```

### Проверить политику Firewall по умолчанию:
```cmd
netsh advfirewall show currentprofile
```

Должно быть: `InboundUserNotification = Disable` или `BlockInbound = Yes`

### Проверить заблокированные IP:
```cmd
netsh advfirewall firewall show rule name="!!!-WebKnocker-Block" verbose
```

## Настройка

В `appsettings.json`:
```json
{
  "Urls": "http://*:5000",  // Порт веб-интерфейса (извлекается автоматически)
  "WebKnocker": {
    "TargetPort": 3389,                             // Порт для защиты
    "WebAccessRuleName": "!!!-WebKnocker-WebAccess", // Правило для веб-доступа
    "AllowRuleName": "!!!-WebKnocker-Allow",        // Правило для разрешённых IP
    "BlockRuleName": "!!!-WebKnocker-Block"         // Правило для заблокированных IP
  }
}
```

**Примечание:** `DenyAllRuleName` больше не используется и может быть удалён из конфигурации.

## Ручное управление правилами

### Удалить все правила WebKnocker:
```cmd
# Запустите от администратора:
remove-firewall-rules.bat
```

### Или вручную:
```cmd
netsh advfirewall firewall delete rule name="!!!-WebKnocker-Allow"
netsh advfirewall firewall delete rule name="!!!-WebKnocker-Block"
netsh advfirewall firewall delete rule name="!!!-WebKnocker-WebAccess"
```

### Создать Allow правило вручную (с localhost):
```cmd
netsh advfirewall firewall add rule name="!!!-WebKnocker-Allow" dir=in action=allow protocol=TCP localport=3389 remoteip=127.0.0.1
```

### Добавить IP в Allow правило:
```cmd
netsh advfirewall firewall set rule name="!!!-WebKnocker-Allow" new remoteip=127.0.0.1,192.168.1.100,192.168.1.105
```

## Важные моменты

?? **При первом запуске:**
- Создаётся WebAccess правило ? веб-интерфейс доступен всем
- Создаётся Allow правило с **localhost (127.0.0.1)** ? локальный доступ разрешён
- НЕ создаётся DenyAll правило (используется политика Windows Firewall)
- Порт 3389 заблокирован для всех удалённых IP (политика по умолчанию)
- Локальные подключения (localhost) работают сразу

?? **При авторизации:**
- IP пользователя добавляется в Allow правило (вместе с 127.0.0.1)
- Пользователь получает доступ к порту 3389
- Веб-интерфейс остаётся доступен для всех

?? **При блокировке (превышение попыток):**
- Создаётся Block правило с IP нарушителя для ВСЕХ портов
- IP блокируется **полностью** - ни веб, ни RDP
- Даже с правильным паролем доступ запрещён

?? **Localhost всегда разрешён:**
- 127.0.0.1 добавляется в Allow правило при создании
- Локальные подключения к порту 3389 работают всегда
- Полезно для администрирования и тестирования

?? **При удалении службы:**
- Правила НЕ удаляются автоматически
- Используйте `remove-firewall-rules.bat` для очистки

## Требования к Windows Firewall

### Обязательно:
? Windows Firewall должен быть **включён**  
? Политика по умолчанию: **Block inbound connections**

### Проверка:
```cmd
netsh advfirewall show currentprofile state
```
Должно быть: `State = ON`

### Если Firewall выключен:
```cmd
netsh advfirewall set currentprofile state on
```

## Безопасность

### Что защищено:
? Порт 3389 (RDP) заблокирован для всех удалённых IP по умолчанию  
? Localhost (127.0.0.1) всегда имеет доступ - для администрирования  
? Веб-интерфейс (5000) доступен всем (кроме заблокированных)  
? Доступ к RDP только после ввода пароля  
? Ограничение попыток ввода пароля  
? Автоматическая блокировка при превышении попыток  
? Заблокированные IP не могут даже зайти на веб-интерфейс  
? Allow правила работают корректно (нет конфликта с DenyAll)

### Что НЕ защищено:
? Localhost (127.0.0.1) имеет полный доступ - не защищён  
? Другие порты остаются открытыми (если есть другие Allow правила)  
? Атаки на сам веб-интерфейс (DDoS, bruteforce)  

### Рекомендации:
1. Используйте сложный пароль
2. Измените порт веб-интерфейса на нестандартный
3. Настройте дополнительную защиту для веб-порта (rate limiting)
4. Регулярно проверяйте логи (`webknocker.log`)
5. Используйте HTTPS для веб-интерфейса (в продакшене)
6. Периодически проверяйте список заблокированных IP
7. **НЕ отключайте Windows Firewall!**
8. Localhost доступ нужен для администрирования - не удаляйте 127.0.0.1 из Allow

## Миграция со старой версии (с DenyAll)

Если у вас была установлена старая версия WebKnocker с правилом DenyAll:

### 1. Удалите старое DenyAll правило:
```cmd
netsh advfirewall firewall delete rule name="!!!-WebKnocker-DenyAll"
```

### 2. Перезапустите WebKnocker:
```cmd
sc stop WebKnocker
sc start WebKnocker
```

WebKnocker автоматически:
- Обнаружит и удалит старое DenyAll правило
- Создаст новое Allow правило с localhost (127.0.0.1)

## Примеры сценариев

### Сценарий 1: Первый запуск
```
1. Запуск WebKnocker
   ? Создаётся WebAccess (порт 5000 открыт всем)
   ? Создаётся Allow с 127.0.0.1 (localhost имеет доступ к порту 3389)
   ? Проверяется политика Windows Firewall
2. Администратор может подключиться по RDP с localhost
   ? Доступ разрешён (127.0.0.1 в Allow правиле)
3. Удалённый пользователь открывает http://server:5000
   ? Доступ разрешён (WebAccess правило)
4. Пользователь вводит пароль
   ? IP добавляется в Allow правило: 127.0.0.1,192.168.1.100
5. Пользователь может подключиться по RDP (порт 3389)
   ? Доступ разрешён (IP в Allow правиле)
```

### Сценарий 2: Локальное администрирование
```
1. Администратор на сервере запускает mstsc.exe
2. Подключается к localhost (127.0.0.1:3389)
3. Windows Firewall проверяет Allow правило
4. ? 127.0.0.1 в списке ? доступ разрешён
5. RDP соединение устанавливается без веб-авторизации
```

### Сценарий 3: Попытка несанкционированного доступа к RDP
```
1. Злоумышленник (192.168.1.200) пытается подключиться к порту 3389
2. Windows Firewall проверяет правила:
   - Block: нет этого IP
   - Allow: 127.0.0.1,192.168.1.100 (нет 192.168.1.200)
   - Политика по умолчанию: Block
3. ? Соединение отклонено
4. Никаких следов в логах RDP
```

### Сценарий 4: Превышение лимита попыток
```
1. Пользователь (192.168.1.150) 5 раз ввёл неверный пароль
2. Создаётся Block правило с IP 192.168.1.150
3. IP блокируется полностью - все порты
4. Пользователь не может даже открыть веб-интерфейс
5. В логах: "IP blocked after max attempts"
6. Localhost (127.0.0.1) остаётся доступен для администрирования
```

### Сценарий 5: Проблема с конфликтом правил (РЕШЕНА)
```
Старая версия:
1. Создавалось DenyAll правило (Block action)
2. Создавалось Allow правило (Allow action)
3. ? Block имеет приоритет ? Allow не работает!

Новая версия:
1. НЕ создаётся DenyAll правило
2. Создаётся Allow с localhost (127.0.0.1)
3. Используется политика Windows Firewall (Block по умолчанию)
4. При авторизации IP добавляются в Allow
5. ? Allow работает корректно!
```

## Логирование

Все операции с Firewall логируются в `webknocker.log`:
- Создание Allow правила с localhost
- Проверка и удаление старого DenyAll правила
- Добавление IP в Allow/Block
- Ошибки при работе с Firewall
- Информация о портах

### Пример лога:
```
[2024-12-04 10:00:00] INFO - Web interface will be accessible on port 5000
[2024-12-04 10:00:01] INFO - Web interface access rule created successfully
[2024-12-04 10:00:02] INFO - Checking Windows Firewall default policy for port 3389...
[2024-12-04 10:00:02] INFO - Creating default Allow rule with localhost (127.0.0.1)...
[2024-12-04 10:00:03] INFO - Default Allow rule created with localhost. Port 3389 is accessible from localhost.
[2024-12-04 10:00:03] INFO - Port 3389 protection relies on Windows Firewall default policy
[2024-12-04 10:05:15] INFO - IP 192.168.1.100 added to allow rule
[2024-12-04 10:15:30] WARN - IP 192.168.1.102 blocked after max attempts
```

## Устранение проблем

### Проблема: Allow правила не работают
**Причина:** Осталось старое DenyAll правило  
**Решение:**
```cmd
netsh advfirewall firewall delete rule name="!!!-WebKnocker-DenyAll"
sc restart WebKnocker
```

### Проблема: Localhost не может подключиться
**Причина:** 127.0.0.1 удалён из Allow правила или правило не создано  
**Решение:**
```cmd
netsh advfirewall firewall set rule name="!!!-WebKnocker-Allow" new remoteip=127.0.0.1
# Или пересоздать правило
netsh advfirewall firewall delete rule name="!!!-WebKnocker-Allow"
sc restart WebKnocker
```

### Проблема: Всем доступен порт 3389
**Причина:** Windows Firewall выключен или политика разрешает входящие соединения  
**Решение:**
```cmd
netsh advfirewall set currentprofile state on
netsh advfirewall set currentprofile firewallpolicy blockinbound,allowoutbound
```

### Проблема: Никто не может подключиться к веб-интерфейсу
**Причина:** Не создано WebAccess правило  
**Решение:**
```cmd
netsh advfirewall firewall add rule name="!!!-WebKnocker-WebAccess" dir=in action=allow protocol=TCP localport=5000
```

---

**Важно:** Все операции с Firewall требуют прав администратора!
