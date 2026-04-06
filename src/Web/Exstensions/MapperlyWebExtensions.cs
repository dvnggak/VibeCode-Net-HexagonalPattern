// -----------------------------------------------------------------------------------
// Filename: MapperlyWebExtensions.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Web.Mappers;

namespace NetCa.Web.Exstensions;

/// <summary>
/// MapperlyWebExtensions
/// </summary>
public static class MapperlyWebExtensions
{
    /// <summary>
    /// AddMapperlyMappers
    /// </summary>
    /// <param name="services"></param>
    public static void AddWebMappers(this IServiceCollection services)
    {
        services.Scan(scan => scan
            .FromAssemblyOf<ProductResourceMapper>()
            .AddClasses(c => c.Where(type => type.Name.EndsWith("Mapper")))
            .AsSelf()
            .WithSingletonLifetime());
    }
}
