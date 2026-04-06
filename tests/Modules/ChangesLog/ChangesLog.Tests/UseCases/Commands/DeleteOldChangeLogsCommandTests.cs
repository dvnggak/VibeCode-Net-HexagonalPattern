// -----------------------------------------------------------------------------------
// Filename: DeleteOldChangeLogsCommandTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.Threading;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NetCa.Modules.Base.Application.Common.Models;
using NetCa.Modules.ChangesLog.Application.UseCases.Commands.DeleteOldChangeLogs;
using NetCa.Modules.ChangesLog.Domain.Entities;
using NetCa.Modules.ChangesLog.Domain.Repositories;
using NetCa.Modules.ChangesLog.Infrastructure.Persistence;
using NetCa.Modules.ChangesLog.Infrastructure.Repositories;
using NUnit.Framework;
using Shouldly;

namespace NetCa.Modules.ChangesLog.Tests.UseCases.Commands;

/// <summary>
/// Unit tests for the <see cref="DeleteOldChangeLogsHandler"/> class.
/// </summary>
[TestFixture]
public class DeleteOldChangeLogsHandlerTests
{
    /// <summary>
    /// Service provider for DI.
    /// </summary>
    private ServiceProvider _serviceProvider = null!;

    /// <summary>
    /// Application settings.
    /// </summary>
    private AppSetting _appSetting = null!;

    /// <summary>
    /// Database context for logs.
    /// </summary>
    private ChangesLogDbContext _logDbContext = null!;

    /// <summary>
    /// Repository for logs.
    /// </summary>
    private IChangeLogRepository _repository = null!;

    /// <summary>
    /// Set up for each test.
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        // Load configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", true, true)
            .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables()
            .Build();
        _appSetting = new AppSetting();
        configuration.Bind(_appSetting);

        // Ensure AuditRetentionDays is set for tests
        if (_appSetting.DatabaseSettings.AuditRetentionDays <= 0)
        {
            _appSetting.DatabaseSettings.AuditRetentionDays = 7;
        }

        var services = new ServiceCollection();
        services.AddDbContext<ChangesLogDbContext>(opts =>
        {
#if UsePostgreSQL
            opts.UseNpgsql(_appSetting.ConnectionStrings.DefaultConnection ?? "Host=localhost;Database=NetCaTestWeb;Username=postgres;Password=postgres");
#elif UseSqlServer
            opts.UseSqlServer(_appSetting.ConnectionStrings.DefaultConnection ?? "Server=(localdb)\\mssqllocaldb;Database=NetCaTestWeb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True");
#endif
        });

        _serviceProvider = services.BuildServiceProvider();

        _logDbContext = _serviceProvider.GetRequiredService<ChangesLogDbContext>();
        using var mutex = new Mutex(false, "Global\\NetCaTestDatabaseMutex");
        var hasHandle = false;
        try
        {
            hasHandle = mutex.WaitOne(TimeSpan.FromSeconds(60), false);
            var creator = (IRelationalDatabaseCreator)_logDbContext.Database.GetService<IDatabaseCreator>();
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

        CleanDatabase(_logDbContext);
        _repository = new ChangeLogRepository(_logDbContext);
    }

    private static void CleanDatabase(ChangesLogDbContext ctx)
    {
        try
        {
#if UsePostgreSQL
            ctx.Database.ExecuteSqlRaw(@"TRUNCATE TABLE ""ChangeLogs"" CASCADE");
#elif UseSqlServer
            ctx.Database.ExecuteSqlRaw("DELETE FROM ChangeLogs");
#endif
        }
        catch (Exception ex) when (ex.Message.Contains("does not exist") || ex.Message.Contains("42P01"))
        {
            // Ignore if tables don't exist
        }
    }

