// -----------------------------------------------------------------------------------
// Filename: UpstreamAppInfoTracingMiddleware.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace NetCa.Web.Infrastructure.Handlers;

/// <summary>
/// Middleware to capture upstream application source and version from headers.
/// </summary>
public class UpstreamAppInfoTracingMiddleware(RequestDelegate next)
{
    /// <summary>
    /// Invoke the middleware.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    public async Task Invoke(HttpContext context)
    {
        var activity = Activity.Current;

        if (activity != null)
        {
            var appSource = context.Request.Headers["x-app-source"].FirstOrDefault();
            var appVersion = context.Request.Headers["x-app-version"].FirstOrDefault();

            if (!string.IsNullOrWhiteSpace(appSource))
            {
                activity.SetTag("upstream.app.source", appSource);
            }

            if (!string.IsNullOrWhiteSpace(appVersion))
            {
                activity.SetTag("upstream.app.version", appVersion);
            }
        }

        await next(context);
    }
}
