// -----------------------------------------------------------------------------------
// Filename: MapperlyServiceExtensions.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.Extensions.DependencyInjection;

namespace NetCa.Modules.Catalog.Application.Common.Extensions;

/// <summary>
/// MapperlyServiceExtensions
/// </summary>
public static class MapperlyServiceExtensions
{
    /// <summary>
    /// AddMapperlyMappers
    /// </summary>
    /// <param name="services"></param>
    public static void AddMapperlyMappers(this IServiceCollection services)
    {
        services.Scan(scan => scan
            .FromAssemblies(typeof(MapperlyServiceExtensions).Assembly)
            .AddClasses(c => c.Where(type => type.Name.EndsWith("Mapper")))
            .AsSelf()
            .WithSingletonLifetime());
    }
}
