// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Data.Common;
using NetCa.Infrastructure.Persistence;
using Npgsql;
using Respawn;

namespace NetCa.Application.IntegrationTests;

using static Testing;

public class PostgresTestDatabase : ITestDatabase
{
    private DbConnection _connection = null!;
    private Respawner _respawner = null!;

    public async Task InitialiseAsync()
    {
        try
        {
            _connection = new NpgsqlConnection(AppSetting.ConnectionStrings.DefaultConnection);

            using var scope = ScopeFactory.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            context.AppSetting = AppSetting;

            foreach (var state in AppSetting.DatabaseSettings.AuditState)
                context.AuditState.Add((EntityState)Enum.Parse(typeof(EntityState), state));

            await context.Database.MigrateAsync();

            await _connection.OpenAsync();

            _respawner = await Respawner.CreateAsync(_connection, new RespawnerOptions
            {
                TablesToIgnore = new Respawn.Graph.Table[] { "__EFMigrationsHistory" },
                DbAdapter = DbAdapter.Postgres
            });
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public DbConnection GetConnection()
    {
        return _connection;
    }

    public async Task ResetAsync()
    {
        await _respawner.ResetAsync(_connection);
    }

    public async Task DisposeAsync()
    {
        await _connection.DisposeAsync();
    }
}