    /// <summary>
    /// Tear down for each test.
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        _logDbContext.Dispose();
        _serviceProvider.Dispose();
    }

    /// <summary>
    /// Test that old records are deleted based on retention days.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ShouldDeleteRecordsOlderThanRetentionDays()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;

        // Add records: 2 old (10 days ago), 2 recent (1 day ago)
        _logDbContext.ChangeLogs.AddRange(
            new ChangeLog
            {
                Id = Guid.NewGuid(),
                TableName = "OldTable1",
                PrimaryKey = "1",
                Type = "Added",
                Timestamp = now.AddDays(-10)
            },
            new ChangeLog
            {
                Id = Guid.NewGuid(),
                TableName = "OldTable2",
                PrimaryKey = "2",
                Type = "Modified",
                Timestamp = now.AddDays(-8)
            },
            new ChangeLog
            {
                Id = Guid.NewGuid(),
                TableName = "RecentTable1",
                PrimaryKey = "3",
                Type = "Added",
                Timestamp = now.AddDays(-1)
            },
            new ChangeLog
            {
                Id = Guid.NewGuid(),
                TableName = "RecentTable2",
                PrimaryKey = "4",
                Type = "Deleted",
                Timestamp = now.AddDays(-5)
            });

        await _logDbContext.SaveChangesAsync().ConfigureAwait(false);

        var handler = new DeleteOldChangeLogsHandler(_repository, _appSetting);
        var command = new DeleteOldChangeLogsCommand();

        // Act
        var deletedCount = await handler.ExecuteAsync(command, CancellationToken.None).ConfigureAwait(false);

        // Assert
        deletedCount.ShouldBe(2); // Only the 2 records older than 7 days
        var remainingLogs = await _logDbContext.ChangeLogs.ToListAsync().ConfigureAwait(false);
        remainingLogs.Count.ShouldBe(2);
        remainingLogs.ShouldAllBe(x => x.Timestamp >= now.AddDays(-7));
    }

    /// <summary>
    /// Test that custom retention days from command overrides app setting.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ShouldUseCustomRetentionDaysFromCommand()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;

        _logDbContext.ChangeLogs.AddRange(
            new ChangeLog
            {
                Id = Guid.NewGuid(),
                TableName = "Table1",
                PrimaryKey = "1",
                Type = "Added",
                Timestamp = now.AddDays(-5)
            },
            new ChangeLog
            {
                Id = Guid.NewGuid(),
                TableName = "Table2",
                PrimaryKey = "2",
                Type = "Added",
                Timestamp = now.AddDays(-2)
            });

        await _logDbContext.SaveChangesAsync().ConfigureAwait(false);

        var handler = new DeleteOldChangeLogsHandler(_repository, _appSetting);
        var command = new DeleteOldChangeLogsCommand(RetentionDays: 3); // Override to 3 days

        // Act
        var deletedCount = await handler.ExecuteAsync(command, CancellationToken.None).ConfigureAwait(false);

        // Assert
        deletedCount.ShouldBe(1); // Only 1 record older than 3 days
    }

    /// <summary>
    /// Test that zero retention days disables cleanup.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ShouldNotDeleteWhenRetentionDaysIsZero()
    {
        // Arrange
        _appSetting.DatabaseSettings.AuditRetentionDays = 0;

        var now = DateTimeOffset.UtcNow;
        _logDbContext.ChangeLogs.Add(
            new ChangeLog
            {
                Id = Guid.NewGuid(),
                TableName = "OldTable",
                PrimaryKey = "1",
                Type = "Added",
                Timestamp = now.AddDays(-100)
            });

        await _logDbContext.SaveChangesAsync().ConfigureAwait(false);

        var handler = new DeleteOldChangeLogsHandler(_repository, _appSetting);
        var command = new DeleteOldChangeLogsCommand();

        // Act
        var deletedCount = await handler.ExecuteAsync(command, CancellationToken.None).ConfigureAwait(false);

        // Assert
        deletedCount.ShouldBe(0);
        var remainingLogs = await _logDbContext.ChangeLogs.ToListAsync().ConfigureAwait(false);
        remainingLogs.Count.ShouldBe(1);
    }

    /// <summary>
    /// Test that no records are deleted when all records are within retention period.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ShouldNotDeleteWhenAllRecordsAreWithinRetention()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;

        _logDbContext.ChangeLogs.AddRange(
            new ChangeLog
            {
                Id = Guid.NewGuid(),
                TableName = "Table1",
                PrimaryKey = "1",
                Type = "Added",
                Timestamp = now.AddDays(-1)
            },
            new ChangeLog
            {
                Id = Guid.NewGuid(),
                TableName = "Table2",
                PrimaryKey = "2",
                Type = "Added",
                Timestamp = now.AddDays(-3)
            });

        await _logDbContext.SaveChangesAsync().ConfigureAwait(false);

        var handler = new DeleteOldChangeLogsHandler(_repository, _appSetting);
        var command = new DeleteOldChangeLogsCommand();

        // Act
        var deletedCount = await handler.ExecuteAsync(command, CancellationToken.None).ConfigureAwait(false);

        // Assert
        deletedCount.ShouldBe(0);
        var remainingLogs = await _logDbContext.ChangeLogs.ToListAsync().ConfigureAwait(false);
        remainingLogs.Count.ShouldBe(2);
    }
}
