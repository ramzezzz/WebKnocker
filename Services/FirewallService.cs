using System.Diagnostics;

namespace WebKnocker.Services;

public interface IFirewallService
{
    Task<bool> AddIpToAllowRuleAsync(string ipAddress);
    Task<bool> AddIpToBlockRuleAsync(string ipAddress);
    Task<bool> EnsureDefaultDenyRuleAsync();
    Task<bool> EnsureWebInterfaceAccessAsync(int webPort);
}

public class FirewallService : IFirewallService
{
    private readonly string _allowRuleName;
    private readonly string _blockRuleName;
    private readonly string _denyAllRuleName;
    private readonly string _webAccessRuleName;
    private readonly int _targetPort;
    private readonly ILogger<FirewallService> _logger;

    public FirewallService(IConfiguration configuration, ILogger<FirewallService> logger)
    {
        var settings = configuration.GetSection("WebKnocker");
        _allowRuleName = settings["AllowRuleName"] ?? "!!!-WebKnocker-Allow";
        _blockRuleName = settings["BlockRuleName"] ?? "!!!-WebKnocker-Block";
        _denyAllRuleName = settings["DenyAllRuleName"] ?? "!!!-WebKnocker-DenyAll";
        _webAccessRuleName = settings["WebAccessRuleName"] ?? "!!!-WebKnocker-WebAccess";
        _targetPort = int.Parse(settings["TargetPort"] ?? "3389");
        _logger = logger;
    }

