namespace WebKnocker.Services;

public interface IKnockerLogService
{
    Task LogAttemptAsync(string ipAddress, bool success, string? message = null);
}

public class KnockerLogService : IKnockerLogService
{
    private readonly string _logFilePath;
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private readonly ILogger<KnockerLogService> _logger;

    public KnockerLogService(IConfiguration configuration, ILogger<KnockerLogService> logger)
    {
        var settings = configuration.GetSection("WebKnocker");
        _logFilePath = settings["LogFilePath"] ?? "webknocker.log";
        _logger = logger;
    }

    public async Task LogAttemptAsync(string ipAddress, bool success, string? message = null)
    {
        await _semaphore.WaitAsync();
        try
        {
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var status = success ? "SUCCESS" : "FAILED";
            var logMessage = $"[{timestamp}] {status} - IP: {ipAddress}";
            
            if (!string.IsNullOrEmpty(message))
            {
                logMessage += $" - {message}";
            }

            var directory = Path.GetDirectoryName(_logFilePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            await File.AppendAllTextAsync(_logFilePath, logMessage + Environment.NewLine);
            _logger.LogInformation($"Logged: {logMessage}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to write to log file: {_logFilePath}");
        }
        finally
        {
            _semaphore.Release();
        }
    }
}
