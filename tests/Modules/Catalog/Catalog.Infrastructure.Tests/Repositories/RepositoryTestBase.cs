// -----------------------------------------------------------------------------------
// Filename: RepositoryTestBase.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using NetCa.Modules.Catalog.Infrastructure.Persistence;

namespace NetCa.Modules.Catalog.Infrastructure.Tests.Repositories;

/// <summary>
/// RepositoryTestBase
/// </summary>
public abstract class RepositoryTestBase
{
    /// <summary>
    /// CreateContext
    /// </summary>
    /// <returns></returns>
    protected static CatalogDbContext CreateContext()
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");

        var optionsBuilder = new DbContextOptionsBuilder<CatalogDbContext>();

#if UsePostgreSQL
        optionsBuilder.UseNpgsql(connectionString ?? "Host=localhost;Database=NetCaTest;Username=postgres;Password=postgres");
#elif UseSqlServer
        var connStr = connectionString ?? "Server=(localdb)\\mssqllocaldb;Database=NetCaTest;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";
        optionsBuilder.UseSqlServer(connStr);
#endif

        var ctx = new CatalogDbContext(optionsBuilder.Options);

        using var mutex = new System.Threading.Mutex(false, "Global\\NetCaTestDatabaseMutex");
        var hasHandle = false;
        try
        {
            hasHandle = mutex.WaitOne(System.TimeSpan.FromSeconds(60), false);
            var creator = ctx.Database.GetService<IRelationalDatabaseCreator>();
            if (!creator.Exists())
            {
                creator.Create();
            }

            try
            {
                var script = creator.GenerateCreateScript();

                // Execute SQL but ignore "42P07: relation already exists" in PG or "already exists" in SQLite
#if UsePostgreSQL
                // In PostgreSQL, execute commands individually to prevent batch abortion
                var commands = script.Split(new[] { ";" }, System.StringSplitOptions.RemoveEmptyEntries);
                foreach (var cmd in commands)
                {
                    if (string.IsNullOrWhiteSpace(cmd))
                    {
                        continue;
                    }

                    try
                    {
                        ctx.Database.ExecuteSqlRaw(cmd);
                    }
                    catch (Exception ex) when (ex.Message.Contains("42P07") || ex.Message.Contains("already exists"))
                    {
                        // Table already exists, skip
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
                        ctx.Database.ExecuteSqlRaw(batch);
                    }
                    catch (Exception ex) when (ex.Message.Contains("already exists") || ex.Message.Contains("There is already an object named"))
                    {
                        // Table already exists, skip
                    }
                }
#endif
            }
            catch (Exception ex) when (ex.Message.Contains("already exists") || ex.Message.Contains("There is already an object named"))
            {
                // Tables already exist, ignore
            }
        }
        finally
        {
            if (hasHandle)
            {
                mutex.ReleaseMutex();
            }
        }

        return ctx;
    }

    /// <summary>
    /// Cleans all data from test tables so count-based assertions work reliably with shared databases.
    /// </summary>
    /// <param name="ctx">The database context.</param>
    protected static void CleanDatabase(CatalogDbContext ctx)
    {
        try
        {
#if UsePostgreSQL
            ctx.Database.ExecuteSqlRaw(@"TRUNCATE TABLE ""Products"", ""Categories"" CASCADE");
#elif UseSqlServer
            ctx.Database.ExecuteSqlRaw("DELETE FROM Products");
            ctx.Database.ExecuteSqlRaw("DELETE FROM Categories");
#endif
        }
        catch (System.Exception)
        {
            // If tables don't exist yet, ignore
        }
    }
}
