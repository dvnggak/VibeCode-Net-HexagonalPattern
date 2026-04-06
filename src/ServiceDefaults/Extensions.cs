// -----------------------------------------------------------------------------------
// Filename: Extensions.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NetCa.Modules.Base.Application.Common.Models;
using OpenTelemetry.Exporter;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace NetCa.ServiceDefaults;

/// <summary>
/// Extensions for ServiceDefaults.
/// </summary>
public static class Extensions
{
    /// <summary>
    /// Adds default services to the application builder.
    /// </summary>
    /// <param name="builder"></param>
    public static void AddServiceDefaults(this IHostApplicationBuilder builder)
    {
        builder.ConfigureOpenTelemetry();

        builder.AddDefaultHealthChecks();

        builder.Services.AddServiceDiscovery();

        builder.Services.ConfigureHttpClientDefaults(http =>
        {
            // Turn on resilience by default
            http.AddStandardResilienceHandler();

            // Turn on service discovery by default
            http.AddServiceDiscovery();
        });
    }

    /// <summary>
    /// Adds default health checks to the application builder.
    /// </summary>
    /// <param name="builder"></param>
    private static void AddDefaultHealthChecks(this IHostApplicationBuilder builder)
    {
        var healthCheckBuilder = builder.Services.AddHealthChecks()

            // Add a default liveness check to ensure app is responsive
            .AddCheck("self", () => HealthCheckResult.Healthy(), ["live", "ready"]);

        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

#if UsePostgreSQL
        if (!string.IsNullOrWhiteSpace(connectionString))
        {
            healthCheckBuilder.AddNpgSql(connectionString, name: "db", tags: ["ready"]);
        }
#endif

#if UseSqlServer
        if (!string.IsNullOrWhiteSpace(connectionString))
        {
            healthCheckBuilder.AddSqlServer(connectionString, name: "db", tags: ["ready"]);
        }
#endif
    }

    /// <summary>
    /// Configures OpenTelemetry for the application.
    /// </summary>
    /// <param name="builder"></param>
    private static void ConfigureOpenTelemetry(this IHostApplicationBuilder builder)
    {
        var appSetting = builder.Configuration.Get<AppSetting>();
        var otelOptions = appSetting?.OpenTelemetry;

        builder.Logging.AddOpenTelemetry(logging => ConfigureLogging(logging, otelOptions));

        builder.Services.AddOpenTelemetry()
            .ConfigureResource(resource => ConfigureResource(resource, otelOptions))
            .WithMetrics(metrics => ConfigureMetrics(metrics, otelOptions))
            .WithTracing(tracing => ConfigureTracing(tracing, otelOptions, builder.Environment.IsDevelopment()));
    }

    private static void ConfigureLogging(OpenTelemetryLoggerOptions logging, OpenTelemetryOptions? otelOptions)
    {
        logging.IncludeFormattedMessage = otelOptions?.ResourceAttributes.IncludeFormattedMessage ?? true;
        logging.IncludeScopes = otelOptions?.ResourceAttributes.IncludeScopes ?? true;
        logging.ParseStateValues = otelOptions?.ResourceAttributes.ParseStateValues ?? true;

        if (otelOptions?.Exporters.Logs is null or "none")
        {
            return;
        }

        logging.SetResourceBuilder(BuildServiceResource(otelOptions));

        switch (otelOptions.Exporters.Logs)
        {
            case "otlp":
                logging.AddOtlpExporter(opt => ApplyOtlpOptions(opt, otelOptions));
                break;
            case "console":
                logging.AddConsoleExporter();
                break;
        }
    }

    private static void ConfigureResource(ResourceBuilder resource, OpenTelemetryOptions? otelOptions)
    {
        if (otelOptions == null)
        {
            return;
        }

        resource.AddService(
            otelOptions.ResourceAttributes.ServiceName,
            serviceNamespace: otelOptions.ResourceAttributes.NameSpace,
            serviceVersion: otelOptions.ResourceAttributes.ServiceVersion ?? "unknown",
            autoGenerateServiceInstanceId: false,
            serviceInstanceId: otelOptions.ResourceAttributes.ServiceInstanceId);
    }

    private static void ConfigureMetrics(MeterProviderBuilder metrics, OpenTelemetryOptions? otelOptions)
    {
        metrics.AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddRuntimeInstrumentation();

        if (otelOptions?.Exporters.Metrics is null or "none")
        {
            return;
        }

        switch (otelOptions.Exporters.Metrics)
        {
            case "prometheus":
                metrics.AddPrometheusExporter();
                break;
            case "otlp":
                metrics.AddOtlpExporter(opt => ApplyOtlpOptions(opt, otelOptions));
                break;
        }
    }

    private static void ConfigureTracing(
        TracerProviderBuilder tracing,
        OpenTelemetryOptions? otelOptions,
        bool isDevelopment)
    {
        if (isDevelopment)
        {
            tracing.SetSampler(new AlwaysOnSampler());
        }

        tracing.AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation();

        if (otelOptions?.Exporters.Traces is null or "none")
        {
            return;
        }

        if (otelOptions.Exporters.Traces == "otlp")
        {
            tracing.AddOtlpExporter(opt => ApplyOtlpOptions(opt, otelOptions));
        }
        else
        {
            tracing.AddConsoleExporter();
        }
    }

    private static ResourceBuilder BuildServiceResource(OpenTelemetryOptions otelOptions)
    {
        return ResourceBuilder.CreateDefault()
            .AddService(
                otelOptions.ResourceAttributes.ServiceName,
                serviceNamespace: otelOptions.ResourceAttributes.NameSpace,
                serviceVersion: otelOptions.ResourceAttributes.ServiceVersion ?? "unknown",
                autoGenerateServiceInstanceId: false,
                serviceInstanceId: otelOptions.ResourceAttributes.ServiceInstanceId);
    }

    private static void ApplyOtlpOptions(OtlpExporterOptions opt, OpenTelemetryOptions otelOptions)
    {
        opt.Endpoint = new Uri(otelOptions.Otlp.Endpoint);
        opt.Protocol = OtlpExportProtocol.Grpc;
        if (!string.IsNullOrEmpty(otelOptions.Otlp.BearerToken))
        {
            opt.Headers = $"Authorization=Bearer {otelOptions.Otlp.BearerToken}";
        }
    }

    /// <summary>
    /// Maps default endpoints for the application.
    /// </summary>
    /// <param name="app"></param>
    public static void MapDefaultEndpoints(this WebApplication app)
    {
        // Adding health checks endpoints to applications in non-development environments has security implications.
        // See https://aka.ms/dotnet/aspire/healthchecks for details before enabling these endpoints in non-development environments.
        // All health checks must pass for app to be considered ready to accept traffic after starting
        var appSetting = app.Configuration.Get<AppSetting>();
        if (appSetting?.OpenTelemetry.Exporters.Metrics == "prometheus")
        {
            app.UseOpenTelemetryPrometheusScrapingEndpoint();
        }

        app.UseHealthCheck();
    }
}
