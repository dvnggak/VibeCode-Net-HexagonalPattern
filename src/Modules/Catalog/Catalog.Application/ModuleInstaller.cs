// -----------------------------------------------------------------------------------
// Filename: ModuleInstaller.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using NetCa.Modules.Base.Application.Abstractions;

namespace NetCa.Modules.Catalog.Application;

/// <summary>
/// Catalog module installer to register DI via aggregator.
/// </summary>
public sealed class CatalogModuleInstaller : IModuleInstaller
{
    /// <summary>
    /// Installs the services required by the Catalog module.
    /// </summary>
    /// <param name="services"></param>
    /// <param name="environment"></param>
    public void Install(IServiceCollection services, IWebHostEnvironment environment)
    {
        services.AddApplicationServices(environment);
    }
}
