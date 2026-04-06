// -----------------------------------------------------------------------------------
// Filename: InfrastructureModuleInstaller.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using NetCa.Modules.Base.Application.Abstractions;
using NetCa.Modules.Base.Application.Common.Models;

namespace NetCa.Modules.Base.Infrastructure;

/// <summary>
/// Registers services for the Base Infrastructure module.
/// Implements <see cref="IModuleInstaller"/> for automatic module discovery.
/// </summary>
public class InfrastructureModuleInstaller : IModuleInstaller
{
    /// <summary>
    /// Installs Base Infrastructure services into the DI container.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="environment">The web host environment.</param>
    public void Install(IServiceCollection services, IWebHostEnvironment environment)
    {
        using var provider = services.BuildServiceProvider();
        var appSetting = provider.GetRequiredService<AppSetting>();
        services.AddBaseInfrastructure(appSetting);
    }
}
