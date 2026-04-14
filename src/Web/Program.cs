// -----------------------------------------------------------------------------------
// Filename: Program.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.AspNetCore.Rewrite;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using NetCa.ServiceDefaults;
using NetCa.Web;
using NetCa.Web.Exstensions;
using NetCa.Web.Infrastructure.Extensions;
using NetCa.Web.Infrastructure.Handlers;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.json", false, true);
builder
    .Configuration
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", true, false);
builder.Configuration.AddJsonFile("appsettings.Local.json", true, true);
builder.Configuration.AddEnvironmentVariables();
builder.Configuration.AddCommandLine(args);

var appSetting = builder.Configuration.Get<AppSetting>();

builder.WebHost.UseKestrel(option =>
{
    option.Limits.MaxRequestBodySize = appSetting?.Kestrel.MaxRequestBodySize;
    option.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(appSetting!.Kestrel.KeepAliveTimeoutInM);
    option.Limits.MinRequestBodyDataRate = new MinDataRate(
        appSetting.Kestrel.MinRequestBodyDataRate.BytesPerSecond,
        TimeSpan.FromSeconds(appSetting.Kestrel.MinRequestBodyDataRate.GracePeriod)
    );
    option.Limits.MinResponseDataRate = new MinDataRate(
        appSetting.Kestrel.MinResponseDataRate.BytesPerSecond,
        TimeSpan.FromSeconds(appSetting.Kestrel.MinResponseDataRate.GracePeriod)
    );
    option.AddServerHeader = false;
});

builder.AddServiceDefaults();

var redisConnectionString = builder.Configuration.GetConnectionString("redis");
if (!string.IsNullOrWhiteSpace(redisConnectionString) && appSetting != null)
{
    appSetting.RedisServer.Server = redisConnectionString;
}

builder.Services.AddWebServices(builder.Environment, appSetting ?? throw new InvalidOperationException());

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    if (appSetting.DatabaseSettings.Migrations || appSetting.DatabaseSettings.SeedData)
    {
        await app.InitialiseDatabaseAsync(appSetting).ConfigureAwait(false);
    }

    app.UseMigrationsEndPoint();
    app.UseDeveloperExceptionPage();
    var option = new RewriteOptions();
    option.AddRedirect("^$", "swagger");
}
else
{
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.MapDefaultEndpoints();

app.UseRequestDecompression();
app.UseResponseCompression();

if (appSetting.IsEnableAuth)
{
    app.UseAuthenticationHandler();
}
else
{
    var logger = app.Services.GetRequiredService<ILogger<Program>>();

    if (logger.IsEnabled(LogLevel.Warning))
    {
        logger.LogWarning("The authentication middleware is disabled");
    }
}

app.UseMiddleware<UpstreamAppInfoTracingMiddleware>();
app.UseExceptionHandler();
app.UseMiddleware<IdempotentRequestHandlerMiddleware>();
app.UseFastEndpointsConfigured(
    appSetting: appSetting,
    allowedVersions: ["0", "1", "1.0", "2", "2.0"],
    enableSwagger: !app.Environment.IsProduction(),
    deprecatedVersions: ["0"]);

await app.RunAsync().ConfigureAwait(false);

/// <summary>
/// Entry point for the application.
/// </summary>
public partial class Program
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Program"/> class.
    /// </summary>
    protected Program()
    {
    }
}
