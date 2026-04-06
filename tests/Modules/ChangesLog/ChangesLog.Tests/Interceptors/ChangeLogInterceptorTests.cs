// -----------------------------------------------------------------------------------
// Filename: ChangeLogInterceptorTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NetCa.Modules.Base.Application.Common.Identity;
using NetCa.Modules.Base.Application.Common.Models;
using NetCa.Modules.ChangesLog.Domain.Entities;
using NetCa.Modules.ChangesLog.Infrastructure.Interceptors;
using NetCa.Modules.ChangesLog.Infrastructure.Persistence;
using NSubstitute;
using NUnit.Framework;
using Shouldly;

namespace NetCa.Modules.ChangesLog.Tests.Interceptors;

/// <summary>
/// Unit tests for the <see cref="ChangeLogInterceptor"/> class.
/// </summary>
[TestFixture]
public class ChangeLogInterceptorTests
{
    /// <summary>
    /// A test entity for auditing.
    /// </summary>
    public class TestEntity
    {
        /// <summary>
        /// Gets or sets the unique identifier.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; } = string.Empty;
    }

    /// <summary>
    /// Context for testing interception.
    /// </summary>
    public class TestDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TestDbContext"/> class.
        /// </summary>
        /// <param name="options"></param>
        public TestDbContext(DbContextOptions<TestDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// Gets test entities.
        /// </summary>
        public DbSet<TestEntity> TestEntities => Set<TestEntity>();
    }

    /// <summary>
    /// Service provider for DI.
    /// </summary>
    private ServiceProvider _serviceProvider = null!;

    /// <summary>
    /// Application settings.
    /// </summary>
    private AppSetting _appSetting = null!;

    /// <summary>
    /// Mock of the current user.
    /// </summary>
    private ICurrentUser _currentUser = null!;

    /// <summary>
    /// The interceptor under test.
    /// </summary>
    private ChangeLogInterceptor _interceptor = null!;

    /// <summary>
    /// DbContext for logs.
    /// </summary>
    private ChangesLogDbContext _logDbContext = null!;

    /// <summary>
    /// Generic test context.
    /// </summary>
    private TestDbContext _testDbContext = null!;

