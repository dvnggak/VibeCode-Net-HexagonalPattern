// -----------------------------------------------------------------------------------
// Filename: InfrastructureModuleInstaller.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.AspNetCore.Hosting;
using NetCa.Modules.Base.Application.Abstractions;
using NetCa.Modules.Base.Application.Common.Models;
using NetCa.Modules.Catalog.Infrastructure.Extensions;

namespace NetCa.Modules.Catalog.Infrastructure;

/// <summary>
/// Catalog infrastructure module installer to register outbound adapters.
/// </summary>
public sealed class InfrastructureModuleInstaller : IModuleInstaller
{
    /// <summary>
    /// Register infrastructure services for the Catalog module.
    /// </summary>
    /// <param name="services"></param>
    /// <param name="environment"></param>
    public void Install(IServiceCollection services, IWebHostEnvironment environment)
    {
        using var provider = services.BuildServiceProvider();
        var appSetting = provider.GetRequiredService<AppSetting>();
#if UsePostgreSQL
        services.AddCatalogPostgres(environment, appSetting);
#elif UseSqlServer
        services.AddCatalogSqlServer(environment, appSetting);
#endif
    }
}
