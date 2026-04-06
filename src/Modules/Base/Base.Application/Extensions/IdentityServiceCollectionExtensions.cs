// -----------------------------------------------------------------------------------
// Filename: IdentityServiceCollectionExtensions.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.Extensions.DependencyInjection.Extensions;
using NetCa.Modules.Base.Application.Common.Identity;

namespace NetCa.Modules.Base.Application.Extensions;

/// <summary>
/// Identity DI registration helpers.
/// </summary>
public static class IdentityServiceCollectionExtensions
{
    /// <summary>
    /// Registers default identity services (<see cref="ICurrentUser"/>)
    /// that can be overridden by infrastructure adapters.
    /// </summary>
    /// <param name="services"></param>
    public static void AddIdentityServices(this IServiceCollection services)
    {
        services.TryAddScoped<ICurrentUser, CurrentUser>();
    }
}
