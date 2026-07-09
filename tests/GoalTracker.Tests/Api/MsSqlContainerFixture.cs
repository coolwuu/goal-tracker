using DotNet.Testcontainers.Images;
using GoalTracker.Api.Data;
using Microsoft.Data.SqlClient;
using Testcontainers.MsSql;

namespace GoalTracker.Tests.Api;

/// <summary>
/// Starts one real SQL Server container for the whole test run (shared via
/// <see cref="DatabaseCollection"/>), runs the same 001/002/003 scripts the app
/// uses in Development, and exposes a GoalTracker-scoped connection string.
/// Pinned to linux/amd64 - the mssql/server image has no arm64 build, so this
/// matters on Apple Silicon hosts.
/// </summary>
public sealed class MsSqlContainerFixture : IAsyncLifetime
{
    private readonly MsSqlContainer _container = new MsSqlBuilder(
            new DockerImage("mcr.microsoft.com/mssql/server:2022-latest", new Platform("linux/amd64")))
        .Build();

    public string ConnectionString { get; private set; } = string.Empty;

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        var builder = new SqlConnectionStringBuilder(_container.GetConnectionString())
        {
            InitialCatalog = "GoalTracker",
            Encrypt = false,
        };
        ConnectionString = builder.ConnectionString;

        await DbInitializer.InitializeAsync(ConnectionString);
    }

    public Task DisposeAsync() => _container.DisposeAsync().AsTask();
}
