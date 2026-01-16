namespace WebKnocker.Models;

public class WebKnockerSettings
{
    public string Password { get; set; } = "YourSecurePassword123";
    public int TargetPort { get; set; } = 3389;
    public string AllowRuleName { get; set; } = "!!!-WebKnocker-Allow";
    public string BlockRuleName { get; set; } = "!!!-WebKnocker-Block";
    public int MaxAttempts { get; set; } = 5;
    public string LogFilePath { get; set; } = "webknocker.log";
}
