# Примеры конфигурации WebKnocker для различных сценариев

## 1. RDP (Remote Desktop) - По умолчанию

```json
{
  "WebKnocker": {
    "Password": "MySecureRdpPassword123!",
    "TargetPort": 3389,
    "AllowRuleName": "!!!-WebKnocker-RDP-Allow",
    "BlockRuleName": "!!!-WebKnocker-RDP-Block",
    "MaxAttempts": 5,
    "LogFilePath": "logs/rdp-knocker.log"
  }
}
```

**Описание**: Защита RDP порта. После успешной аутентификации IP добавляется в whitelist для доступа к Remote Desktop.

---

## 2. SSH Server (Port 22)

```json
{
  "WebKnocker": {
    "Password": "MySecureSshPassword123!",
    "TargetPort": 22,
    "AllowRuleName": "!!!-WebKnocker-SSH-Allow",
    "BlockRuleName": "!!!-WebKnocker-SSH-Block",
    "MaxAttempts": 3,
    "LogFilePath": "logs/ssh-knocker.log"
  }
}
```

**Описание**: Защита SSH сервера на Windows. Меньше попыток для более строгого контроля.

---

## 3. Веб-сервер (HTTP/HTTPS)

```json
{
  "WebKnocker": {
    "Password": "WebServerAccess2024!",
    "TargetPort": 443,
    "AllowRuleName": "!!!-WebKnocker-Web-Allow",
    "BlockRuleName": "!!!-WebKnocker-Web-Block",
    "MaxAttempts": 5,
    "LogFilePath": "C:/inetpub/logs/webknocker.log"
  }
}
```

**Описание**: Защита веб-сервера. Можно использовать для ограничения доступа к административным панелям.

---

## 4. SQL Server (Port 1433)

```json
{
  "WebKnocker": {
    "Password": "SqlServerKnock2024!",
    "TargetPort": 1433,
    "AllowRuleName": "!!!-WebKnocker-SQL-Allow",
    "BlockRuleName": "!!!-WebKnocker-SQL-Block",
    "MaxAttempts": 3,
    "LogFilePath": "C:/SQLLogs/knocker.log"
  }
}
```

**Описание**: Защита SQL Server от несанкционированного доступа. Строгий лимит попыток.

---

## 5. Множественные порты

```json
{
  "WebKnocker": {
    "Password": "MultiPortAccess123!",
    "TargetPort": "3389,22,443,1433",
    "AllowRuleName": "!!!-WebKnocker-Multi-Allow",
    "BlockRuleName": "!!!-WebKnocker-Multi-Block",
    "MaxAttempts": 5,
    "LogFilePath": "logs/multi-port-knocker.log"
  }
}
```

**Примечание**: Для поддержки множественных портов потребуется модификация FirewallService. Сейчас поддерживается один порт.

---

## 6. Высокая безопасность (строгий режим)

```json
{
  "WebKnocker": {
    "Password": "V3ryC0mpl3xP@ssw0rd!2024#Secure",
    "TargetPort": 3389,
    "AllowRuleName": "!!!-WebKnocker-Strict-Allow",
    "BlockRuleName": "!!!-WebKnocker-Strict-Block",
    "MaxAttempts": 2,
    "LogFilePath": "C:/SecureLogs/knocker.log"
  }
}
```

**Описание**: Максимальная безопасность - только 2 попытки, очень сложный пароль.

---

## 7. Development режим

```json
{
  "WebKnocker": {
    "Password": "dev123",
    "TargetPort": 3389,
    "AllowRuleName": "!!!-WebKnocker-Dev-Allow",
    "BlockRuleName": "!!!-WebKnocker-Dev-Block",
    "MaxAttempts": 10,
    "LogFilePath": "dev-knocker.log"
  }
}
```

**Описание**: Для разработки - простой пароль, больше попыток. НЕ ИСПОЛЬЗОВАТЬ в продакшене!

---