    public async Task<bool> EnsureWebInterfaceAccessAsync(int webPort)
    {
        try
        {
            // Проверяем, существует ли правило
            if (await RuleExistsAsync(_webAccessRuleName))
            {
                _logger.LogInformation($"Web interface access rule '{_webAccessRuleName}' already exists");
                return true;
            }

            // Создаем правило разрешения для веб-интерфейса
            // Оно будет применяться для всех, КРОМЕ тех, кто в Block списке
            // (Block правило имеет приоритет и блокирует раньше)
            var startInfo = new ProcessStartInfo
            {
                FileName = "netsh",
                Arguments = $"advfirewall firewall add rule name=\"{_webAccessRuleName}\" dir=in action=allow protocol=TCP localport={webPort}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            _logger.LogInformation($"Creating web interface access rule for port {webPort}...");

            using var process = Process.Start(startInfo);
            if (process != null)
            {
                // Читаем потоки параллельно ДО ожидания завершения
                var outputTask = process.StandardOutput.ReadToEndAsync();
                var errorTask = process.StandardError.ReadToEndAsync();

                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
                await process.WaitForExitAsync(cts.Token);

                var output = await outputTask;
                var error = await errorTask;

                if (process.ExitCode != 0)
                {
                    _logger.LogError($"Failed to create web interface access rule. Error: {error}");
                    return false;
                }

                _logger.LogInformation($"Web interface access rule created successfully. Port {webPort} is accessible to all (except blocked IPs).");
                return true;
            }

                    return false;
                }
                catch (OperationCanceledException)
                {
                    _logger.LogError("Timeout creating web interface access rule");
                    return false;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Exception creating web interface access rule");
                    return false;
                }
            }

    public async Task<bool> EnsureDefaultDenyRuleAsync()
    {
        try
        {
            _logger.LogInformation($"Checking Windows Firewall default policy for port {_targetPort}...");
            
            // Удаляем старое DenyAll правило если оно есть (оно конфликтует с Allow)
            if (await RuleExistsAsync(_denyAllRuleName))
            {
                _logger.LogWarning($"Found old DenyAll rule '{_denyAllRuleName}', removing it as it conflicts with Allow rules...");
                await DeleteRuleAsync(_denyAllRuleName);
            }

            // Создаем Allow правило для localhost по умолчанию
            // Это позволит локальным подключениям работать
            if (!await RuleExistsAsync(_allowRuleName))
            {
                _logger.LogInformation("Creating default Allow rule with localhost (127.0.0.1)...");
                var created = await CreateAllowRuleAsync("127.0.0.1");
                
                if (created)
                {
                    _logger.LogInformation($"Default Allow rule created with localhost. Port {_targetPort} is accessible from localhost.");
                }
                else
                {
                    _logger.LogWarning("Failed to create default Allow rule with localhost.");
                }
            }
            else
            {
                _logger.LogInformation($"Allow rule '{_allowRuleName}' already exists.");
            }

            _logger.LogInformation($"Port {_targetPort} protection relies on Windows Firewall default policy (Block all inbound by default).");
            _logger.LogInformation($"Only IPs in Allow rule will have access.");
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception checking default deny rule");
            return false;
        }
    }

    private async Task<bool> DeleteRuleAsync(string ruleName)
    {
        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "netsh",
                Arguments = $"advfirewall firewall delete rule name=\"{ruleName}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(startInfo);
            if (process != null)
            {
                // Читаем потоки ДО ожидания завершения
                var outputTask = process.StandardOutput.ReadToEndAsync();
                var errorTask = process.StandardError.ReadToEndAsync();

                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                await process.WaitForExitAsync(cts.Token);

                await Task.WhenAll(outputTask, errorTask);

                return process.ExitCode == 0;
            }

            return false;
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning($"Timeout deleting rule '{ruleName}'");
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, $"Error deleting rule '{ruleName}'");
            return false;
        }
    }

    private async Task<bool> RuleExistsAsync(string ruleName)
    {
        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "netsh",
                Arguments = $"advfirewall firewall show rule name=\"{ruleName}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(startInfo);
            if (process != null)
            {
                // Читаем потоки ДО ожидания завершения, иначе может зависнуть
                var outputTask = process.StandardOutput.ReadToEndAsync();
                var errorTask = process.StandardError.ReadToEndAsync();

                // Таймаут 10 секунд
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                await process.WaitForExitAsync(cts.Token);

                await Task.WhenAll(outputTask, errorTask);

                return process.ExitCode == 0;
            }

            return false;
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning($"Timeout checking if rule '{ruleName}' exists");
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, $"Error checking if rule '{ruleName}' exists");
            return false;
        }
    }

    public async Task<bool> AddIpToAllowRuleAsync(string ipAddress)
    {
        try
        {
            _logger.LogInformation($"Adding IP {ipAddress} to allow rule");
            
            var existingIps = await GetRuleIpsAsync(_allowRuleName);
            if (existingIps.Contains(ipAddress))
            {
                _logger.LogInformation($"IP {ipAddress} already exists in allow rule");
                return true;
            }

            bool result;
            if (existingIps.Count == 0)
            {
                result = await CreateAllowRuleAsync(ipAddress);
            }
            else
            {
                result = await AddIpToExistingRuleAsync(_allowRuleName, ipAddress, existingIps);
            }

            if (result)
            {
                _logger.LogInformation($"Successfully added IP {ipAddress} to allow rule");
            }
            else
            {
                _logger.LogError($"Failed to add IP {ipAddress} to allow rule");
            }
            
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error adding IP {ipAddress} to allow rule");
            return false;
        }
    }

    public async Task<bool> AddIpToBlockRuleAsync(string ipAddress)
    {
        try
        {
            _logger.LogInformation($"Adding IP {ipAddress} to block rule");
            
            var existingIps = await GetRuleIpsAsync(_blockRuleName);
            if (existingIps.Contains(ipAddress))
            {
                _logger.LogInformation($"IP {ipAddress} already exists in block rule");
                return true;
            }

            bool result;
            if (existingIps.Count == 0)
            {
                result = await CreateBlockRuleAsync(ipAddress);
            }
            else
            {
                result = await AddIpToExistingRuleAsync(_blockRuleName, ipAddress, existingIps);
            }

            if (result)
            {
                _logger.LogInformation($"Successfully added IP {ipAddress} to block rule");
            }
            else
            {
                _logger.LogError($"Failed to add IP {ipAddress} to block rule");
            }
            
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error adding IP {ipAddress} to block rule");
            return false;
        }
    }

    private async Task<List<string>> GetRuleIpsAsync(string ruleName)
    {
        var ips = new List<string>();

        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "netsh",
                Arguments = $"advfirewall firewall show rule name=\"{ruleName}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(startInfo);
            if (process != null)
            {
                // Читаем потоки параллельно
                var outputTask = process.StandardOutput.ReadToEndAsync();
                var errorTask = process.StandardError.ReadToEndAsync();

                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                await process.WaitForExitAsync(cts.Token);

                var output = await outputTask;
                await errorTask;

                if (process.ExitCode == 0)
                {
                    var lines = output.Split('\n');
                    foreach (var line in lines)
                    {
                        if (line.Contains("RemoteIP:"))
                        {
                            var ipsPart = line.Split(':')[1].Trim();
                            ips.AddRange(ipsPart.Split(',').Select(ip => ip.Trim()));
                        }
                    }
                }
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning($"Timeout getting IPs from rule '{ruleName}'");
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, $"Rule {ruleName} doesn't exist or error reading it");
        }

        return ips;
    }

    private async Task<bool> CreateAllowRuleAsync(string ipAddress)
    {
        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "netsh",
                Arguments = $"advfirewall firewall add rule name=\"{_allowRuleName}\" dir=in action=allow protocol=TCP localport={_targetPort} remoteip={ipAddress}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

                    using var process = Process.Start(startInfo);
                    if (process != null)
                    {
                        // Читаем потоки параллельно
                        var outputTask = process.StandardOutput.ReadToEndAsync();
                        var errorTask = process.StandardError.ReadToEndAsync();

                        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
                        await process.WaitForExitAsync(cts.Token);

                        var output = await outputTask;
                        var error = await errorTask;

                        if (process.ExitCode != 0)
                        {
                            _logger.LogError($"Failed to create allow rule. Error: {error}");
                            return false;
                        }

                        _logger.LogInformation($"Created allow rule with output: {output}");
                        return true;
                    }

                    return false;
                }
                catch (OperationCanceledException)
                {
                    _logger.LogError("Timeout creating allow rule");
                    return false;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Exception creating allow rule");
                    return false;
                }
            }

    private async Task<bool> CreateBlockRuleAsync(string ipAddress)
    {
        try
        {
            // Block правило блокирует все порты для этого IP
            var startInfo = new ProcessStartInfo
            {
                FileName = "netsh",
                Arguments = $"advfirewall firewall add rule name=\"{_blockRuleName}\" dir=in action=block protocol=TCP remoteip={ipAddress}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

                    using var process = Process.Start(startInfo);
                    if (process != null)
                    {
                        // Читаем потоки параллельно
                        var outputTask = process.StandardOutput.ReadToEndAsync();
                        var errorTask = process.StandardError.ReadToEndAsync();

                        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
                        await process.WaitForExitAsync(cts.Token);

                        var output = await outputTask;
                        var error = await errorTask;

                        if (process.ExitCode != 0)
                        {
                            _logger.LogError($"Failed to create block rule. Error: {error}");
                            return false;
                        }

                        _logger.LogInformation($"Created block rule with output: {output}");
                        return true;
                    }

                    return false;
                }
                catch (OperationCanceledException)
                {
                    _logger.LogError("Timeout creating block rule");
                    return false;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Exception creating block rule");
                    return false;
                }
            }

    private async Task<bool> AddIpToExistingRuleAsync(string ruleName, string newIp, List<string> existingIps)
    {
        try
        {
            existingIps.Add(newIp);
            var allIps = string.Join(",", existingIps);

            var startInfo = new ProcessStartInfo
            {
                FileName = "netsh",
                Arguments = $"advfirewall firewall set rule name=\"{ruleName}\" new remoteip={allIps}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

                        using var process = Process.Start(startInfo);
                        if (process != null)
                        {
                            // Читаем потоки параллельно
                            var outputTask = process.StandardOutput.ReadToEndAsync();
                            var errorTask = process.StandardError.ReadToEndAsync();

                            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
                            await process.WaitForExitAsync(cts.Token);

                            var output = await outputTask;
                            var error = await errorTask;

                            if (process.ExitCode != 0)
                            {
                                _logger.LogError($"Failed to update rule. Error: {error}");
                                return false;
                            }

                            _logger.LogInformation($"Updated rule with output: {output}");
                            return true;
                        }

                        return false;
                    }
                    catch (OperationCanceledException)
                    {
                        _logger.LogError("Timeout updating rule");
                        return false;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Exception updating rule");
                        return false;
                    }
                }
            }
