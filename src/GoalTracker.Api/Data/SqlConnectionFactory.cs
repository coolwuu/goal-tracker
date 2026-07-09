using System.Data;
using Microsoft.Data.SqlClient;

namespace GoalTracker.Api.Data;

public sealed class SqlConnectionFactory(IConfiguration configuration) : IDbConnectionFactory
{
    private readonly string _connectionString = configuration.GetConnectionString("GoalTracker")
        ?? throw new InvalidOperationException("Connection string 'GoalTracker' is not configured.");

    public async Task<IDbConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken = default)
    {
        var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }
}
