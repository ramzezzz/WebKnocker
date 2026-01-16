using WebKnocker.Components;
using WebKnocker.Services;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

// Check for service installation request at startup
var shouldInstallService = false;
if (!await IsServiceInstalledAsync())
{
    Console.WriteLine("Service is not installed. Press 'I' within 3 seconds to install as Windows Service...");
    
    var cts = new CancellationTokenSource();
    cts.CancelAfter(TimeSpan.FromSeconds(3));
    
    var keyTask = Task.Run(() =>
    {
        try
        {
            while (!cts.Token.IsCancellationRequested)
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.I)
                    {
                        return true;
                    }
                }
                Thread.Sleep(100);
            }
        }
        catch { }
        return false;
    }, cts.Token);
    
    try
    {
        shouldInstallService = await keyTask;
    }
    catch { }
}

if (shouldInstallService)
{
    var tempBuilder = WebApplication.CreateBuilder(args);
    tempBuilder.Services.AddLogging();
    tempBuilder.Services.AddSingleton<IWindowsServiceInstaller, WindowsServiceInstaller>();
    var tempApp = tempBuilder.Build();
    
    var installer = tempApp.Services.GetRequiredService<IWindowsServiceInstaller>();
    Console.WriteLine("Installing service...");
    var installed = await installer.InstallServiceAsync();
    
    if (installed)
    {
        Console.WriteLine("Service installed successfully! The service will start automatically.");
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
    else
    {
        Console.WriteLine("Failed to install service. Make sure you run this as Administrator.");
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
    
    return;
}

// Add Windows Service support
builder.Services.AddWindowsService(options =>
{
    options.ServiceName = "WebKnocker";
});

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add HttpContextAccessor
builder.Services.AddHttpContextAccessor();

// Add custom services
builder.Services.AddSingleton<IAuthenticationService, AuthenticationService>();
builder.Services.AddSingleton<IFirewallService, FirewallService>();
builder.Services.AddSingleton<IKnockerLogService, KnockerLogService>();
builder.Services.AddSingleton<IWindowsServiceInstaller, WindowsServiceInstaller>();

// Configure forwarded headers to get real client IP
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();

// Get services
var firewallService = app.Services.GetRequiredService<IFirewallService>();
var logger = app.Services.GetRequiredService<ILogger<Program>>();

// Extract web port from Urls configuration
int webPort = 5000; // default
try
{
    var urls = builder.Configuration["Urls"];
    if (!string.IsNullOrEmpty(urls))
    {
        // Parse format like "http://*:5000" or "http://localhost:5000"
        var urlParts = urls.Split(';')[0]; // Take first URL
        var match = System.Text.RegularExpressions.Regex.Match(urlParts, @":(\d+)");
        if (match.Success)
        {
            webPort = int.Parse(match.Groups[1].Value);
        }
    }
}
catch (Exception ex)
{
    logger.LogWarning(ex, "Failed to parse web port from Urls, using default 5000");
}

logger.LogInformation($"Web interface will be accessible on port {webPort}");

// Ensure web interface is accessible
logger.LogInformation("Ensuring web interface access rule...");
var webAccessCreated = await firewallService.EnsureWebInterfaceAccessAsync(webPort);
if (webAccessCreated)
{
    logger.LogInformation($"Web interface is accessible on port {webPort} (blocked IPs will not have access).");
}
else
{
    logger.LogWarning($"Failed to create web interface access rule. Manual firewall configuration may be needed.");
}

// Ensure default deny rule exists for protected port
logger.LogInformation("Checking default deny rule for protected port...");
var denyRuleCreated = await firewallService.EnsureDefaultDenyRuleAsync();
if (denyRuleCreated)
{
    logger.LogInformation("Default deny rule is active. Port is protected.");
}
else
{
    logger.LogWarning("Failed to create default deny rule. Port protection may not be active!");
}

app.UseForwardedHeaders();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

static async Task<bool> IsServiceInstalledAsync()
{
    try
    {
        var startInfo = new System.Diagnostics.ProcessStartInfo
        {
            FileName = "sc",
            Arguments = "query WebKnocker",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = System.Diagnostics.Process.Start(startInfo);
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
