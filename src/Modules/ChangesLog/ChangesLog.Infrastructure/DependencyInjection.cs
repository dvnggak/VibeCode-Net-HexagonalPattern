// -----------------------------------------------------------------------------------
// Filename: DependencyInjection.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.Extensions.DependencyInjection;
using NetCa.Modules.ChangesLog.Domain.Repositories;
using NetCa.Modules.ChangesLog.Infrastructure.Repositories;

namespace NetCa.Modules.ChangesLog.Infrastructure;

/// <summary>
/// Dependency injection configuration for ChangesLog.Infrastructure.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds ChangesLog infrastructure services to the DI container.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddChangesLogInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IChangeLogRepository, ChangeLogRepository>();
        return services;
    }
}