## 8. Production с подробным логированием

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "WebKnocker": "Debug"
    }
  },
  "WebKnocker": {
    "Password": "Pr0duct10nP@ss!2024",
    "TargetPort": 3389,
    "AllowRuleName": "!!!-WebKnocker-Prod-Allow",
    "BlockRuleName": "!!!-WebKnocker-Prod-Block",
    "MaxAttempts": 5,
    "LogFilePath": "C:/Logs/Production/webknocker.log"
  }
}
```

**Описание**: Продакшн конфигурация с детальным логированием.

---

## 9. За прокси/Load Balancer

```json
{
  "WebKnocker": {
    "Password": "ProxySecure2024!",
    "TargetPort": 3389,
    "AllowRuleName": "!!!-WebKnocker-Proxy-Allow",
    "BlockRuleName": "!!!-WebKnocker-Proxy-Block",
    "MaxAttempts": 5,
    "LogFilePath": "logs/proxy-knocker.log"
  },
  "ForwardedHeaders": {
    "ForwardedHeaders": "XForwardedFor, XForwardedProto",
    "KnownProxies": ["10.0.0.100"]
  }
}
```

**Описание**: Конфигурация для работы за прокси. Правильно определяет реальный IP клиента.

---

## 10. Временный доступ (для гостей)

```json
{
  "WebKnocker": {
    "Password": "Guest2024Temp",
    "TargetPort": 3389,
    "AllowRuleName": "!!!-WebKnocker-Guest-Allow",
    "BlockRuleName": "!!!-WebKnocker-Guest-Block",
    "MaxAttempts": 3,
    "LogFilePath": "logs/guest-access.log"
  }
}
```

**Описание**: Временный пароль для гостевого доступа. Меняйте регулярно.

---

## 11. Кастомный порт для WebKnocker

```json
{
  "Urls": "http://0.0.0.0:8080",
  "WebKnocker": {
    "Password": "CustomPort2024!",
    "TargetPort": 3389,
    "AllowRuleName": "!!!-WebKnocker-Allow",
    "BlockRuleName": "!!!-WebKnocker-Block",
    "MaxAttempts": 5,
    "LogFilePath": "logs/knocker.log"
  }
}
```

**Описание**: WebKnocker слушает на порту 8080 вместо 5000.

---

## 12. HTTPS режим (требуется сертификат)

```json
{
  "Urls": "https://0.0.0.0:5001",
  "Kestrel": {
    "Endpoints": {
      "Https": {
        "Url": "https://0.0.0.0:5001",
        "Certificate": {
          "Path": "certificate.pfx",
          "Password": "CertPassword"
        }
      }
    }
  },
  "WebKnocker": {
    "Password": "SecureHttps2024!",
    "TargetPort": 3389,
    "AllowRuleName": "!!!-WebKnocker-HTTPS-Allow",
    "BlockRuleName": "!!!-WebKnocker-HTTPS-Block",
    "MaxAttempts": 5,
    "LogFilePath": "logs/https-knocker.log"
  }
}
```

**Описание**: HTTPS для безопасной передачи пароля.

---

## 13. Локальный доступ только

```json
{
  "Urls": "http://127.0.0.1:5000",
  "WebKnocker": {
    "Password": "LocalOnly2024!",
    "TargetPort": 3389,
    "AllowRuleName": "!!!-WebKnocker-Local-Allow",
    "BlockRuleName": "!!!-WebKnocker-Local-Block",
    "MaxAttempts": 10,
    "LogFilePath": "logs/local-knocker.log"
  }
}
```

**Описание**: Только локальный доступ к WebKnocker.

---

## 14. VPN Gateway

```json
{
  "WebKnocker": {
    "Password": "VpnGateway2024!",
    "TargetPort": 1194,
    "AllowRuleName": "!!!-WebKnocker-VPN-Allow",
    "BlockRuleName": "!!!-WebKnocker-VPN-Block",
    "MaxAttempts": 5,
    "LogFilePath": "logs/vpn-knocker.log"
  }
}
```

**Описание**: Защита OpenVPN порта.

---

## 15. FTP Server

```json
{
  "WebKnocker": {
    "Password": "FtpAccess2024!",
    "TargetPort": 21,
    "AllowRuleName": "!!!-WebKnocker-FTP-Allow",
    "BlockRuleName": "!!!-WebKnocker-FTP-Block",
    "MaxAttempts": 5,
    "LogFilePath": "logs/ftp-knocker.log"
  }
}
```

**Описание**: Защита FTP сервера.

---

## Переменные окружения

Можно переопределить настройки через переменные окружения:

```powershell
# PowerShell
$env:WebKnocker__Password = "NewPassword123!"
$env:WebKnocker__TargetPort = "22"
$env:WebKnocker__MaxAttempts = "3"

# Запуск
.\WebKnocker.exe
```

```bash
# Linux (если когда-то будет поддержка)
export WebKnocker__Password="NewPassword123!"
export WebKnocker__TargetPort="22"
export WebKnocker__MaxAttempts="3"
```

---

## User Secrets (Development)

Для разработки используйте User Secrets вместо хранения пароля в appsettings.json:

```powershell
# Инициализация User Secrets
dotnet user-secrets init

# Установка пароля
dotnet user-secrets set "WebKnocker:Password" "DevPassword123!"

# Просмотр секретов
dotnet user-secrets list
```

---

## Docker (будущая поддержка)

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY publish/ .

ENV WebKnocker__Password="DockerPassword123!"
ENV WebKnocker__TargetPort="3389"

ENTRYPOINT ["dotnet", "WebKnocker.dll"]
```

---

## Советы по выбору конфигурации

### ?? Максимальная безопасность
- Сложный пароль (20+ символов)
- MaxAttempts: 2-3
- HTTPS только
- Детальное логирование

### ?? Баланс безопасности и удобства
- Средний пароль (12-16 символов)
- MaxAttempts: 5
- HTTP/HTTPS
- Стандартное логирование

### ?? Разработка/Тестирование
- Простой пароль
- MaxAttempts: 10+
- HTTP
- Минимальное логирование

---

**Выберите конфигурацию под ваши нужды и адаптируйте под свои требования!**