    /// <summary>
    /// Set up for each test.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [SetUp]
    public async Task SetUp()
    {
        // Load configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables()
            .Build();

        _appSetting = new AppSetting();
        configuration.Bind(_appSetting);

        _currentUser = Substitute.For<ICurrentUser>();
        _currentUser.UserId.Returns("test-user");

        var services = new ServiceCollection();

        // Register ChangesLogDbContext
        services.AddDbContext<ChangesLogDbContext>(opts =>
        {
#if UsePostgreSQL
            opts.UseNpgsql(_appSetting.ConnectionStrings.DefaultConnection);
#elif UseSqlServer
            opts.UseSqlServer(_appSetting.ConnectionStrings.DefaultConnection);
#endif
        });

        _serviceProvider = services.BuildServiceProvider();

        // Initialize DB (moved into Mutex block below for PostgreSQL/SQLServer)
        _logDbContext = _serviceProvider.GetRequiredService<ChangesLogDbContext>();

        _interceptor = new ChangeLogInterceptor(_serviceProvider, _appSetting, _currentUser);

        // Setup Test Context with Interceptor
        var testOptionsBuilder = new DbContextOptionsBuilder<TestDbContext>();
#if UsePostgreSQL
        var testConnectionString = _appSetting.ConnectionStrings.DefaultConnection;
        testOptionsBuilder.UseNpgsql(testConnectionString);
#elif UseSqlServer
        testOptionsBuilder.UseSqlServer(_appSetting.ConnectionStrings.DefaultConnection ??
            "Server=(localdb)\\mssqllocaldb;Database=NetCaTestInterceptor;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True");
#endif
        var testOptions = testOptionsBuilder
            .AddInterceptors(_interceptor)
            .Options;

        _testDbContext = new TestDbContext(testOptions);

        try
        {
            using var mutex = new System.Threading.Mutex(false, "Global\\NetCaTestDatabaseMutex");
            var hasHandle = false;
            try
            {
                hasHandle = mutex.WaitOne(System.TimeSpan.FromSeconds(60), false);
                var creator = (IRelationalDatabaseCreator)_testDbContext.Database.GetService<IDatabaseCreator>();
                var logCreator = (IRelationalDatabaseCreator)_logDbContext.Database.GetService<IDatabaseCreator>();
#pragma warning disable S6966 // Use synchronous methods because Mutex is thread-bound
                if (!logCreator.Exists())
                {
                    logCreator.Create();
                }

                try
                {
                    logCreator.CreateTables();
                }
                catch (Exception ex) when (ex.Message.Contains("already exists") || ex.Message.Contains("42P07") || ex.Message.Contains("There is already an object named"))
                {
                    // Tables already exist, ignore
                }

                if (!creator.Exists())
                {
                    creator.Create();
                }

                try
                {
                    var script = creator.GenerateCreateScript();
#if UsePostgreSQL
                    var commands = script.Split(new[] { ";" }, System.StringSplitOptions.RemoveEmptyEntries);
                    foreach (var cmd in commands)
                    {
                        if (string.IsNullOrWhiteSpace(cmd))
                        {
                            continue;
                        }

                        try
                        {
                            _testDbContext.Database.ExecuteSqlRaw(cmd);
                        }
                        catch (Exception ex) when (ex.Message.Contains("42P07") ||
                                                          ex.Message.Contains("already exists"))
                        {
                            // Table already exists, ignore
                        }
                    }
#elif UseSqlServer
                    var batches = System.Text.RegularExpressions.Regex.Split(script, @"^\s*GO\s*$", System.Text.RegularExpressions.RegexOptions.Multiline | System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                    foreach (var batch in batches)
                    {
                        if (string.IsNullOrWhiteSpace(batch))
                        {
                            continue;
                        }

                        try
                        {
                            _testDbContext.Database.ExecuteSqlRaw(batch);
                        }
                        catch (Exception ex) when (ex.Message.Contains("already exists") || ex.Message.Contains("There is already an object named"))
                        {
                            // Table already exists, ignore
                        }
                    }
#endif
                }
                catch (Exception ex) when (ex.Message.Contains("already exists") || ex.Message.Contains("There is already an object named"))
                {
                    // Already exist, ignore
                }
#pragma warning restore S6966
            }
            finally
            {
                if (hasHandle)
                {
                    mutex.ReleaseMutex();
                }
            }
        }
        catch
        {
            // Fallback if provider doesn't support CreateTables or if it fails
            await _testDbContext.Database.EnsureCreatedAsync().ConfigureAwait(false);
        }

        await CleanDatabase(_logDbContext).ConfigureAwait(false);
    }

    private static async Task CleanDatabase(ChangesLogDbContext ctx)
    {
        try
        {
#if UsePostgreSQL
            await ctx.Database.ExecuteSqlRawAsync(@"TRUNCATE TABLE ""ChangeLogs"" CASCADE").ConfigureAwait(false);
#elif UseSqlServer
            await ctx.Database.ExecuteSqlRawAsync("DELETE FROM ChangeLogs").ConfigureAwait(false);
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
        _testDbContext.Dispose();
        _logDbContext.Dispose();
        _serviceProvider.Dispose();
    }

    /// <summary>
    /// Test to ensure an Added entity is logged when configured.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ShouldLog_AddedEntity_WhenConfigured()
    {
        // Arrange
        _appSetting.DatabaseSettings.AuditStates = ["Added"];
        var entity = new TestEntity { Id = Guid.NewGuid(), Name = "New Item" };

        // Act
        _testDbContext.TestEntities.Add(entity);
        await _testDbContext.SaveChangesAsync().ConfigureAwait(false);

        // Assert
        var logs = await _logDbContext.ChangeLogs.ToListAsync().ConfigureAwait(false);
        logs.ShouldNotBeEmpty();
        logs.Count.ShouldBe(1);
        logs[0].Type.ShouldBe("Added");
        logs[0].TableName.ShouldBe("TestEntities");
        logs[0].NewValues!.ShouldContain("New Item");
        logs[0].UserId.ShouldBe("test-user");
    }

    /// <summary>
    /// Test to ensure an Added entity is NOT logged when the Added state is not configured.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ShouldNotLog_WhenStateNotConfigured()
    {
        // Arrange
        _appSetting.DatabaseSettings.AuditStates = new List<string> { "Modified" }; // Only listening to Modified
        var entity = new TestEntity { Id = Guid.NewGuid(), Name = "New Item" };

        // Act
        _testDbContext.TestEntities.Add(entity);
        await _testDbContext.SaveChangesAsync().ConfigureAwait(false);

        // Assert
        var logs = await _logDbContext.ChangeLogs.ToListAsync().ConfigureAwait(false);
        logs.ShouldBeEmpty();
    }

    /// <summary>
    /// Test to ensure a Modified entity is logged when configured.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ShouldLog_ModifiedEntity_WhenConfigured()
    {
        // Arrange
        _appSetting.DatabaseSettings.AuditStates = ["Added", "Modified"];
        var entity = new TestEntity { Id = Guid.NewGuid(), Name = "Original" };
        _testDbContext.TestEntities.Add(entity);
        await _testDbContext.SaveChangesAsync().ConfigureAwait(false);

        // Act
        entity.Name = "Updated";
        await _testDbContext.SaveChangesAsync().ConfigureAwait(false);

        // Assert
        var logs = await _logDbContext.ChangeLogs.ToListAsync().ConfigureAwait(false);
        logs = logs.OrderBy(x => x.Timestamp).ToList();
        logs.Count.ShouldBe(2);

        var modifiedLog = logs[^1];
        modifiedLog.Type.ShouldBe("Modified");
        modifiedLog.OldValues!.ShouldContain("Original");
        modifiedLog.NewValues!.ShouldContain("Updated");
    }

    /// <summary>
    /// Test to ensure the ChangeLog table itself is never audited (recursion guard).
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ShouldNotLog_ChangeLogTable_Itself()
    {
        // Arrange
        _appSetting.DatabaseSettings.AuditStates = new List<string> { "Added" };

        // Simulate adding a ChangeLog entity directly to the LOG context (if interceptor was attached there)
        // OR simulate a "ChangeLog" entity in TestDbContext (impersonating the table).
        // Since we check `e.Entity is not ChangeLog`, let's verify that logic.
        // We can't add ChangeLog to TestDbContext easily without defining it there.
        // But the check `if (context is ChangesLogDbContext)` in Interceptor should prevent recursion if we attach interceptor to LogsContext.

        // Let's create a new LogContext with the interceptor attached to it, which shouldn't happen in prod but tests the guard.
        var logOptionsBuilder = new DbContextOptionsBuilder<ChangesLogDbContext>();
#if UsePostgreSQL
        logOptionsBuilder.UseNpgsql(_appSetting.ConnectionStrings.DefaultConnection);
#elif UseSqlServer
        logOptionsBuilder.UseSqlServer(_appSetting.ConnectionStrings.DefaultConnection);
#endif
        var logOptionsWithInterceptor = logOptionsBuilder
            .AddInterceptors(_interceptor)
            .Options;

        // Test context
        var logContextRecursive = new ChangesLogDbContext(logOptionsWithInterceptor);
        await using (logContextRecursive.ConfigureAwait(false))
        {
            var logEntry = new ChangeLog { Id = Guid.NewGuid(), TableName = "Dummy", PrimaryKey = "1", Type = "Added" };

            // Act
            // This should NOT trigger another log entry creation (infinite loop or double entry)
            logContextRecursive.ChangeLogs.Add(logEntry);
            await logContextRecursive.SaveChangesAsync().ConfigureAwait(false);

            // Assert
            var logs = await logContextRecursive.ChangeLogs.ToListAsync().ConfigureAwait(false);
            logs.Count.ShouldBe(1); // Only the one we manually added, no auto-generated log for the log.
        }
    }
}
