using System.Data;
using Dapper;
using GoalTracker.Api.Domain.Entities;

namespace GoalTracker.Api.Data.Repositories;

public class TeamRepository(IDbConnectionFactory connectionFactory)
{
    public async Task<Team> CreateAsync(string name, CancellationToken cancellationToken)
    {
        using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var command = new CommandDefinition(
            StoredProcedureNames.TeamCreate,
            new { Id = Guid.NewGuid(), Name = name },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        return await connection.QuerySingleAsync<Team>(command);
    }

    public async Task<IReadOnlyList<Team>> GetAllAsync(CancellationToken cancellationToken)
    {
        using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var command = new CommandDefinition(
            StoredProcedureNames.TeamGetAll,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        var teams = await connection.QueryAsync<Team>(command);
        return teams.ToList();
    }

    public async Task<Team?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var command = new CommandDefinition(
            StoredProcedureNames.TeamGetById,
            new { Id = id },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<Team>(command);
    }
}
