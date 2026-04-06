// -----------------------------------------------------------------------------------
// Filename: DependencyInjection.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using NetCa.Modules.Catalog.Application.Common.Extensions;

namespace NetCa.Modules.Catalog.Application;

/// <summary>
/// ConfigureServices
/// </summary>
public static class ConfigureServices
{
    /// <summary>
    /// AddApplication
    /// </summary>
    /// <param name="services"></param>
    /// <param name="environment"></param>
    public static void AddApplicationServices(this IServiceCollection services, IWebHostEnvironment environment)
    {
        var assembly = typeof(ConfigureServices).Assembly;
        services.AddValidatorsFromAssembly(assembly);
        services.AddMapperlyMappers();
    }
}
