// -----------------------------------------------------------------------------------
// Filename: MapperlyServiceExtensionsTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.Extensions.DependencyInjection;
using NetCa.Modules.Catalog.Application.Common.Extensions;
using NetCa.Modules.Catalog.Application.Common.Mappers;

namespace NetCa.Modules.Catalog.Tests.Application;

/// <summary>
/// Tests for MapperlyServiceExtensions.
/// </summary>
public sealed class MapperlyServiceExtensionsTests
{
    /// <summary>
    /// Tests that AddMapperlyMappers scans the assembly and registers mapper types.
    /// </summary>
    [Test]
    public void AddMapperlyMappers_ShouldScanAssembly_WithoutErrors()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddMapperlyMappers();

        // Assert: ensure provider builds and mapper types are registered
        using var provider = services.BuildServiceProvider();
        var hasMapperDescriptor = services.Any(sd => sd.ImplementationType?.Name.EndsWith("Mapper", StringComparison.Ordinal) == true);
        hasMapperDescriptor.ShouldBeTrue();
        provider.GetService<ProductMapper>().ShouldNotBeNull();
        provider.GetService<CategoryMapper>().ShouldNotBeNull();
        provider.ShouldNotBeNull();
    }
}
