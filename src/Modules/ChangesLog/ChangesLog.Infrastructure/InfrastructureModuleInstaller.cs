// -----------------------------------------------------------------------------------
// Filename: InfrastructureModuleInstaller.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using NetCa.Modules.Base.Application.Abstractions;
using NetCa.Modules.Base.Application.Common.Models;
using NetCa.Modules.ChangesLog.Infrastructure.Extensions;

namespace NetCa.Modules.ChangesLog.Infrastructure;

/// <summary>
/// ChangesLog infrastructure module installer to register outbound adapters.
/// </summary>
public sealed class InfrastructureModuleInstaller : IModuleInstaller
{
    /// <summary>
    /// Register infrastructure services for the ChangesLog module.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="environment">The hosting environment.</param>
    public void Install(IServiceCollection services, IWebHostEnvironment environment)
    {
        using var provider = services.BuildServiceProvider();
        var appSetting = provider.GetRequiredService<AppSetting>();
#if UsePostgreSQL
        services.AddChangesLogPostgres(environment, appSetting);
#elif UseSqlServer
        services.AddChangesLogSqlServer(environment, appSetting);
#endif
    }
}
