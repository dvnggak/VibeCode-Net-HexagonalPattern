using Npgsql;

namespace NetCa.Application.IntegrationTests;

public interface ITestDatabase
{
    Task InitialiseAsync();

    NpgsqlConnection GetConnection();

    Task ResetAsync();

    Task DisposeAsync();
}
