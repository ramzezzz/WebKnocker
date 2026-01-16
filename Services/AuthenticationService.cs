namespace WebKnocker.Services;

public interface IAuthenticationService
{
    bool ValidatePassword(string password);
    int GetRemainingAttempts(string ipAddress);
    void RecordAttempt(string ipAddress, bool success);
    bool IsBlocked(string ipAddress);
}

public class AuthenticationService : IAuthenticationService
{
    private readonly string _correctPassword;
    private readonly int _maxAttempts;
    private readonly Dictionary<string, int> _failedAttempts = new();
    private readonly Dictionary<string, DateTime> _lastAttemptTime = new();
    private readonly object _lock = new();

    public AuthenticationService(IConfiguration configuration)
    {
        var settings = configuration.GetSection("WebKnocker");
        _correctPassword = settings["Password"] ?? "YourSecurePassword123";
        _maxAttempts = int.Parse(settings["MaxAttempts"] ?? "5");
    }

    public bool ValidatePassword(string password)
    {
        return password == _correctPassword;
    }

    public int GetRemainingAttempts(string ipAddress)
    {
        lock (_lock)
        {
            if (!_failedAttempts.ContainsKey(ipAddress))
            {
                return _maxAttempts;
            }

            return Math.Max(0, _maxAttempts - _failedAttempts[ipAddress]);
        }
    }

    public void RecordAttempt(string ipAddress, bool success)
    {
        lock (_lock)
        {
            _lastAttemptTime[ipAddress] = DateTime.UtcNow;

            if (success)
            {
                _failedAttempts.Remove(ipAddress);
            }
            else
            {
                if (!_failedAttempts.ContainsKey(ipAddress))
                {
                    _failedAttempts[ipAddress] = 0;
                }

                _failedAttempts[ipAddress]++;
            }
        }
    }

    public bool IsBlocked(string ipAddress)
    {
        lock (_lock)
        {
            if (!_failedAttempts.ContainsKey(ipAddress))
            {
                return false;
            }

            return _failedAttempts[ipAddress] >= _maxAttempts;
        }
    }
}
