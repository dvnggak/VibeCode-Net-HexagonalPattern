// -----------------------------------------------------------------------------------
// Filename: AuthenticationHandlerMiddleware.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.Net;
using Microsoft.AspNetCore.Authentication;
using OpenIddict.Validation.AspNetCore;

namespace NetCa.Web.Infrastructure;

/// <summary>
/// AuthenticationHandlerMiddleware
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="AuthenticationHandlerMiddleware"/> class.
/// </remarks>
/// <param name="next"></param>
/// <param name="appSetting"></param>
/// <param name="logger"></param>
public class AuthenticationHandlerMiddleware(
    RequestDelegate next,
    AppSetting appSetting,
    ILogger<AuthenticationHandlerMiddleware> logger
)
{
    /// <summary>
    /// Invoke
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    public async Task Invoke(HttpContext context)
    {
        var whitelistPathSegment = appSetting.AuthorizationServer.WhiteListPathSegment;
        var requiredCheck = !Array.Exists(
            whitelistPathSegment,
            item => context.Request.Path.StartsWithSegments(item)
        );

        if (!requiredCheck)
        {
            if (logger.IsEnabled(LogLevel.Debug))
            {
                logger.LogDebug(
                    "Skipping checking authentication for endpoint {Endpoint}",
                    context.Request.Path
                );
            }

            context.Response.StatusCode = (int)HttpStatusCode.OK;

            await next(context).ConfigureAwait(false);

            return;
        }

        if (!appSetting.IsEnableAuth)
        {
            context.Response.StatusCode = (int)HttpStatusCode.OK;

            await next(context).ConfigureAwait(false);

            return;
        }

        if (logger.IsEnabled(LogLevel.Debug))
        {
            logger.LogDebug("Authenticating");
        }

        var result = await context
            .AuthenticateAsync(OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme)
            .ConfigureAwait(false);

        if (!result.Succeeded)
        {
            if (logger.IsEnabled(LogLevel.Debug))
            {
                logger.LogDebug(
                    "Authentication failed with the following message: {Message}",
                    result.Failure?.Message
                );
            }

            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            return;
        }

        context.User = result.Principal;
        if (logger.IsEnabled(LogLevel.Debug))
        {
            logger.LogDebug("Authentication was successful");
        }

        await next(context).ConfigureAwait(false);
    }
}
