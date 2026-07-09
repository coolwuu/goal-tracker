using System.Data;

namespace GoalTracker.Api.Data;

/// <summary>
/// Opens ADO.NET connections to the GoalTracker database. Repositories depend on
/// this instead of a shared/ambient connection so each call gets its own
/// short-lived connection, matching Dapper's typical usage pattern.
/// </summary>
public interface IDbConnectionFactory
{
    Task<IDbConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken = default);
}
