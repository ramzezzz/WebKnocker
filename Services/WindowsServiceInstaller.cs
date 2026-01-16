using System.Diagnostics;

namespace WebKnocker.Services;

public interface IWindowsServiceInstaller
{
    Task<bool> InstallServiceAsync();
    Task<bool> UninstallServiceAsync();
    Task<bool> IsServiceInstalledAsync();
}

public class WindowsServiceInstaller : IWindowsServiceInstaller
{
    private readonly string _serviceName = "WebKnocker";
    private readonly ILogger<WindowsServiceInstaller> _logger;

    public WindowsServiceInstaller(ILogger<WindowsServiceInstaller> logger)
    {
        _logger = logger;
    }

    public async Task<bool> InstallServiceAsync()
    {
        try
        {
            var exePath = Environment.ProcessPath;
            if (string.IsNullOrEmpty(exePath))
            {
                _logger.LogError("Cannot determine executable path");
                return false;
            }

            var startInfo = new ProcessStartInfo
            {
                FileName = "sc",
                Arguments = $"create {_serviceName} binPath=\"{exePath}\" start=auto",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                Verb = "runas"
            };

            using var process = Process.Start(startInfo);
            if (process != null)
            {
                var output = await process.StandardOutput.ReadToEndAsync();
                var error = await process.StandardError.ReadToEndAsync();
                await process.WaitForExitAsync();

                if (process.ExitCode == 0)
                {
                    _logger.LogInformation($"Service {_serviceName} installed successfully");
                    
                    // Start the service
                    var startServiceInfo = new ProcessStartInfo
                    {
                        FileName = "sc",
                        Arguments = $"start {_serviceName}",
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        Verb = "runas"
                    };

                    using var startProcess = Process.Start(startServiceInfo);
                    if (startProcess != null)
                    {
                        await startProcess.WaitForExitAsync();
                    }

                    return true;
                }
                else
                {
                    _logger.LogError($"Failed to install service: {error}");
                    return false;
                }
            }

            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error installing service");
            return false;
        }
    }

    public async Task<bool> UninstallServiceAsync()
    {
        try
        {
            // Stop the service first
            var stopInfo = new ProcessStartInfo
            {
                FileName = "sc",
                Arguments = $"stop {_serviceName}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                Verb = "runas"
            };

            using (var stopProcess = Process.Start(stopInfo))
            {
                if (stopProcess != null)
                {
                    await stopProcess.WaitForExitAsync();
                }
            }

            await Task.Delay(1000);

            var startInfo = new ProcessStartInfo
            {
                FileName = "sc",
                Arguments = $"delete {_serviceName}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                Verb = "runas"
            };

            using var process = Process.Start(startInfo);
            if (process != null)
            {
                await process.WaitForExitAsync();

                if (process.ExitCode == 0)
                {
                    _logger.LogInformation($"Service {_serviceName} uninstalled successfully");
                    return true;
                }
            }

            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uninstalling service");
            return false;
        }
    }

    public async Task<bool> IsServiceInstalledAsync()
    {
        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "sc",
                Arguments = $"query {_serviceName}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(startInfo);
            if (process != null)
            {
                await process.WaitForExitAsync();
                return process.ExitCode == 0;
            }

            return false;
        }
        catch
        {
            return false;
        }
    }
}
