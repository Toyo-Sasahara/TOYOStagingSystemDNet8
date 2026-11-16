using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting.WindowsServices;
using NetworkPrintService;
using SasaLib;
using Serilog;
using Serilog.Core;
using ToyoStageService;

Directory.SetCurrentDirectory(AppContext.BaseDirectory);

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseWindowsService(options =>
{
    options.ServiceName = "TOYONETPRINTSVC";
});

builder.Host.UseSerilog((context, services, configuration) =>
{
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext();
});

builder.Services.AddHostedService<Worker>();
builder.Services.AddSingleton<PrintCoordinator>();

var app = builder.Build();

InitializeServerLogIfNeeded();

// Minimal API のエンドポイント（ルートハンドラー）

// ヘルスチェックエンドポイント
app.MapGet("/healthz", (ILogger<Program> logger, HttpContext httpContext) =>
{
    var remoteIp = httpContext.Connection.RemoteIpAddress?.ToString();
    var remotePort = httpContext.Connection.RemotePort;
    var localIp = httpContext.Connection.LocalIpAddress?.ToString();

    logger.LogInformation("■GET /healthz request received. RemoteIp: {RemoteIp}, RemotePort: {RemotePort}, LocalIp: {LocalIp}", remoteIp, remotePort, localIp);
    return Results.Ok(new { status = "ok" });
});

// 印刷リクエストエンドポイント
app.MapPost("/print", async ([FromForm] PrintRequestForm request,
    PrintCoordinator coordinator,
    ILogger<Program> logger,
    HttpContext httpContext,
    CancellationToken cancellationToken) =>
{
    var remoteIp = httpContext.Connection.RemoteIpAddress?.ToString();
    var remotePort = httpContext.Connection.RemotePort;
    var localIp = httpContext.Connection.LocalIpAddress?.ToString();

    logger.LogInformation("■POST /print request received. RemoteIp: {RemoteIp}, RemotePort: {RemotePort}, LocalIp: {LocalIp}", remoteIp, remotePort, localIp);

    var result = await coordinator.PrintAsync(request, cancellationToken);

    if (result.IsSuccess)
    {
        return Results.Accepted(value: new
        {
            message = result.Message,
            detail = result.Detail,
        });
    }

    return Results.Json(
        new
        {
            message = result.Message,
            detail = result.Detail,
        },
        statusCode: result.StatusCode);
})
.DisableAntiforgery();

try
{
    app.Run();
}
finally
{
    Log.CloseAndFlush();
}

// Initialize server log if it hasn't been initialized yet

static void InitializeServerLogIfNeeded()
{
    var logFolder = Path.Combine(AppContext.BaseDirectory, "logs");
   
    Directory.CreateDirectory(logFolder);

    ServerLog.MainLogging ??= new Logging(logFolder, "NPS-Main.log");
    ServerLog.OtherLogging ??= new Logging(logFolder, "NPS-Other.log");
    ServerLog.PipeLogging ??= new Logging(logFolder, "NPS-Pipe.log");
    ServerLog.DebugLogging ??= new Logging(logFolder, "NPS-Debug.log");
}
