// -----------------------------------------------------------------------------------
// Filename: FastEndpointsAuthorizeFilter.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.AspNetCore.Authorization;

namespace NetCa.Web.Infrastructure.Filters;

/// <summary>
/// FastEndpointsAuthorizeFilter
/// </summary>
public class FastEndpointsAuthorizeFilter : IGlobalPreProcessor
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
        var environment = services.GetRequiredService<IWebHostEnvironment>();
        var appSetting = services.GetRequiredService<AppSetting>();
        if ((environment.IsDevelopment() || environment.IsEnvironment("Test")) && !appSetting.IsEnableAuth)
        {
            return;
        }

        var logger = services.GetRequiredService<ILogger<FastEndpointsAuthorizeFilter>>();

        // Derive Controller and Action names from Endpoint Type
        var endpointDef = httpContext.GetEndpoint()?.Metadata.GetMetadata<EndpointDefinition>();
        if (endpointDef is null)
        {
            return;
        }

        var endpointType = endpointDef.EndpointType;
        var namespaceParts = endpointType.Namespace?.Split('.');
        var controllerName = namespaceParts?.LastOrDefault()?.ToLower() ?? "unknown";

        var actionName = endpointType.Name.ToLower();
        if (actionName.EndsWith("endpoint"))
        {
            actionName = actionName[..^"endpoint".Length];
        }

        var permission = $"{controllerName}.{actionName}";

        httpContext.Items.Add("policy", permission);

        try
        {
            if (logger.IsEnabled(LogLevel.Debug))
            {
                logger.LogDebug("Getting policy '{Policy}'", permission);
            }

            var policy = GetPolicy(appSetting, permission);

            if (policy is { IsCheck: true } or null)
            {
                if (logger.IsEnabled(LogLevel.Debug))
                {
                    logger.LogDebug(
                        "Policy requires to checking permission scope '{Name}'",
                        permission
                    );
                }

                var authorizationService = services.GetRequiredService<IAuthorizationService>();

                httpContext.Request.Query.TryGetValue("token", out var token);

                if (
                    !string.IsNullOrEmpty(token)
                    && httpContext.Request.Headers.Authorization.Count == 0
                )
                {
                    httpContext.Request.Headers.Authorization = "Bearer " + token;
                }

                if (logger.IsEnabled(LogLevel.Debug))
                {
                    logger.LogDebug("Checking access permission scope '{Name}'", permission);
                }

                var result = await authorizationService
                    .AuthorizeAsync(httpContext.User, null, permission)
                    .ConfigureAwait(false);

                if (!result.Succeeded)
                {
                    if (logger.IsEnabled(LogLevel.Debug))
                    {
                        logger.LogDebug("Permission denied for scope '{Name}'", permission);
                    }

                    await context.HttpContext.Response.SendForbiddenAsync(ct).ConfigureAwait(false);
                    context.HttpContext.MarkResponseStart();
                    return;
                }

                if (logger.IsEnabled(LogLevel.Debug))
                {
                    logger.LogDebug("Permission granted for scope '{Name}'", permission);
                }
            }
        }
        catch (Exception e)
        {
            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.LogWarning(
                    e,
                    "Error when checking access permission scope '{Name}': {Message}",
                    permission,
                    e.Message
                );
            }

            await context.HttpContext.Response.SendForbiddenAsync(ct).ConfigureAwait(false);
            context.HttpContext.MarkResponseStart();
        }
    }

    private static Policy? GetPolicy(AppSetting appSetting, string policy)
    {
        var policyList = appSetting.AuthorizationServer.Policy;

        return policyList.Count != 0
            ? policyList.Find(x => x != null && x.Name.Equals(policy, StringComparison.OrdinalIgnoreCase))
            : null;
    }
}
