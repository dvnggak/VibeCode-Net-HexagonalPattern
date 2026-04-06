// -----------------------------------------------------------------------------------
// Filename: FastEndpointsDevelopmentFilter.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Web.Infrastructure.Filters;

/// <summary>
/// FastEndpointsDevelopmentFilter
/// </summary>
public class FastEndpointsDevelopmentFilter : IGlobalPreProcessor
{
    /// <summary>
    /// PreProcessAsync
    /// </summary>
    /// <param name="context"></param>
    /// <param name="ct"></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    public async Task PreProcessAsync(IPreProcessorContext context, CancellationToken ct)
    {
        var httpContext = context.HttpContext;
        var services = httpContext.RequestServices;
        var logger = services.GetRequiredService<ILogger<FastEndpointsDevelopmentFilter>>();
        var environment = services.GetRequiredService<IWebHostEnvironment>();

        var endpointDef = httpContext.GetEndpoint()?.Metadata.GetMetadata<EndpointDefinition>();
        var endpointType = endpointDef?.EndpointType;
        var namespaceParts = endpointType?.Namespace?.Split('.');
        var ctrl = namespaceParts?.LastOrDefault()?.ToLower() ?? "unknown";
        var action = endpointType?.Name.ToLower() ?? "unknown";

        if (logger.IsEnabled(LogLevel.Debug))
        {
            logger.LogDebug("Accessing {Ctrl} {Action}", ctrl, action);
        }

        if (environment.IsProduction())
        {
            await context.HttpContext.Response.SendNotFoundAsync(ct).ConfigureAwait(false);
            context.HttpContext.MarkResponseStart();
        }
    }
}
