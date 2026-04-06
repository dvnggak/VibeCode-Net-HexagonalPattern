// -----------------------------------------------------------------------------------
// Filename: AuditableEntityTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NetCa.Modules.Base.Application.Common.Identity;
using NetCa.Modules.Catalog.Domain.Entities;
using NetCa.Modules.Catalog.Infrastructure.Extensions;
using NetCa.Modules.Catalog.Infrastructure.Persistence;
using NSubstitute;
using NUnit.Framework;
using Shouldly;

namespace NetCa.Modules.Catalog.Infrastructure.Tests.Auditing;

/// <summary>
/// Verifies audit fields are populated from ICurrentUser via AuditableEntitySaveChangesInterceptor.
/// </summary>
public class AuditableEntityTests
{
    private sealed class TestCurrentUser(string? userId, string? userName) : ICurrentUser
    {
        /// <summary>
        /// Gets test implementation of ICurrentUser.
        /// </summary>
        public string? UserId { get; } = userId;

        /// <summary>
        /// Gets test implementation of ICurrentUser.
        /// </summary>
        public string? UserName { get; } = userName;

        /// <summary>
        /// Gets test implementation of ICurrentUser.
        /// </summary>
        public string? Email => null;

        /// <summary>
        /// Gets test implementation of ICurrentUser.
        /// </summary>
        public IReadOnlyCollection<string> Roles => Array.Empty<string>();

        /// <summary>
        /// Gets test implementation of ICurrentUser.
        /// </summary>
        public IReadOnlyDictionary<string, string> Claims => new Dictionary<string, string>();

        /// <summary>
        /// HasClaim
        /// </summary>
        /// <param name="type"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool HasClaim(string type, string value) => false;
    }

    /// <summary>
    /// SaveChanges_Populates_CreatedBy_From_CurrentUser
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task SaveChanges_Populates_CreatedBy_From_CurrentUser()
    {
        var services = new ServiceCollection();

        // Load configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables()
            .Build();

        var appSetting = new NetCa.Modules.Base.Application.Common.Models.AppSetting();
        configuration.Bind(appSetting);

        // Create mock environment
        var env = Substitute.For<IWebHostEnvironment>();
        env.EnvironmentName.Returns("Test");

#if UsePostgreSQL
        appSetting.ConnectionStrings.DefaultConnection = configuration.GetConnectionString("DefaultConnection") ??
                                                         appSetting.ConnectionStrings.DefaultConnection;
        services.AddCatalogPostgres(env, appSetting);
#elif UseSqlServer
        appSetting.ConnectionStrings.DefaultConnection =
 configuration.GetConnectionString("DefaultConnection") ?? appSetting.ConnectionStrings.DefaultConnection;
        services.AddCatalogSqlServer(env, appSetting);
#endif

        // Override default ICurrentUser with a test implementation
        services.AddScoped<ICurrentUser>(_ => new TestCurrentUser("u-123", "alice"));

        var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var ctx = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();

        var mutex = new Mutex(false, "Global\\NetCaTestDatabaseMutex");
        var hasHandle = false;
        try
        {
            hasHandle = mutex.WaitOne(TimeSpan.FromSeconds(60), false);
            var creator = (IRelationalDatabaseCreator)ctx.Database.GetService<IDatabaseCreator>();
            if (!creator.Exists())
            {
                creator.Create();
            }

            try
            {
                creator.CreateTables();
            }
            catch (Exception ex) when (ex.Message.Contains("already exists") || ex.Message.Contains("42P07") || ex.Message.Contains("There is already an object named"))
            {
                // Tables already exist, ignore
            }
        }
        catch (Exception ex) when (ex.Message.Contains("already exists") || ex.Message.Contains("42P07") || ex.Message.Contains("There is already an object named"))
        {
            // Tables already exist, ignore
        }
        finally
        {
            if (hasHandle)
            {
                mutex.ReleaseMutex();
            }
        }

        var category = new Category { Id = Guid.NewGuid(), Name = "Books" };

        await ctx.Categories.AddAsync(category).ConfigureAwait(false);
        await ctx.SaveChangesAsync().ConfigureAwait(false);

        category.CreatedBy.ShouldBe("alice");
        category.CreatedAt.ShouldNotBeNull();
    }

    /// <summary>
    /// SaveChanges_Populates_UpdatedBy_From_CurrentUser
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task SaveChanges_Populates_UpdatedBy_From_CurrentUser()
    {
        var services = new ServiceCollection();

        // Load configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables()
            .Build();

        var appSetting = new NetCa.Modules.Base.Application.Common.Models.AppSetting();
        configuration.Bind(appSetting);

        // Create mock environment
        var env = Substitute.For<IWebHostEnvironment>();
        env.EnvironmentName.Returns("Test");

#if UsePostgreSQL
        appSetting.ConnectionStrings.DefaultConnection = configuration.GetConnectionString("DefaultConnection") ??
                                                         appSetting.ConnectionStrings.DefaultConnection;
        services.AddCatalogPostgres(env, appSetting);
#elif UseSqlServer
        appSetting.ConnectionStrings.DefaultConnection =
 configuration.GetConnectionString("DefaultConnection") ?? appSetting.ConnectionStrings.DefaultConnection;
        services.AddCatalogSqlServer(env, appSetting);
#endif

        services.AddScoped<ICurrentUser>(_ => new TestCurrentUser("u-456", "bob"));

        var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var ctx = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();

        var mutex = new Mutex(false, "Global\\NetCaTestDatabaseMutex");
        var hasHandle = false;
        try
        {
            hasHandle = mutex.WaitOne(TimeSpan.FromSeconds(60), false);
            var creator = (IRelationalDatabaseCreator)ctx.Database.GetService<IDatabaseCreator>();
            if (!creator.Exists())
            {
                creator.Create();
            }

            try
            {
                creator.CreateTables();
            }
            catch (Exception ex) when (ex.Message.Contains("already exists") || ex.Message.Contains("42P07") || ex.Message.Contains("There is already an object named"))
            {
                // Tables already exist, ignore
            }
        }
        catch (Exception ex) when (ex.Message.Contains("already exists") || ex.Message.Contains("42P07") || ex.Message.Contains("There is already an object named"))
        {
            // Tables already exist, ignore
        }
        finally
        {
            if (hasHandle)
            {
                mutex.ReleaseMutex();
            }
        }

        var category = new Category { Id = Guid.NewGuid(), Name = "Games" };

        await ctx.Categories.AddAsync(category).ConfigureAwait(false);
        await ctx.SaveChangesAsync().ConfigureAwait(false);

        // Modify entity
        category.Description = "Console and PC games";
        ctx.Categories.Update(category);
        await ctx.SaveChangesAsync().ConfigureAwait(false);

        category.UpdatedBy.ShouldBe("bob");
        category.UpdatedAt.ShouldNotBeNull();
    }
}
