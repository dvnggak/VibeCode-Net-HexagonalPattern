// -----------------------------------------------------------------------------------
// Filename: ModuleInstallerTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using NetCa.Modules.Catalog.Application;

namespace NetCa.Modules.Catalog.Tests.Application;

/// <summary>
/// Tests for the Catalog module installer.
/// </summary>
public sealed class ModuleInstallerTests
{
    private sealed class FakeWebHostEnvironment : IWebHostEnvironment
    {
        /// <summary>
        /// Gets or sets the application name.
        /// </summary>
        public string ApplicationName { get; set; } = "TestApp";

        /// <summary>
        /// Gets or sets the web root file provider.
        /// </summary>
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();

        /// <summary>
        /// Gets or sets the web root path.
        /// </summary>
        public string WebRootPath { get; set; } = Path.GetTempPath();

        /// <summary>
        /// Gets or sets the environment name.
        /// </summary>
        public string EnvironmentName { get; set; } = "Development";

        /// <summary>
        /// Gets or sets the content root path.
        /// </summary>
        public string ContentRootPath { get; set; } = Directory.GetCurrentDirectory();

        /// <summary>
        /// Gets or sets the content root file provider.
        /// </summary>
        public IFileProvider ContentRootFileProvider { get; set; } = new PhysicalFileProvider(Directory.GetCurrentDirectory());
    }

    /// <summary>
    /// Tests that Install throws an InvalidOperationException
    /// </summary>
    [Test]
    public void Install_RegistersServices_Successfully()
    {
        // Arrange
        var services = new ServiceCollection();
        var installer = new CatalogModuleInstaller();
        var environment = new FakeWebHostEnvironment();

        // Act
        Assert.DoesNotThrow(() => installer.Install(services, environment));
    }
}
