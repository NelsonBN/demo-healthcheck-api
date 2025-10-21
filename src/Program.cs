using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Reflection;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services
    .AddSingleton<HealthChecksStatus>()
    .AddHealthChecks()
    .AddCheck<StartupHealthCheck>("startup_health_check", tags: ["Startup"])
    .AddCheck<LiveHealthCheck>("live_health_check", tags: ["Live"])
    .AddCheck<ReadyHealthCheck>("ready_health_check", tags: ["Ready"]);

var app = builder.Build();


var version = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "unknown";
app.Logger.LogInformation("========== Demo HealthCheck API Started ==========");
app.Logger.LogInformation("Version: {Version}", version);
app.Logger.LogInformation("MachineName: {MachineName}", Environment.MachineName);
app.Logger.LogInformation("==================================================");


app.MapGet("/live/{isLive}", (ILogger<Program> logger, HealthChecksStatus status, bool isLive) =>
{
    status.IsLive = isLive;
    logger.LogInformation("[{MachineName}][LIVE] Current Health Status: {Status}", Environment.MachineName, status);
    return Results.Ok(status);
});

app.MapGet("/ready/{isReady}", (ILogger<Program> logger, HealthChecksStatus status, bool isReady) =>
{
    status.IsReady = isReady;
    logger.LogInformation("[{MachineName}][READY] Current Health Status: {Status}", Environment.MachineName, status);
    return Results.Ok(status);
});

app.MapGet("/status", (ILogger<Program> logger, HealthChecksStatus status) =>
{
    logger.LogInformation("[{MachineName}][STATUS] Current Health Status: {Status}", Environment.MachineName, status);
    return Results.Ok($"[{Environment.MachineName}][STATUS] {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss.ffffff} UTC >>> {status}");
});


app.MapHealthChecks("/healthz/startup", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("Startup"),
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.MapHealthChecks("/healthz/live", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("Live"),
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.MapHealthChecks("/healthz/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("Ready"),
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

var providedStartupStatus = builder.Configuration.GetValue<bool>("startup");
var healthChecksStatus = app.Services.GetRequiredService<HealthChecksStatus>();
healthChecksStatus.IsStartup = providedStartupStatus;

await app.RunAsync();


public sealed class HealthChecksStatus
{
    public bool IsStartup { get; set; } = true;
    public bool IsLive { get; set; } = true;
    public bool IsReady { get; set; } = true;

    public override string ToString() => $"IsStartup: {IsStartup} | IsLive: {IsLive} | IsReady: {IsReady}";
}


public sealed class StartupHealthCheck(HealthChecksStatus status) : IHealthCheck
{
    private readonly HealthChecksStatus _status = status;

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        => Task.FromResult(
            _status.IsStartup ?
            HealthCheckResult.Healthy("The application has started") :
            HealthCheckResult.Unhealthy("The application has not started"));
}


public sealed class ReadyHealthCheck(HealthChecksStatus status) : IHealthCheck
{
    private readonly HealthChecksStatus _status = status;

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        => Task.FromResult(
            _status.IsReady ?
            HealthCheckResult.Healthy("The application is ready") :
            HealthCheckResult.Unhealthy("The application is not ready"));
}

public sealed class LiveHealthCheck(HealthChecksStatus status) : IHealthCheck
{
    private readonly HealthChecksStatus _status = status;

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        => Task.FromResult(
            _status.IsLive ?
            HealthCheckResult.Healthy("The application is live") :
            HealthCheckResult.Unhealthy("The application is not live"));
}
