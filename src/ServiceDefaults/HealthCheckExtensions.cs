// -----------------------------------------------------------------------------------
// Filename: HealthCheckExtensions.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace NetCa.ServiceDefaults;

/// <summary>
/// Extensions for configuring health checks.
/// </summary>
public static class HealthCheckExtensions
{
    private const string Ready = "ready";
    private const string Live = "live";

    /// <summary>
    /// Configures the health check endpoints.
    /// </summary>
    /// <param name="app">The application builder.</param>
    public static void UseHealthCheck(this IApplicationBuilder app)
    {
        app.UseHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains(Ready),
            ResponseWriter = UiResponseWriter.WriteMinimalResponse
        });

        app.UseHealthChecks("/health/live", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains(Live),
            ResponseWriter = UiResponseWriter.WriteMinimalResponse
        });
    }
}

/// <summary>
/// Custom response writer for health checks to match UI requirements.
/// </summary>
public static class UiResponseWriter
{
    private static readonly Lazy<JsonSerializerOptions> Options = new(CreateJsonOptions);
    private const string Ready = "ready";

    /// <summary>
    /// Writes a minimal JSON response for the health report.
    /// </summary>
    /// <param name="httpContext">The HTTP context.</param>
    /// <param name="report">The health report.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public static async Task WriteMinimalResponse(HttpContext httpContext, HealthReport report)
    {
        httpContext.Response.ContentType = "application/json";

        var result = new
        {
            status = report.Status == HealthStatus.Healthy ? Ready : "not-ready",
            details = report.Entries.ToDictionary(
                entry => entry.Key,
                entry => entry.Value.Status == HealthStatus.Healthy ? "up" : "down"
            )
        };

        if (report.Status != HealthStatus.Healthy)
        {
            httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        }

        await JsonSerializer.SerializeAsync(httpContext.Response.Body, result, Options.Value).ConfigureAwait(false);
    }

    private static JsonSerializerOptions CreateJsonOptions()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            WriteIndented = true
        };

        options.Converters.Add(new JsonStringEnumConverter());
        options.Converters.Add(new TimeSpanConverter());

        return options;
    }
}

/// <summary>
/// Converter for TimeSpan serialization.
/// </summary>
internal sealed class TimeSpanConverter : JsonConverter<TimeSpan>
{
    /// <inheritdoc/>
    public override TimeSpan Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return default;
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, TimeSpan value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }
}
