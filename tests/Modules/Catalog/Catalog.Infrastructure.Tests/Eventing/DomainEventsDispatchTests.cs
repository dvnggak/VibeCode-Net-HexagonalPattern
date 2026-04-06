// -----------------------------------------------------------------------------------
// Filename: DomainEventsDispatchTests.cs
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
using NetCa.Modules.Base.Application.Common.Eventing;
using NetCa.Modules.Base.Application.Common.Extensions;
using NetCa.Modules.Base.Application.Common.Models;
using NetCa.Modules.Catalog.Domain.Entities;
using NetCa.Modules.Catalog.Domain.Events;
using NetCa.Modules.Catalog.Infrastructure.Extensions;
using NetCa.Modules.Catalog.Infrastructure.Persistence;
using NSubstitute;
using NUnit.Framework;
using Shouldly;

namespace NetCa.Modules.Catalog.Infrastructure.Tests.Eventing;

/// <summary>
/// Verifies that domain events are dispatched via DispatchDomainEventsInterceptor after SaveChanges.
/// </summary>
public class DomainEventsDispatchTests
{
    private sealed class TestEventCollector
    {
        public List<object> Events { get; } = [];
    }

    private sealed class CategoryCreatedHandler(TestEventCollector collector) : IEventHandler<CategoryCreatedEvent>
    {
        public Task HandleAsync(CategoryCreatedEvent evt, CancellationToken cancellationToken)
        {
            collector.Events.Add(evt);
            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// Verifies that domain events are dispatched via DispatchDomainEventsInterceptor after SaveChanges.
    /// </summary>
    /// <returns></returns>
    [Test]
    public async Task SaveChanges_Dispatches_DomainEvents()
    {
        var services = new ServiceCollection();

        // Load configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables()
            .Build();

        var appSetting = new AppSetting();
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
        services.AddEventingServices();

        // Register test handler and collector
        services.AddSingleton<TestEventCollector>();
        services.AddScoped<IEventHandler<CategoryCreatedEvent>, CategoryCreatedHandler>();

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

        var category = new Category { Id = Guid.NewGuid(), Name = "Electronics" };

        // Attach domain event manually
        category.AddDomainEvent(new CategoryCreatedEvent(category));

        await ctx.Categories.AddAsync(category).ConfigureAwait(false);
        await ctx.SaveChangesAsync().ConfigureAwait(false);

        var collector = scope.ServiceProvider.GetRequiredService<TestEventCollector>();
        collector.Events.Count.ShouldBe(1);
        collector.Events[0].ShouldBeOfType<CategoryCreatedEvent>();
        ((CategoryCreatedEvent)collector.Events[0]).Item.ShouldBe(category);
    }
}
