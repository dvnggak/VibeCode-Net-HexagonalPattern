// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using NetCa.Infrastructure.Persistence;
using Npgsql;
using Respawn;

namespace NetCa.Application.IntegrationTests;

using static Testing;

public class PostgresTestDatabase : ITestDatabase
{
    private NpgsqlConnection _connection = null!;
    private Respawner _respawner = null!;

    public async Task InitialiseAsync()
    {
        try
        {
            _connection = new NpgsqlConnection(AppSetting.ConnectionStrings.DefaultConnection);

            using var scope = ScopeFactory.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            await context.Database.MigrateAsync().ConfigureAwait(false);

            await _connection.OpenAsync().ConfigureAwait(false);

            _respawner = await Respawner.CreateAsync(_connection, new RespawnerOptions
            {
                TablesToIgnore = new Respawn.Graph.Table[] { "__EFMigrationsHistory" },
                DbAdapter = DbAdapter.Postgres
            }).ConfigureAwait(false);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public NpgsqlConnection GetConnection()
    {
        return _connection;
    }

    public async Task ResetAsync()
    {
        await _respawner.ResetAsync(_connection).ConfigureAwait(false);
    }

    public async Task DisposeAsync()
    {
        await _connection.DisposeAsync().ConfigureAwait(false);
    }
}
