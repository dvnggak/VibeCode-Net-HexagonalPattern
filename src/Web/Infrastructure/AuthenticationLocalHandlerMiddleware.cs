// -----------------------------------------------------------------------------------
// Filename: AuthenticationLocalHandlerMiddleware.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Web.Infrastructure;

/// <summary>
/// AuthenticationLocalHandlerMiddleware
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="AuthenticationLocalHandlerMiddleware"/> class.
/// </remarks>
/// <param name="next"></param>
public class AuthenticationLocalHandlerMiddleware(RequestDelegate next)
{
    /// <summary>
    /// Invoke
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    public async Task Invoke(HttpContext context)
    {
        await next(context).ConfigureAwait(false);
    }
}
