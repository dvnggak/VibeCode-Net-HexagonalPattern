using System;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using MsCbm.Api.Handlers;
using MsCbm.Application.Common.Models;
using Serilog;

namespace MsCbm.Api;

/// <summary>
/// Program
/// </summary>
public static class Program
{
    /// <summary>
    /// Main function
    /// </summary>
    /// <param name="args"></param>
    public static void Main(string[] args)
    {
        var host = CreateWebHostBuilder(args).Build();
        try
        {
            Log.Information("Starting host");
            host.Run();
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Host terminated unexpectedly");
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }

    private static IHostBuilder CreateWebHostBuilder(string[] args)
    {
        var services = new ServiceCollection();
        var appSetting = new AppSetting();

        services.AddOptions();

        return Host.CreateDefaultBuilder(args)
            .ConfigureAppConfiguration((hostingContext, config) =>
            {
                var env = hostingContext.HostingEnvironment;

                config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                    .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true, reloadOnChange: true)
                    .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

                config.AddEnvironmentVariables();

                config.AddCommandLine(args);
            })
            .ConfigureWebHostDefaults(webBuilder =>
            {
                webBuilder.UseKestrel((hostingContext, option) =>
                {
                    services.Configure<AppSetting>(hostingContext.Configuration);
                    appSetting = services
                        .BuildServiceProvider()
                        .GetService<IOptionsSnapshot<AppSetting>>()?.Value ?? new AppSetting();

                    option.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(appSetting.Kestrel.KeepAliveTimeoutInM);
                    option.Limits.MinRequestBodyDataRate = new MinDataRate(
                        appSetting.Kestrel.MinRequestBodyDataRate.BytesPerSecond,
                        TimeSpan.FromSeconds(appSetting.Kestrel.MinRequestBodyDataRate.GracePeriod));
                    option.Limits.MinResponseDataRate = new MinDataRate(
                        appSetting.Kestrel.MinResponseDataRate.BytesPerSecond,
                        TimeSpan.FromSeconds(appSetting.Kestrel.MinResponseDataRate.GracePeriod));
                    option.AddServerHeader = false;
                });
                webBuilder.UseStartup<Startup>();
            })
            .UseSerilog((hostingContext, loggerConfiguration) =>
            {
                services.Configure<AppSetting>(hostingContext.Configuration);
                services.AddMemoryCache();
                appSetting = services
                    .BuildServiceProvider()
                    .GetService<IOptionsSnapshot<AppSetting>>()?.Value ?? new AppSetting();
                var memoryCache = services.BuildServiceProvider().GetService<IMemoryCache>();
                var sink = new LogEventSinkHandler(appSetting, memoryCache);
                loggerConfiguration.ReadFrom.Configuration(hostingContext.Configuration).WriteTo
                    .Sink(sink);
            });
    }
}