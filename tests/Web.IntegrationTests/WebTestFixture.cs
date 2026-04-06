// -----------------------------------------------------------------------------------
// Filename: WebTestFixture.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using NetCa.Modules.Base.Application.Common.Extensions;
using NetCa.Modules.Base.Application.Common.Interfaces;
using NetCa.Modules.Base.Application.Common.Models;
using NetCa.Modules.Catalog.Infrastructure.Persistence;
using NetCa.Modules.Catalog.Infrastructure.Persistence.Initialization;
using NetCa.Web.IntegrationTests.Fakes;
using Web.IntegrationTests.Fakes;

namespace NetCa.Web.IntegrationTests;

/// <summary>
/// Fixture for web integration tests.
/// </summary>
public class WebTestFixture : WebApplicationFactory<Program>
{
    private AppSetting? _appSetting;

    /// <summary>
    /// Gets the HTTP client.
    /// </summary>
    public HttpClient Client { get; private set; } = default!;

    /// <inheritdoc/>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Test");
        builder.ConfigureAppConfiguration(config =>
        {
            var configuration = config
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", true, true)
                .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();
            _appSetting = configuration.Get<AppSetting>();
            if (_appSetting != null)
            {
#if UsePostgreSQL
                _appSetting.ConnectionStrings.DefaultConnection =
                    configuration.GetConnectionString("PostgresConnection") ??
                    _appSetting.ConnectionStrings.DefaultConnection;
#elif UseSqlServer
                _appSetting.ConnectionStrings.DefaultConnection =
                    configuration.GetConnectionString("SqlServerConnection") ??
                    _appSetting.ConnectionStrings.DefaultConnection;
#endif
            }
        });

        builder.ConfigureLogging(logging =>
        {
            logging.ClearProviders();
            logging.AddConsole();
        });

        builder.ConfigureServices(services =>
        {
            // Remove existing DbContext configuration
            services.RemoveAll<DbContextOptions<CatalogDbContext>>();
            services.RemoveAll<DbContextOptions>();
            services.RemoveAll<CatalogDbContext>();
            services.AddDbContext<CatalogDbContext>((sp, options) =>
            {
#if UsePostgreSQL
                options.UseNpgsql(_appSetting?.ConnectionStrings.DefaultConnection ??
                                  "Host=localhost;Database=NetCaTestWeb;Username=postgres;Password=postgres");
#elif UseSqlServer
                options.UseSqlServer(_appSetting?.ConnectionStrings.DefaultConnection ??
                                     "Server=(localdb)\\mssqllocaldb;Database=NetCaTestWeb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True");
#endif
                options.AddInterceptors(
                    sp.GetRequiredService<AuditableEntitySaveChangesInterceptor>(),
                    sp.GetRequiredService<DispatchDomainEventsInterceptor>()
                );
            });

            // Replace CatalogDbContextInitialiser with dummy
            var initializerDescriptor =
                services.SingleOrDefault(d => d.ServiceType == typeof(CatalogDbContextInitialiser));
            if (initializerDescriptor != null)
            {
                services.Remove(initializerDescriptor);
            }

            services.AddScoped<CatalogDbContextInitialiser, TestCatalogDbContextInitialiser>();

            // Mock Redis for the tests to run without Docker
            services.RemoveAll<IRedisService>();
            services.AddSingleton<IRedisService, FakeRedisService>();

            // Mock Messaging for the tests to run without Event Hubs
            services.RemoveAll<IMessagePublisher>();
            services.AddSingleton<IMessagePublisher, FakeMessagePublisher>();
            services.RemoveAll<IMessageSubscriber>();
            services.AddSingleton<IMessageSubscriber, FakeMessageSubscriber>();

            // Replace AppSetting to disable rate limiting and auth in test environment
            services.RemoveAll<AppSetting>();
            if (_appSetting == null)
            {
                return;
            }

            _appSetting.RateLimiting.IsEnabled = false;
            _appSetting.IsEnableAuth = false;
            services.AddSingleton(_appSetting);
        });
    }

    private sealed class TestCatalogDbContextInitialiser : CatalogDbContextInitialiser
    {
        public TestCatalogDbContextInitialiser(CatalogDbContext dbContext, ILogger<CatalogDbContextInitialiser> logger)
            : base(dbContext, logger)
        {
        }

        public override Task InitialiseAsync(CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public override Task SeedAsync(CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// Initializes the fixture.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    public async Task InitializeAsync()
    {
        Client = CreateClient();

        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
        using var mutex = new System.Threading.Mutex(false, "Global\\NetCaTestDatabaseMutex");
        var hasHandle = false;
        try
        {
            hasHandle = mutex.WaitOne(System.TimeSpan.FromSeconds(60), false);
            var creator =
                context.Database.GetService<Microsoft.EntityFrameworkCore.Storage.IRelationalDatabaseCreator>();
#pragma warning disable S6966 // Use synchronous methods because Mutex is thread-bound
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
                        continue;
                    try
                    {
                        context.Database.ExecuteSqlRaw(cmd);
                    }
                    catch (Exception ex) when (ex.Message.Contains("42P07") || ex.Message.Contains("already exists"))
                    {
                        // Ignore if table already exists
                    }
                }
#elif UseSqlServer
                var batches = System.Text.RegularExpressions.Regex.Split(script, @"^\s*GO\s*$", System.Text.RegularExpressions.RegexOptions.Multiline | System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                foreach (var batch in batches)
                {
                    if (string.IsNullOrWhiteSpace(batch))
                        continue;
                    try
                    {
                        context.Database.ExecuteSqlRaw(batch);
                    }
                    catch (Exception ex) when (ex.Message.Contains("already exists") || ex.Message.Contains("There is already an object named"))
                    {
                        // Ignore if table already exists
                    }
                }
#endif
            }
            catch (Exception ex) when (ex.Message.Contains("already exists"))
            {
                // Tables already exist, ignore
            }
        }
        finally
        {
            if (hasHandle)
                mutex.ReleaseMutex();
        }
    }

    /// <inheritdoc/>
    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync().ConfigureAwait(false);
    }
}
